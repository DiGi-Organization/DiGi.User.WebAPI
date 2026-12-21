#### [DiGi\.User\.WebAPI](DiGi.User.WebAPI.Overview.md 'DiGi\.User\.WebAPI\.Overview')

## DiGi\.User\.WebAPI\.Constants Namespace
### Classes

<a name='DiGi.User.WebAPI.Constants.AccessToken'></a>

## AccessToken Class

Holds the limits of personal access tokens \([DiGi\.User\.Classes\.UserAccessToken](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.useraccesstoken 'DiGi\.User\.Classes\.UserAccessToken')\)\.

```csharp
public static class AccessToken
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → AccessToken
### Fields

<a name='DiGi.User.WebAPI.Constants.AccessToken.ActiveTokenCount_Maximum'></a>

## AccessToken\.ActiveTokenCount\_Maximum Field

The most active \(not revoked, not expired\) personal access tokens one user may hold\.

```csharp
public const int ActiveTokenCount_Maximum = 10;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.User.WebAPI.Constants.AccessToken.LifetimeDays_Default'></a>

## AccessToken\.LifetimeDays\_Default Field

The lifetime, in days, of a token created without one\.

```csharp
public const int LifetimeDays_Default = 90;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.User.WebAPI.Constants.AccessToken.LifetimeDays_Maximum'></a>

## AccessToken\.LifetimeDays\_Maximum Field

The longest lifetime, in days, a token can be created with\. Every token expires\.

```csharp
public const int LifetimeDays_Maximum = 365;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.User.WebAPI.Constants.AccessToken.NameMaxLength'></a>

## AccessToken\.NameMaxLength Field

The longest name a token can be given, in characters\.

```csharp
public const int NameMaxLength = 100;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.User.WebAPI.Constants.AccessToken.Prefix'></a>

## AccessToken\.Prefix Field

The prefix of every personal access token secret\. It tells a reader \- and a secret scanner \- what the string is, and lets a route tell a personal access token from a session JWT without parsing it\.

```csharp
public const string Prefix = "digi_pat_";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.Constants.AccessToken.SecretByteCount'></a>

## AccessToken\.SecretByteCount Field

