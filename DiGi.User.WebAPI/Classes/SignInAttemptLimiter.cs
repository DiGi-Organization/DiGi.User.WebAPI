using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;

namespace DiGi.User.WebAPI.Classes
{
    /// <summary>
    /// Counts failed sign-in attempts so <c>user/login</c> can answer 429 above a limit (21 §6): ten failures in
    /// fifteen minutes for an account and an address together, fifty for an address. Both counters are keyed on
    /// the address the request is counted against, and only failures are counted - a correct password is accepted
    /// whatever the counters say, because the limit exists to slow guessing and never to keep the owner of an
    /// account out of it (21 §5 point 6, decided in DiGi-Organization/DiGi.User.WebAPI#6).
    /// <para>Nothing is stored beyond the window and no account is ever marked: the counters live in this process,
    /// an entry ages out with <see cref="Constants.SignIn.Window"/>, and an account that has failed nothing keeps
    /// signing in. A restart clears them, which costs nothing - a window is fifteen minutes.</para>
    /// <para>The address rule is here rather than in the controller because it decides what the counters are keyed
    /// on: <c>CF-Connecting-IP</c> is read only when the request arrives from one of the peers named in
    /// <see cref="Constants.SignIn.TrustedProxiesEnvironmentVariable"/> - the deployment's own relay and proxy,
    /// which pass the client's address on - and ignored everywhere else, so a caller cannot choose which counter
    /// it is counted against by sending a header. With no peer configured, which is the default, no header is
    /// ever read.</para>
    /// </summary>
    public class SignInAttemptLimiter
    {
        private readonly Dictionary<string, Queue<DateTimeOffset>> failures_ByAddress = new(StringComparer.Ordinal);

        private readonly Dictionary<string, Queue<DateTimeOffset>> failures_ByAccountAndAddress = new(StringComparer.Ordinal);

        private readonly HashSet<string> trustedProxies;

        private readonly TimeProvider timeProvider;

        /// <summary>
        /// Initializes a new instance of the <see cref="SignInAttemptLimiter"/> class.
        /// </summary>
        /// <param name="trustedProxies">The peer addresses whose forwarded client address is accepted; null or empty trusts nobody.</param>
        /// <param name="timeProvider">The clock the window is measured against; null uses <see cref="TimeProvider.System"/>.</param>
        public SignInAttemptLimiter(IEnumerable<string>? trustedProxies = null, TimeProvider? timeProvider = null)
        {
            this.timeProvider = timeProvider ?? TimeProvider.System;

            HashSet<string> trustedProxies_Temp = new(StringComparer.Ordinal);
            foreach (string? address in trustedProxies ?? [])
            {
                if (!string.IsNullOrWhiteSpace(address) && IPAddress.TryParse(address.Trim(), out IPAddress? parsed))
                {
                    trustedProxies_Temp.Add(Key(parsed));
                }
            }

            this.trustedProxies = trustedProxies_Temp;
        }

        /// <summary>
        /// The address a request is counted against: the <c>CF-Connecting-IP</c> it carries when it arrives from a
        /// trusted peer, and the address the request otherwise arrives from. A header from any other peer, or one
        /// that does not name an address, is ignored - the request is counted against where it came from.
        /// </summary>
        /// <param name="httpContext">The request. This value can be null.</param>
        /// <returns>The address to count against, or null when the request names none.</returns>
        public string? ClientAddress(HttpContext? httpContext)
        {
            if (httpContext is null)
            {
                return null;
            }

            IPAddress? remoteIpAddress = httpContext.Connection.RemoteIpAddress;

            string? forwarded = httpContext.Request.Headers["CF-Connecting-IP"];
            if (!string.IsNullOrWhiteSpace(forwarded) && trustedProxies.Contains(Key(remoteIpAddress)) && IPAddress.TryParse(forwarded.Trim(), out IPAddress? parsed))
            {
                return Key(parsed);
            }

            return remoteIpAddress is null ? null : Key(remoteIpAddress);
        }

        /// <summary>
        /// Counts one failed sign-in attempt for an account from an address and answers whether this failure is
        /// above a limit, and how long a caller has to wait before a failure could be answered with 401 again.
        /// <para>Both counters are pruned to the window as they are written to, so a count is always the failures
        /// of the last fifteen minutes and a window that has passed counts nothing. Nothing is remembered about an
        /// attempt that succeeds: only failures are counted here.</para>
        /// </summary>
        /// <param name="address">The address the attempt came from, as <see cref="ClientAddress"/> answered it.</param>
        /// <param name="email">The account name that was submitted, whether or not it exists - an unknown one counts the same.</param>
        /// <returns>null when the failure is within both limits and may be answered with 401; otherwise the time until the oldest counted failure ages out, for the <c>Retry-After</c> header of the 429.</returns>
        public TimeSpan? RecordFailure(string? address, string? email)
        {
            DateTimeOffset dateTimeOffset = timeProvider.GetUtcNow();
            string key_Address = address ?? string.Empty;

            TimeSpan? retryAfter_Address = Enqueue(failures_ByAddress, key_Address, dateTimeOffset, Constants.SignIn.FailuresPerAddress);
            TimeSpan? retryAfter_Account = Enqueue(failures_ByAccountAndAddress, key_Address + "\n" + (email ?? string.Empty).Trim().ToLowerInvariant(), dateTimeOffset, Constants.SignIn.FailuresPerAccountAndAddress);

            if (retryAfter_Address is null)
            {
                return retryAfter_Account;
            }

            if (retryAfter_Account is null)
            {
                return retryAfter_Address;
            }

            return retryAfter_Address.Value > retryAfter_Account.Value ? retryAfter_Address : retryAfter_Account;
        }

        // Adds one failure to a counter, prunes the ones the window has passed first, and answers how long the
        // caller has to wait when this one has reached the limit - null while the counter is still below it.
        private static TimeSpan? Enqueue(Dictionary<string, Queue<DateTimeOffset>> dictionary, string key, DateTimeOffset dateTimeOffset, int limit)
        {
            if (!dictionary.TryGetValue(key, out Queue<DateTimeOffset>? queue))
            {
                queue = new Queue<DateTimeOffset>();
                dictionary[key] = queue;
            }

            DateTimeOffset dateTimeOffset_Oldest = dateTimeOffset - Constants.SignIn.Window;
            while (queue.Count > 0 && queue.Peek() <= dateTimeOffset_Oldest)
            {
                queue.Dequeue();
            }

            queue.Enqueue(dateTimeOffset);
            if (queue.Count < limit)
            {
                return null;
            }

            return queue.Peek() + Constants.SignIn.Window - dateTimeOffset;
        }

        // The address as a counter key: IPv4-mapped IPv6 (::ffff:127.0.0.1) and its plain form are one address,
        // or the same host could be counted against two different counters.
        private static string Key(IPAddress? ipAddress)
        {
            if (ipAddress is null)
            {
                return string.Empty;
            }

            IPAddress iPAddress_Normalized = ipAddress.IsIPv4MappedToIPv6 ? ipAddress.MapToIPv4() : ipAddress;
            return iPAddress_Normalized.ToString();
        }
    }
}