The number of random bytes behind each secret \(256 bits\), written as unpadded Base64url after [Prefix](DiGi.User.WebAPI.Constants.md#DiGi.User.WebAPI.Constants.AccessToken.Prefix 'DiGi\.User\.WebAPI\.Constants\.AccessToken\.Prefix')\.

```csharp
public const int SecretByteCount = 32;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.User.WebAPI.Constants.Default'></a>

## Default Class

Holds the limits the user service applies to what a user may change about themselves\.

```csharp
public static class Default
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Default
### Fields

<a name='DiGi.User.WebAPI.Constants.Default.UserNameMaxLength'></a>

## Default\.UserNameMaxLength Field

The longest first or last name, in characters, that `POST /user/settings` accepts after trimming\. A host page sets the same `maxlength` on its fields\.

```csharp
public const int UserNameMaxLength = 100;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.User.WebAPI.Constants.Session'></a>

## Session Class

Holds constants describing user sessions, such as the lifetime of issued tokens\.

```csharp
public static class Session
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Session
### Fields

<a name='DiGi.User.WebAPI.Constants.Session.FreshMinutes'></a>

## Session\.FreshMinutes Field

How long after the password was entered a session counts as fresh, in minutes\. Changes that could hand the account's data or money to somebody else need a fresh session \([IsSessionFresh\(this ClaimsPrincipal, int, Nullable&lt;DateTimeOffset&gt;\)](DiGi.User.WebAPI.md#DiGi.User.WebAPI.Query.IsSessionFresh(thisSystem.Security.Claims.ClaimsPrincipal,int,System.Nullable_System.DateTimeOffset_) 'DiGi\.User\.WebAPI\.Query\.IsSessionFresh\(this System\.Security\.Claims\.ClaimsPrincipal, int, System\.Nullable\<System\.DateTimeOffset\>\)')\)\.

```csharp
public const int FreshMinutes = 60;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.User.WebAPI.Constants.Session.SubjectHeaderName'></a>

## Session\.SubjectHeaderName Field

The request header by which a DiGi host marks a call made for an AI model rather than by the user\. It can only lower what a request may do\.

```csharp
public const string SubjectHeaderName = "X-DiGi-Subject";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.Constants.Session.TokenLifetime'></a>

## Session\.TokenLifetime Field

The lifetime of a token issued by login or refresh; a session token expires naturally after this duration\.

```csharp
public static readonly TimeSpan TokenLifetime;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.User.WebAPI.Constants.SignIn'></a>

## SignIn Class

The limits on sign\-in attempts and the rule for whose address they are counted against \(21 §6\)\.

```csharp
public static class SignIn
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → SignIn
### Fields

<a name='DiGi.User.WebAPI.Constants.SignIn.ClientAddressHeaderName'></a>

## SignIn\.ClientAddressHeaderName Field

The request header in which a trusted relay names the browser it signs in for\. A header of our own,
because Cloudflare refuses a request that already carries `CF-Connecting-IP` \(403, error 1000\) and
sets that header itself to the relay's address \(DiGi\-Organization/DiGi\.User\.WebAPI\.UI\#18\)\.

```csharp
public const string ClientAddressHeaderName = "X-DiGi-Client-IP";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.Constants.SignIn.FailuresPerAccountAndAddress'></a>

## SignIn\.FailuresPerAccountAndAddress Field

The failures allowed in [Window](DiGi.User.WebAPI.Constants.md#DiGi.User.WebAPI.Constants.SignIn.Window 'DiGi\.User\.WebAPI\.Constants\.SignIn\.Window') for one account from one address together\. The tenth
failure in the window is answered with 429 rather than 401\.

```csharp
public const int FailuresPerAccountAndAddress = 10;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.User.WebAPI.Constants.SignIn.FailuresPerAddress'></a>

## SignIn\.FailuresPerAddress Field

The failures allowed in [Window](DiGi.User.WebAPI.Constants.md#DiGi.User.WebAPI.Constants.SignIn.Window 'DiGi\.User\.WebAPI\.Constants\.SignIn\.Window') for one address, whatever accounts are attempted from it\.
The fiftieth failure in the window is answered with 429 rather than 401\.

```csharp
public const int FailuresPerAddress = 50;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.User.WebAPI.Constants.SignIn.TrustedProxiesEnvironmentVariable'></a>

## SignIn\.TrustedProxiesEnvironmentVariable Field

The environment variable naming the peers whose `CF-Connecting-IP` header is accepted \- a comma
separated list of addresses, as they appear in `Connection.RemoteIpAddress`\. Unset or empty means
trust nobody, which is the default: the header of any other request is ignored and its own address is
counted\. It is an environment variable rather than a committed file because it holds real addresses of
the deployment \(DiGi\-Organization/DiGi\.User\.WebAPI\#6\)\.

```csharp
public const string TrustedProxiesEnvironmentVariable = "DIGI_TRUSTED_PROXIES";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.Constants.SignIn.TrustedRelaysEnvironmentVariable'></a>

## SignIn\.TrustedRelaysEnvironmentVariable Field

The environment variable naming the web servers whose sign\-in relay passes the browser's address on in
[ClientAddressHeaderName](DiGi.User.WebAPI.Constants.md#DiGi.User.WebAPI.Constants.SignIn.ClientAddressHeaderName 'DiGi\.User\.WebAPI\.Constants\.SignIn\.ClientAddressHeaderName') \- a comma separated list of addresses, as the service resolves them
after [TrustedProxiesEnvironmentVariable](DiGi.User.WebAPI.Constants.md#DiGi.User.WebAPI.Constants.SignIn.TrustedProxiesEnvironmentVariable 'DiGi\.User\.WebAPI\.Constants\.SignIn\.TrustedProxiesEnvironmentVariable'): through Cloudflare, the public address the web
server's requests leave from\. Unset or empty means trust nobody, which is the default\. An address that is
also in [TrustedProxiesEnvironmentVariable](DiGi.User.WebAPI.Constants.md#DiGi.User.WebAPI.Constants.SignIn.TrustedProxiesEnvironmentVariable 'DiGi\.User\.WebAPI\.Constants\.SignIn\.TrustedProxiesEnvironmentVariable') is never taken as a relay, so this needs the
proxy set: without it every public request resolves to the reverse proxy and no relay can be told apart
\(DiGi\-Organization/DiGi\.User\.WebAPI\.UI\#18\)\.

```csharp
public const string TrustedRelaysEnvironmentVariable = "DIGI_TRUSTED_RELAYS";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.Constants.SignIn.Window'></a>

## SignIn\.Window Field

How long a failure stays counted\. Nothing is locked: a window that has passed counts nothing, so an
account is never disabled by failures and nobody can keep another user out beyond it\.

```csharp
public static readonly TimeSpan Window;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.User.WebAPI.Constants.UserModel'></a>

## UserModel Class

Holds the limits of the AI models a user connects \([DiGi\.User\.Classes\.UserModel](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.usermodel 'DiGi\.User\.Classes\.UserModel')\)\.

```csharp
public static class UserModel
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → UserModel
### Fields

<a name='DiGi.User.WebAPI.Constants.UserModel.Count_Maximum'></a>

## UserModel\.Count\_Maximum Field

The most connections one account may have\.

```csharp
public const int Count_Maximum = 10;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.User.WebAPI.Constants.UserModel.KeyEncryptedByteCount_Maximum'></a>

## UserModel\.KeyEncryptedByteCount\_Maximum Field

The largest encrypted key, in bytes, the tag included\.

```csharp
public const int KeyEncryptedByteCount_Maximum = 2048;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.User.WebAPI.Constants.UserModel.KeyHintMaxLength'></a>

## UserModel\.KeyHintMaxLength Field

The most characters of a key that may be stored in the clear\.

```csharp
public const int KeyHintMaxLength = 4;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.User.WebAPI.Constants.UserModel.KeyNonceByteCount'></a>

## UserModel\.KeyNonceByteCount Field

The size of the nonce of an encrypted key, in bytes\.

```csharp
public const int KeyNonceByteCount = 12;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.User.WebAPI.Constants.UserModel.KeyTagByteCount'></a>

## UserModel\.KeyTagByteCount Field

The size of the authentication tag at the end of an encrypted key, in bytes\.

```csharp
public const int KeyTagByteCount = 16;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.User.WebAPI.Constants.UserModel.ModelMaxLength'></a>

## UserModel\.ModelMaxLength Field

The longest name of a model, in characters\.

```csharp
public const int ModelMaxLength = 200;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.User.WebAPI.Constants.UserModel.NameMaxLength'></a>

## UserModel\.NameMaxLength Field

The longest name of a connection, in characters\.

```csharp
public const int NameMaxLength = 60;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.User.WebAPI.Constants.UserModel.ProviderMaxLength'></a>

## UserModel\.ProviderMaxLength Field

The longest name of a cloud service, in characters\.

```csharp
public const int ProviderMaxLength = 60;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')