#### [DiGi\.User\.WebAPI](DiGi.User.WebAPI.Overview.md 'DiGi\.User\.WebAPI\.Overview')

## DiGi\.User\.WebAPI\.Classes Namespace
### Classes

<a name='DiGi.User.WebAPI.Classes.SignInAttemptLimiter'></a>

## SignInAttemptLimiter Class

Counts failed sign\-in attempts so `user/login` can answer 429 above a limit \(21 §6\): ten failures in
fifteen minutes for an account and an address together, fifty for an address\. Both counters are keyed on
the address the request is counted against, and only failures are counted \- a correct password is accepted
whatever the counters say, because the limit exists to slow guessing and never to keep the owner of an
account out of it \(21 §5 point 6, decided in DiGi\-Organization/DiGi\.User\.WebAPI\#6\)\.

Nothing is stored beyond the window and no account is ever marked: the counters live in this process,
            an entry ages out with [Window](DiGi.User.WebAPI.Constants.md#DiGi.User.WebAPI.Constants.SignIn.Window 'DiGi\.User\.WebAPI\.Constants\.SignIn\.Window'), and an account that has failed nothing keeps
            signing in. A restart clears them, which costs nothing - a window is fifteen minutes.

The address rule is here rather than in the controller because it decides what the counters are keyed
            on. It has two steps, each trusting one header from one kind of peer only, so a caller cannot choose which
            counter it is counted against by sending a header: `CF-Connecting-IP` is read only when the request
            arrives from one of the peers named in [TrustedProxiesEnvironmentVariable](DiGi.User.WebAPI.Constants.md#DiGi.User.WebAPI.Constants.SignIn.TrustedProxiesEnvironmentVariable 'DiGi\.User\.WebAPI\.Constants\.SignIn\.TrustedProxiesEnvironmentVariable') -
            the reverse proxy in front of this service - and [ClientAddressHeaderName](DiGi.User.WebAPI.Constants.md#DiGi.User.WebAPI.Constants.SignIn.ClientAddressHeaderName 'DiGi\.User\.WebAPI\.Constants\.SignIn\.ClientAddressHeaderName') is
            read only when the address of that first step is one of
            [TrustedRelaysEnvironmentVariable](DiGi.User.WebAPI.Constants.md#DiGi.User.WebAPI.Constants.SignIn.TrustedRelaysEnvironmentVariable 'DiGi\.User\.WebAPI\.Constants\.SignIn\.TrustedRelaysEnvironmentVariable') - the web servers whose sign-in relay passes
            the browser's address on (DiGi-Organization/DiGi.User.WebAPI.UI#18). The relay cannot use
            `CF-Connecting-IP` for that: Cloudflare refuses a request that already carries it. With nothing
            configured, which is the default, no header is ever read.

```csharp
public class SignInAttemptLimiter
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → SignInAttemptLimiter
### Constructors

<a name='DiGi.User.WebAPI.Classes.SignInAttemptLimiter.SignInAttemptLimiter(System.Collections.Generic.IEnumerable_string_,System.TimeProvider,System.Collections.Generic.IEnumerable_string_)'></a>

## SignInAttemptLimiter\(IEnumerable\<string\>, TimeProvider, IEnumerable\<string\>\) Constructor

Initializes a new instance of the [SignInAttemptLimiter](DiGi.User.WebAPI.Classes.md#DiGi.User.WebAPI.Classes.SignInAttemptLimiter 'DiGi\.User\.WebAPI\.Classes\.SignInAttemptLimiter') class\.

```csharp
public SignInAttemptLimiter(System.Collections.Generic.IEnumerable<string>? trustedProxies=null, System.TimeProvider? timeProvider=null, System.Collections.Generic.IEnumerable<string>? trustedRelays=null);
```
#### Parameters

<a name='DiGi.User.WebAPI.Classes.SignInAttemptLimiter.SignInAttemptLimiter(System.Collections.Generic.IEnumerable_string_,System.TimeProvider,System.Collections.Generic.IEnumerable_string_).trustedProxies'></a>

`trustedProxies` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The peer addresses whose `CF-Connecting-IP` is accepted; null or empty trusts nobody\.

<a name='DiGi.User.WebAPI.Classes.SignInAttemptLimiter.SignInAttemptLimiter(System.Collections.Generic.IEnumerable_string_,System.TimeProvider,System.Collections.Generic.IEnumerable_string_).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock the window is measured against; null uses [System\.TimeProvider\.System](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider.system 'System\.TimeProvider\.System')\.

<a name='DiGi.User.WebAPI.Classes.SignInAttemptLimiter.SignInAttemptLimiter(System.Collections.Generic.IEnumerable_string_,System.TimeProvider,System.Collections.Generic.IEnumerable_string_).trustedRelays'></a>

`trustedRelays` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The addresses, as the first step resolves them, whose [ClientAddressHeaderName](DiGi.User.WebAPI.Constants.md#DiGi.User.WebAPI.Constants.SignIn.ClientAddressHeaderName 'DiGi\.User\.WebAPI\.Constants\.SignIn\.ClientAddressHeaderName') is accepted; null or empty trusts nobody\. An address that is also a trusted proxy is never taken as a relay\.
### Methods

<a name='DiGi.User.WebAPI.Classes.SignInAttemptLimiter.ClientAddress(Microsoft.AspNetCore.Http.HttpContext)'></a>

## SignInAttemptLimiter\.ClientAddress\(HttpContext\) Method

The address a request is counted against, in two steps\. First the address the request arrives from, or
the `CF-Connecting-IP` it carries when it arrives from a trusted proxy\. Then, when that address is a
trusted relay, the [ClientAddressHeaderName](DiGi.User.WebAPI.Constants.md#DiGi.User.WebAPI.Constants.SignIn.ClientAddressHeaderName 'DiGi\.User\.WebAPI\.Constants\.SignIn\.ClientAddressHeaderName') it carries \- the browser the
relay signed in for\. A header from any other peer, or one that does not name an address, is ignored, and
the request is counted against what the step before resolved\. A trusted proxy is never taken as a relay:
every public request arrives from it, so it would let any caller choose its counter\.

```csharp
public string? ClientAddress(Microsoft.AspNetCore.Http.HttpContext? httpContext);
```
#### Parameters

<a name='DiGi.User.WebAPI.Classes.SignInAttemptLimiter.ClientAddress(Microsoft.AspNetCore.Http.HttpContext).httpContext'></a>

`httpContext` [Microsoft\.AspNetCore\.Http\.HttpContext](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.http.httpcontext 'Microsoft\.AspNetCore\.Http\.HttpContext')

The request\. This value can be null\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The address to count against, or null when the request names none\.

<a name='DiGi.User.WebAPI.Classes.SignInAttemptLimiter.RecordFailure(string,string)'></a>

## SignInAttemptLimiter\.RecordFailure\(string, string\) Method

Counts one failed sign\-in attempt for an account from an address and answers whether this failure is
above a limit, and how long a caller has to wait before a failure could be answered with 401 again\.

Both counters are pruned to the window as they are written to, so a count is always the failures
            of the last fifteen minutes and a window that has passed counts nothing. Nothing is remembered about an
            attempt that succeeds: only failures are counted here.

```csharp
public System.Nullable<System.TimeSpan> RecordFailure(string? address, string? email);
```
#### Parameters

<a name='DiGi.User.WebAPI.Classes.SignInAttemptLimiter.RecordFailure(string,string).address'></a>

`address` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The address the attempt came from, as [ClientAddress\(HttpContext\)](DiGi.User.WebAPI.Classes.md#DiGi.User.WebAPI.Classes.SignInAttemptLimiter.ClientAddress(Microsoft.AspNetCore.Http.HttpContext) 'DiGi\.User\.WebAPI\.Classes\.SignInAttemptLimiter\.ClientAddress\(Microsoft\.AspNetCore\.Http\.HttpContext\)') answered it\.

<a name='DiGi.User.WebAPI.Classes.SignInAttemptLimiter.RecordFailure(string,string).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The account name that was submitted, whether or not it exists \- an unknown one counts the same\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
null when the failure is within both limits and may be answered with 401; otherwise the time until the oldest counted failure ages out, for the `Retry-After` header of the 429\.

<a name='DiGi.User.WebAPI.Classes.UserAccessTokenParameter'></a>

## UserAccessTokenParameter Class

The body of `POST user/accesstokens`: what the signed\-in user asks a new personal access token to be\.

```csharp
public class UserAccessTokenParameter
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → UserAccessTokenParameter
### Properties

<a name='DiGi.User.WebAPI.Classes.UserAccessTokenParameter.Days'></a>

## UserAccessTokenParameter\.Days Property

Gets or sets the lifetime of the token in days, from 1 to [LifetimeDays\_Maximum](DiGi.User.WebAPI.Constants.md#DiGi.User.WebAPI.Constants.AccessToken.LifetimeDays_Maximum 'DiGi\.User\.WebAPI\.Constants\.AccessToken\.LifetimeDays\_Maximum'); null for [LifetimeDays\_Default](DiGi.User.WebAPI.Constants.md#DiGi.User.WebAPI.Constants.AccessToken.LifetimeDays_Default 'DiGi\.User\.WebAPI\.Constants\.AccessToken\.LifetimeDays\_Default')\.

```csharp
public System.Nullable<int> Days { get; set; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.User.WebAPI.Classes.UserAccessTokenParameter.Name'></a>

## UserAccessTokenParameter\.Name Property

Gets or sets the label of the token, such as the name of the tool that will use it\. Required\.

```csharp
public string? Name { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.Classes.UserAccessTokenParameter.Scope'></a>

## UserAccessTokenParameter\.Scope Property

Gets or sets the scope of the token, one of [DiGi\.WebAPI\.Constants\.AccessTokenScope](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.constants.accesstokenscope 'DiGi\.WebAPI\.Constants\.AccessTokenScope'); null for [DiGi\.WebAPI\.Constants\.AccessTokenScope\.OrtoAreaRead](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.constants.accesstokenscope.ortoarearead 'DiGi\.WebAPI\.Constants\.AccessTokenScope\.OrtoAreaRead')\.

```csharp
public string? Scope { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.Classes.UserAccessTokenValidator'></a>

## UserAccessTokenValidator Class

Resolves personal access tokens against the `user_access_tokens` table, for the extensions that accept them on a route \([DiGi\.WebAPI\.Interfaces\.IAccessTokenValidator](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.interfaces.iaccesstokenvalidator 'DiGi\.WebAPI\.Interfaces\.IAccessTokenValidator')\)\.

Registered as a singleton by [InitializeAsync\(this IServiceCollection\)](DiGi.User.WebAPI.md#DiGi.User.WebAPI.Modify.InitializeAsync(thisMicrosoft.Extensions.DependencyInjection.IServiceCollection) 'DiGi\.User\.WebAPI\.Modify\.InitializeAsync\(this Microsoft\.Extensions\.DependencyInjection\.IServiceCollection\)'). Every denial - no token, an unknown, revoked or expired one, one of another scope, or a database that cannot be reached - answers null, which the route turns into 401: the lookup fails closed.

```csharp
public class UserAccessTokenValidator : DiGi.WebAPI.Interfaces.IAccessTokenValidator
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → UserAccessTokenValidator

Implements [DiGi\.WebAPI\.Interfaces\.IAccessTokenValidator](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.interfaces.iaccesstokenvalidator 'DiGi\.WebAPI\.Interfaces\.IAccessTokenValidator')
### Constructors

<a name='DiGi.User.WebAPI.Classes.UserAccessTokenValidator.UserAccessTokenValidator(DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter)'></a>

## UserAccessTokenValidator\(UserPostgreSQLConverter\) Constructor

Initializes a new instance of the [UserAccessTokenValidator](DiGi.User.WebAPI.Classes.md#DiGi.User.WebAPI.Classes.UserAccessTokenValidator 'DiGi\.User\.WebAPI\.Classes\.UserAccessTokenValidator') class\.

```csharp
public UserAccessTokenValidator(DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter userPostgreSQLConverter);
```
#### Parameters

<a name='DiGi.User.WebAPI.Classes.UserAccessTokenValidator.UserAccessTokenValidator(DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter).userPostgreSQLConverter'></a>

`userPostgreSQLConverter` [DiGi\.User\.PostgreSQL\.Classes\.UserPostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.user.postgresql.classes.userpostgresqlconverter 'DiGi\.User\.PostgreSQL\.Classes\.UserPostgreSQLConverter')

The converter the tokens are read through\.
### Methods

<a name='DiGi.User.WebAPI.Classes.UserAccessTokenValidator.EmailAsync(string,string,System.Threading.CancellationToken)'></a>

## UserAccessTokenValidator\.EmailAsync\(string, string, CancellationToken\) Method

Resolves the personal access token in an `Authorization: Bearer` header to the email of its owner, for one scope\.

```csharp
public System.Threading.Tasks.Task<string?> EmailAsync(string? authorizationHeader, string scope, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.Classes.UserAccessTokenValidator.EmailAsync(string,string,System.Threading.CancellationToken).authorizationHeader'></a>

`authorizationHeader` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The value of the request's `Authorization` header, or null\.

<a name='DiGi.User.WebAPI.Classes.UserAccessTokenValidator.EmailAsync(string,string,System.Threading.CancellationToken).scope'></a>

`scope` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The scope the calling route requires; a token issued for another scope is refused\.

<a name='DiGi.User.WebAPI.Classes.UserAccessTokenValidator.EmailAsync(string,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the lookup\.

Implements [EmailAsync\(string, string, CancellationToken\)](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.interfaces.iaccesstokenvalidator.emailasync#digi-webapi-interfaces-iaccesstokenvalidator-emailasync(system-string-system-string-system-threading-cancellationtoken) 'DiGi\.WebAPI\.Interfaces\.IAccessTokenValidator\.EmailAsync\(System\.String,System\.String,System\.Threading\.CancellationToken\)')

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The owner's email, or null when the header holds no personal access token, or the token is unknown, expired, revoked or issued for another scope\.

<a name='DiGi.User.WebAPI.Classes.UserController'></a>

## UserController Class

Controller responsible for handling user\-related operations, including authentication, session lifecycle and access to protected data\.

```csharp
public class UserController : DiGi.WebAPI.Classes.WebAPIController
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [Microsoft\.AspNetCore\.Mvc\.ControllerBase](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.controllerbase 'Microsoft\.AspNetCore\.Mvc\.ControllerBase') → [DiGi\.WebAPI\.Classes\.WebAPIController](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.webapicontroller 'DiGi\.WebAPI\.Classes\.WebAPIController') → UserController
### Constructors

<a name='DiGi.User.WebAPI.Classes.UserController.UserController(DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter,DiGi.User.WebAPI.Classes.SignInAttemptLimiter)'></a>

## UserController\(SecurityKeyManager, TokenRevocationStore, UserPostgreSQLConverter, SignInAttemptLimiter\) Constructor

Initializes a new instance of the [UserController](DiGi.User.WebAPI.Classes.md#DiGi.User.WebAPI.Classes.UserController 'DiGi\.User\.WebAPI\.Classes\.UserController') class\.

This is deliberately the only public constructor: a second one makes the controller ambiguous to the
            activator and every endpoint answers 500 at request time, with the build still green.

```csharp
public UserController(DiGi.WebAPI.Classes.SecurityKeyManager securityKeyManager, DiGi.WebAPI.Classes.TokenRevocationStore tokenRevocationStore, DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter userPostgreSQLConverter, DiGi.User.WebAPI.Classes.SignInAttemptLimiter signInAttemptLimiter);
```
#### Parameters

<a name='DiGi.User.WebAPI.Classes.UserController.UserController(DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter,DiGi.User.WebAPI.Classes.SignInAttemptLimiter).securityKeyManager'></a>

`securityKeyManager` [DiGi\.WebAPI\.Classes\.SecurityKeyManager](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.securitykeymanager 'DiGi\.WebAPI\.Classes\.SecurityKeyManager')

The security key manager used for managing cryptographic keys\.

<a name='DiGi.User.WebAPI.Classes.UserController.UserController(DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter,DiGi.User.WebAPI.Classes.SignInAttemptLimiter).tokenRevocationStore'></a>

`tokenRevocationStore` [DiGi\.WebAPI\.Classes\.TokenRevocationStore](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.tokenrevocationstore 'DiGi\.WebAPI\.Classes\.TokenRevocationStore')

The token revocation store used for terminating sessions\.

<a name='DiGi.User.WebAPI.Classes.UserController.UserController(DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter,DiGi.User.WebAPI.Classes.SignInAttemptLimiter).userPostgreSQLConverter'></a>

`userPostgreSQLConverter` [DiGi\.User\.PostgreSQL\.Classes\.UserPostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.user.postgresql.classes.userpostgresqlconverter 'DiGi\.User\.PostgreSQL\.Classes\.UserPostgreSQLConverter')

The converter used to read users and their credentials from PostgreSQL\.

<a name='DiGi.User.WebAPI.Classes.UserController.UserController(DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter,DiGi.User.WebAPI.Classes.SignInAttemptLimiter).signInAttemptLimiter'></a>

`signInAttemptLimiter` [SignInAttemptLimiter](DiGi.User.WebAPI.Classes.md#DiGi.User.WebAPI.Classes.SignInAttemptLimiter 'DiGi\.User\.WebAPI\.Classes\.SignInAttemptLimiter')

The limiter counting failed sign\-in attempts against the address each one came from\.
### Methods

<a name='DiGi.User.WebAPI.Classes.UserController.CreateAccessTokenAsync(DiGi.User.WebAPI.Classes.UserAccessTokenParameter,System.Threading.CancellationToken)'></a>

## UserController\.CreateAccessTokenAsync\(UserAccessTokenParameter, CancellationToken\) Method

Creates a personal access token for the authenticated user: a long\-lived, revocable credential limited to one scope \- [DiGi\.WebAPI\.Constants\.AccessTokenScope\.OrtoAreaRead](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.constants.accesstokenscope.ortoarearead 'DiGi\.WebAPI\.Constants\.AccessTokenScope\.OrtoAreaRead'), the default when the body omits it, or [DiGi\.WebAPI\.Constants\.AccessTokenScope\.NodeRead](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.constants.accesstokenscope.noderead 'DiGi\.WebAPI\.Constants\.AccessTokenScope\.NodeRead') \- for a script or an AI model to read data as this user without the one\-hour session\.

The secret is returned once, in `Token`, and never again: only its SHA-256 hash is stored ([AccessTokenHash\(string\)](DiGi.User.WebAPI.md#DiGi.User.WebAPI.Query.AccessTokenHash(string) 'DiGi\.User\.WebAPI\.Query\.AccessTokenHash\(string\)')). Every token expires - after [LifetimeDays\_Default](DiGi.User.WebAPI.Constants.md#DiGi.User.WebAPI.Constants.AccessToken.LifetimeDays_Default 'DiGi\.User\.WebAPI\.Constants\.AccessToken\.LifetimeDays\_Default') days unless the body asks for 1 to [LifetimeDays\_Maximum](DiGi.User.WebAPI.Constants.md#DiGi.User.WebAPI.Constants.AccessToken.LifetimeDays_Maximum 'DiGi\.User\.WebAPI\.Constants\.AccessToken\.LifetimeDays\_Maximum') - and a user holds at most [ActiveTokenCount\_Maximum](DiGi.User.WebAPI.Constants.md#DiGi.User.WebAPI.Constants.AccessToken.ActiveTokenCount_Maximum 'DiGi\.User\.WebAPI\.Constants\.AccessToken\.ActiveTokenCount\_Maximum') active tokens.

Session only (`[Authorize]`): a personal access token can never create another.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> CreateAccessTokenAsync(DiGi.User.WebAPI.Classes.UserAccessTokenParameter? userAccessTokenParameter, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.Classes.UserController.CreateAccessTokenAsync(DiGi.User.WebAPI.Classes.UserAccessTokenParameter,System.Threading.CancellationToken).userAccessTokenParameter'></a>

`userAccessTokenParameter` [UserAccessTokenParameter](DiGi.User.WebAPI.Classes.md#DiGi.User.WebAPI.Classes.UserAccessTokenParameter 'DiGi\.User\.WebAPI\.Classes\.UserAccessTokenParameter')

The name, lifetime and scope of the new token; a scope omitted or null gives [DiGi\.WebAPI\.Constants\.AccessTokenScope\.OrtoAreaRead](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.constants.accesstokenscope.ortoarearead 'DiGi\.WebAPI\.Constants\.AccessTokenScope\.OrtoAreaRead')\.

<a name='DiGi.User.WebAPI.Classes.UserController.CreateAccessTokenAsync(DiGi.User.WebAPI.Classes.UserAccessTokenParameter,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by other objects or threads to receive notice of cancellation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') containing the secret and the token description; 400 for a missing or too long name, a lifetime out of range or an unknown scope; 409 when the user already holds the maximum; 401 without a session; 500 when the token could not be stored\.

<a name='DiGi.User.WebAPI.Classes.UserController.CreateModelAsync(DiGi.User.WebAPI.Classes.UserModelParameter,System.Threading.CancellationToken)'></a>

## UserController\.CreateModelAsync\(UserModelParameter, CancellationToken\) Method

Connects an AI model to the authenticated user's account: a cloud service with an encrypted key, or a model on the user's own computer\. It is never the default at first\.

Needs a fresh session (a password entered within [FreshMinutes](DiGi.User.WebAPI.Constants.md#DiGi.User.WebAPI.Constants.Session.FreshMinutes 'DiGi\.User\.WebAPI\.Constants\.Session\.FreshMinutes') minutes), and is closed to AI models.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> CreateModelAsync(DiGi.User.WebAPI.Classes.UserModelParameter? userModelParameter, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.Classes.UserController.CreateModelAsync(DiGi.User.WebAPI.Classes.UserModelParameter,System.Threading.CancellationToken).userModelParameter'></a>

`userModelParameter` [UserModelParameter](DiGi.User.WebAPI.Classes.md#DiGi.User.WebAPI.Classes.UserModelParameter 'DiGi\.User\.WebAPI\.Classes\.UserModelParameter')

The connection\.

<a name='DiGi.User.WebAPI.Classes.UserController.CreateModelAsync(DiGi.User.WebAPI.Classes.UserModelParameter,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by other objects or threads to receive notice of cancellation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult'): 200 when it was added, 400 for an invalid value, 401 without a session, 403 for a session that is not fresh or a call of an AI model, 404 when the account does not exist, 409 when the name or the identifier is taken or the account has the maximum, 500 when it could not be stored\.

<a name='DiGi.User.WebAPI.Classes.UserController.DeleteModelAsync(System.Nullable_System.Guid_,System.Threading.CancellationToken)'></a>

## UserController\.DeleteModelAsync\(Nullable\<Guid\>, CancellationToken\) Method

Deletes a connection of the authenticated user with its encrypted key\. A connection of another account answers 404 like an unknown one\.

Needs a fresh session, and is closed to AI models.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> DeleteModelAsync(System.Nullable<System.Guid> id, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.Classes.UserController.DeleteModelAsync(System.Nullable_System.Guid_,System.Threading.CancellationToken).id'></a>

`id` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The identifier of the connection\.

<a name='DiGi.User.WebAPI.Classes.UserController.DeleteModelAsync(System.Nullable_System.Guid_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by other objects or threads to receive notice of cancellation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult'): 200 when it was deleted, 400 without an identifier, 401 without a session, 403 for a session that is not fresh or a call of an AI model, 404 when this account has no such connection\.

<a name='DiGi.User.WebAPI.Classes.UserController.GetAccessTokensAsync(System.Threading.CancellationToken)'></a>

## UserController\.GetAccessTokensAsync\(CancellationToken\) Method

Lists the active personal access tokens of the authenticated user \- not revoked, not expired \- newest first\. The secrets are never returned; they cannot be, as only their hashes are stored\.

Session only: the route sits behind `[Authorize]`, which accepts the one-hour session JWT and never a personal access token, so a token cannot be used to manage tokens.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetAccessTokensAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.Classes.UserController.GetAccessTokensAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by other objects or threads to receive notice of cancellation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') containing the token descriptions, or an authorization error, or 500 when they could not be read\.

<a name='DiGi.User.WebAPI.Classes.UserController.GetAssistantAccessAsync(System.Threading.CancellationToken)'></a>

## UserController\.GetAssistantAccessAsync\(CancellationToken\) Method

Says which AI models the DiGi assistants may answer the authenticated user with\. The operator sets it per account in the GIS tray; it is Off until then\.

A caller that gets no 200 answer has to treat the account as Off.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetAssistantAccessAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.Classes.UserController.GetAssistantAccessAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by other objects or threads to receive notice of cancellation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') containing `AssistantAccess` as the number of [DiGi\.User\.Enums\.AssistantAccess](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.assistantaccess 'DiGi\.User\.Enums\.AssistantAccess'), or an authorization error\.

<a name='DiGi.User.WebAPI.Classes.UserController.GetModelsAsync(System.Threading.CancellationToken)'></a>

## UserController\.GetModelsAsync\(CancellationToken\) Method

Lists the AI models the authenticated user connected, in the order they were added\. A key is never returned, only its last characters\.

Session only, like every route of this group: a personal access token is refused.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetModelsAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.Classes.UserController.GetModelsAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by other objects or threads to receive notice of cancellation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') containing the connections, 401 without a session, or 500 when they could not be read\.

<a name='DiGi.User.WebAPI.Classes.UserController.GetModelSecretAsync(System.Guid,System.Threading.CancellationToken)'></a>

## UserController\.GetModelSecretAsync\(Guid, CancellationToken\) Method

Returns the encrypted key of a cloud connection of the authenticated user, for one call of the web server, and notes the time of that use\.

It is useless without the web server's secret, and a browser never needs it. It is closed to AI models.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetModelSecretAsync(System.Guid id, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.Classes.UserController.GetModelSecretAsync(System.Guid,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The identifier of the connection\.

<a name='DiGi.User.WebAPI.Classes.UserController.GetModelSecretAsync(System.Guid,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by other objects or threads to receive notice of cancellation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') containing the [DiGi\.User\.Classes\.UserModelKey](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.usermodelkey 'DiGi\.User\.Classes\.UserModelKey'), 401 without a session, 403 for a call of an AI model, 404 when this account has no such connection or it has no key\.

<a name='DiGi.User.WebAPI.Classes.UserController.GetProtectedDataAsync(System.Threading.CancellationToken)'></a>

## UserController\.GetProtectedDataAsync\(CancellationToken\) Method

Retrieves the stored record of the authenticated user\.

The record is read for the email carried by the presented token, so a caller can only ever read itself.
            The credential columns are not part of the [DiGi\.User\.Classes\.User](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.user 'DiGi\.User\.Classes\.User') payload and are never returned.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetProtectedDataAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.Classes.UserController.GetProtectedDataAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by other objects or threads to receive notice of cancellation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') containing the stored user, a not found result, or an authorization error\.

<a name='DiGi.User.WebAPI.Classes.UserController.GetSession()'></a>

## UserController\.GetSession\(\) Method

Introspects the current session, returning the identity and token metadata of the presented token, and in `AuthTime` when the user last signed in with their password \(null for a token issued before this was recorded\)\.

```csharp
public Microsoft.AspNetCore.Mvc.IActionResult GetSession();
```

#### Returns
[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') containing the session information, or an authorization error\.

<a name='DiGi.User.WebAPI.Classes.UserController.GetSharedDataWriterAsync(System.Threading.CancellationToken)'></a>

## UserController\.GetSharedDataWriterAsync\(CancellationToken\) Method

Says whether the authenticated account may write shared data\. The operator switches it on per account in the GIS tray; it is off until then\.

The value is read from the database at the moment of asking, with no cache, so a switch-off shows in the very next answer.

A missing account, a missing column or a database error answers false, and a caller that gets no 200 answer has to treat the account as unable to write.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetSharedDataWriterAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.Classes.UserController.GetSharedDataWriterAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by other objects or threads to receive notice of cancellation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') containing `SharedDataWriter` as a boolean, or an authorization error\.

<a name='DiGi.User.WebAPI.Classes.UserController.LoginAsync(DiGi.User.Classes.UserLogin,System.Threading.CancellationToken)'></a>

## UserController\.LoginAsync\(UserLogin, CancellationToken\) Method

Authenticates a user against the credential stored in PostgreSQL and generates a JWT security token carrying a
fresh session identifier \(jti claim\)\.

Every outcome that is not an exact password match answers 401, and all of them take the same time: an
            unknown email, an account whose credential was never set, and a wrong password are indistinguishable to the
            caller. The server log distinguishes them.

Failures are counted against the address the request arrives from, with two limits in
            [Window](DiGi.User.WebAPI.Constants.md#DiGi.User.WebAPI.Constants.SignIn.Window 'DiGi\.User\.WebAPI\.Constants\.SignIn\.Window') ([FailuresPerAccountAndAddress](DiGi.User.WebAPI.Constants.md#DiGi.User.WebAPI.Constants.SignIn.FailuresPerAccountAndAddress 'DiGi\.User\.WebAPI\.Constants\.SignIn\.FailuresPerAccountAndAddress') for an
            account and an address together, [FailuresPerAddress](DiGi.User.WebAPI.Constants.md#DiGi.User.WebAPI.Constants.SignIn.FailuresPerAddress 'DiGi\.User\.WebAPI\.Constants\.SignIn\.FailuresPerAddress') for an address): the
            failure that reaches a limit answers `429` with a `Retry-After` naming when the oldest counted
            failure ages out, and the answer is the same for an account that exists and one that does not, because
            both count. <b>A correct password is accepted whatever the counters say</b> - the limit slows guessing
            and never keeps the owner of an account out of it - so only failures are counted, and no account is ever
            locked: a window that has passed counts nothing. The address is the one the request arrives from;
            `CF-Connecting-IP` is read only from the deployment's own proxy and
            [ClientAddressHeaderName](DiGi.User.WebAPI.Constants.md#DiGi.User.WebAPI.Constants.SignIn.ClientAddressHeaderName 'DiGi\.User\.WebAPI\.Constants\.SignIn\.ClientAddressHeaderName') only from its own relays (see
            [ClientAddress\(HttpContext\)](DiGi.User.WebAPI.Classes.md#DiGi.User.WebAPI.Classes.SignInAttemptLimiter.ClientAddress(Microsoft.AspNetCore.Http.HttpContext) 'DiGi\.User\.WebAPI\.Classes\.SignInAttemptLimiter\.ClientAddress\(Microsoft\.AspNetCore\.Http\.HttpContext\)')), so a caller cannot choose which counter it is
            counted against by sending a header.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> LoginAsync(DiGi.User.Classes.UserLogin userLogin, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.Classes.UserController.LoginAsync(DiGi.User.Classes.UserLogin,System.Threading.CancellationToken).userLogin'></a>

`userLogin` [DiGi\.User\.Classes\.UserLogin](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.userlogin 'DiGi\.User\.Classes\.UserLogin')

The login credentials of the user\.

<a name='DiGi.User.WebAPI.Classes.UserController.LoginAsync(DiGi.User.Classes.UserLogin,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by other objects or threads to receive notice of cancellation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') containing the generated token upon success; an unauthorized result for a credential that does not match; 429 with a `Retry-After` header when this address has reached a limit of failures\.

<a name='DiGi.User.WebAPI.Classes.UserController.Logout()'></a>

## UserController\.Logout\(\) Method

Terminates the current session by revoking the presented token until its natural expiration; every subsequent request carrying it is rejected\.

```csharp
public Microsoft.AspNetCore.Mvc.IActionResult Logout();
```

#### Returns
[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') confirming the revocation, a bad request when the token cannot be revoked, or an authorization error\.

<a name='DiGi.User.WebAPI.Classes.UserController.ReadPresentedToken()'></a>

## UserController\.ReadPresentedToken\(\) Method

Reads the bearer token from the Authorization header, already validated by the authentication middleware for any authorized action\.

```csharp
private System.IdentityModel.Tokens.Jwt.JwtSecurityToken? ReadPresentedToken();
```

#### Returns
[System\.IdentityModel\.Tokens\.Jwt\.JwtSecurityToken](https://learn.microsoft.com/en-us/dotnet/api/system.identitymodel.tokens.jwt.jwtsecuritytoken 'System\.IdentityModel\.Tokens\.Jwt\.JwtSecurityToken')  
The presented [System\.IdentityModel\.Tokens\.Jwt\.JwtSecurityToken](https://learn.microsoft.com/en-us/dotnet/api/system.identitymodel.tokens.jwt.jwtsecuritytoken 'System\.IdentityModel\.Tokens\.Jwt\.JwtSecurityToken'), or null when the header does not carry a bearer token\.

<a name='DiGi.User.WebAPI.Classes.UserController.Refresh()'></a>

## UserController\.Refresh\(\) Method

Issues a new token for the identity of the presented token, starting an independent session; the presented token remains valid until its own expiration\.

The time of the last sign-in with a password is copied unchanged, so refreshing never makes a session fresh.

```csharp
public Microsoft.AspNetCore.Mvc.IActionResult Refresh();
```

#### Returns
[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') containing the new token, or an authorization error\.

<a name='DiGi.User.WebAPI.Classes.UserController.RevokeAccessTokenAsync(System.Nullable_System.Guid_,System.Threading.CancellationToken)'></a>

## UserController\.RevokeAccessTokenAsync\(Nullable\<Guid\>, CancellationToken\) Method

Revokes one personal access token of the authenticated user; every later request carrying it is refused\. A token of another user is never matched, so it answers 404 like an unknown one\.

Session only (`[Authorize]`).

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> RevokeAccessTokenAsync(System.Nullable<System.Guid> id, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.Classes.UserController.RevokeAccessTokenAsync(System.Nullable_System.Guid_,System.Threading.CancellationToken).id'></a>

`id` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The identifier of the token\.

<a name='DiGi.User.WebAPI.Classes.UserController.RevokeAccessTokenAsync(System.Nullable_System.Guid_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by other objects or threads to receive notice of cancellation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult'): 200 when the token was revoked, 400 without an identifier, 404 when no active token of this user has it, 401 without a session\.

<a name='DiGi.User.WebAPI.Classes.UserController.SetModelDefaultAsync(System.Guid,System.Nullable_bool_,System.Threading.CancellationToken)'></a>

## UserController\.SetModelDefaultAsync\(Guid, Nullable\<bool\>, CancellationToken\) Method

Makes a connection of the authenticated user the one new chats start with, in place of any other, or takes that away from it, so that new chats start with DiGi's model again\.

Needs a fresh session, and is closed to AI models.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> SetModelDefaultAsync(System.Guid id, System.Nullable<bool> isDefault=null, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.Classes.UserController.SetModelDefaultAsync(System.Guid,System.Nullable_bool_,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The identifier of the connection\.

<a name='DiGi.User.WebAPI.Classes.UserController.SetModelDefaultAsync(System.Guid,System.Nullable_bool_,System.Threading.CancellationToken).isDefault'></a>

`isDefault` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

False to take the default away; absent or true to set it\.

<a name='DiGi.User.WebAPI.Classes.UserController.SetModelDefaultAsync(System.Guid,System.Nullable_bool_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by other objects or threads to receive notice of cancellation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult'): 200 when it was set, 401 without a session, 403 for a session that is not fresh or a call of an AI model, 404 when this account has no such connection\.

<a name='DiGi.User.WebAPI.Classes.UserController.SetModelTestResultAsync(System.Guid,DiGi.User.WebAPI.Classes.UserModelTestParameter,System.Threading.CancellationToken)'></a>

## UserController\.SetModelTestResultAsync\(Guid, UserModelTestParameter, CancellationToken\) Method

Stores the outcome of a test the web server made of a connection of the authenticated user, with the present time\.

It needs no fresh session, because a user may test a connection at any time, and is closed to AI models.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> SetModelTestResultAsync(System.Guid id, DiGi.User.WebAPI.Classes.UserModelTestParameter? userModelTestParameter, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.Classes.UserController.SetModelTestResultAsync(System.Guid,DiGi.User.WebAPI.Classes.UserModelTestParameter,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The identifier of the connection\.

<a name='DiGi.User.WebAPI.Classes.UserController.SetModelTestResultAsync(System.Guid,DiGi.User.WebAPI.Classes.UserModelTestParameter,System.Threading.CancellationToken).userModelTestParameter'></a>

`userModelTestParameter` [UserModelTestParameter](DiGi.User.WebAPI.Classes.md#DiGi.User.WebAPI.Classes.UserModelTestParameter 'DiGi\.User\.WebAPI\.Classes\.UserModelTestParameter')

The outcome\.

<a name='DiGi.User.WebAPI.Classes.UserController.SetModelTestResultAsync(System.Guid,DiGi.User.WebAPI.Classes.UserModelTestParameter,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by other objects or threads to receive notice of cancellation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult'): 200 when it was stored, 400 for a missing or unknown outcome, 401 without a session, 403 for a call of an AI model, 404 when this account has no such connection\.

<a name='DiGi.User.WebAPI.Classes.UserController.SetSettingsAsync(DiGi.User.WebAPI.Classes.UserSettings,System.Threading.CancellationToken)'></a>

## UserController\.SetSettingsAsync\(UserSettings, CancellationToken\) Method

Changes the settings of the authenticated user \- today, their first and last name \- and returns the stored record\.

The user changed is the one whose email the presented token carries, so a caller can only ever change itself. Only the names are written ([DiGi\.User\.PostgreSQL\.Classes\.UserPostgreSQLConverter\.SetUserNamesAsync\(System\.String,System\.String,System\.String,System\.Int32,System\.Threading\.CancellationToken\)](https://learn.microsoft.com/en-us/dotnet/api/digi.user.postgresql.classes.userpostgresqlconverter.setusernamesasync#digi-user-postgresql-classes-userpostgresqlconverter-setusernamesasync(system-string-system-string-system-string-system-int32-system-threading-cancellationtoken) 'DiGi\.User\.PostgreSQL\.Classes\.UserPostgreSQLConverter\.SetUserNamesAsync\(System\.String,System\.String,System\.String,System\.Int32,System\.Threading\.CancellationToken\)')); the level and the credential cannot be reached from here.

Each name is trimmed and a blank one is cleared. A name longer than [UserNameMaxLength](DiGi.User.WebAPI.Constants.md#DiGi.User.WebAPI.Constants.Default.UserNameMaxLength 'DiGi\.User\.WebAPI\.Constants\.Default\.UserNameMaxLength') characters, or holding a control character, is refused with 400 and nothing is written ([TryGetUserName\(string, string\)](DiGi.User.WebAPI.md#DiGi.User.WebAPI.Query.TryGetUserName(string,string) 'DiGi\.User\.WebAPI\.Query\.TryGetUserName\(string, string\)')).

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> SetSettingsAsync(DiGi.User.WebAPI.Classes.UserSettings? userSettings, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.Classes.UserController.SetSettingsAsync(DiGi.User.WebAPI.Classes.UserSettings,System.Threading.CancellationToken).userSettings'></a>

`userSettings` [UserSettings](DiGi.User.WebAPI.Classes.md#DiGi.User.WebAPI.Classes.UserSettings 'DiGi\.User\.WebAPI\.Classes\.UserSettings')

The new settings\.

<a name='DiGi.User.WebAPI.Classes.UserController.SetSettingsAsync(DiGi.User.WebAPI.Classes.UserSettings,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by other objects or threads to receive notice of cancellation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') containing the stored user, a bad request, a not found result, or an authorization error\.

<a name='DiGi.User.WebAPI.Classes.UserController.UpdateModelAsync(System.Guid,DiGi.User.WebAPI.Classes.UserModelParameter,System.Threading.CancellationToken)'></a>

## UserController\.UpdateModelAsync\(Guid, UserModelParameter, CancellationToken\) Method

Changes the name and the model of a connection of the authenticated user and, when the body holds one, replaces its key\. The kind, the service and the machine never change\.

Needs a fresh session, and is closed to AI models.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> UpdateModelAsync(System.Guid id, DiGi.User.WebAPI.Classes.UserModelParameter? userModelParameter, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.Classes.UserController.UpdateModelAsync(System.Guid,DiGi.User.WebAPI.Classes.UserModelParameter,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The identifier of the connection\.

<a name='DiGi.User.WebAPI.Classes.UserController.UpdateModelAsync(System.Guid,DiGi.User.WebAPI.Classes.UserModelParameter,System.Threading.CancellationToken).userModelParameter'></a>

`userModelParameter` [UserModelParameter](DiGi.User.WebAPI.Classes.md#DiGi.User.WebAPI.Classes.UserModelParameter 'DiGi\.User\.WebAPI\.Classes\.UserModelParameter')

The new name and model, and the new encrypted key or null to keep the stored one\.

<a name='DiGi.User.WebAPI.Classes.UserController.UpdateModelAsync(System.Guid,DiGi.User.WebAPI.Classes.UserModelParameter,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by other objects or threads to receive notice of cancellation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult'): 200 when it was changed, 400 for an invalid value, 401 without a session, 403 for a session that is not fresh or a call of an AI model, 404 when this account has no such connection, 409 when the name is taken, 500 when it could not be stored\.

<a name='DiGi.User.WebAPI.Classes.UserModelKeyParameter'></a>

## UserModelKeyParameter Class

The encrypted API key inside a [UserModelParameter](DiGi.User.WebAPI.Classes.md#DiGi.User.WebAPI.Classes.UserModelParameter 'DiGi\.User\.WebAPI\.Classes\.UserModelParameter')\.

```csharp
public class UserModelKeyParameter
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → UserModelKeyParameter
### Properties

<a name='DiGi.User.WebAPI.Classes.UserModelKeyParameter.Encrypted'></a>

## UserModelKeyParameter\.Encrypted Property

Gets or sets the AES\-256\-GCM ciphertext followed by its 16\-byte tag, as Base64\.

```csharp
public string? Encrypted { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.Classes.UserModelKeyParameter.Hint'></a>

## UserModelKeyParameter\.Hint Property

Gets or sets the last characters of the key, at most [KeyHintMaxLength](DiGi.User.WebAPI.Constants.md#DiGi.User.WebAPI.Constants.UserModel.KeyHintMaxLength 'DiGi\.User\.WebAPI\.Constants\.UserModel\.KeyHintMaxLength'), by which the user recognises it\.

```csharp
public string? Hint { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.Classes.UserModelKeyParameter.Nonce'></a>

## UserModelKeyParameter\.Nonce Property

Gets or sets the 12\-byte nonce, as Base64\.

```csharp
public string? Nonce { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.Classes.UserModelKeyParameter.Version'></a>

## UserModelKeyParameter\.Version Property

Gets or sets the number of the web server's secret the key was encrypted with, from 1\.

```csharp
public int Version { get; set; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.User.WebAPI.Classes.UserModelParameter'></a>

## UserModelParameter Class

The body of `POST user/models` and `POST user/models/{id}/update`: an AI model the signed\-in user connects or changes\.

The web server sends it, after it encrypted the key. The key itself never reaches this service.

```csharp
public class UserModelParameter
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → UserModelParameter
### Properties

<a name='DiGi.User.WebAPI.Classes.UserModelParameter.Id'></a>

## UserModelParameter\.Id Property

Gets or sets the identifier of a new connection\. The web server chooses it, because the encrypted key is bound to it\. Ignored by an update, which reads it from the path\.

```csharp
public System.Nullable<System.Guid> Id { get; set; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.User.WebAPI.Classes.UserModelParameter.Key'></a>

## UserModelParameter\.Key Property

Gets or sets the encrypted key\. Required for a new cloud connection; null in an update keeps the stored key\.

```csharp
public DiGi.User.WebAPI.Classes.UserModelKeyParameter? Key { get; set; }
```

#### Property Value
[UserModelKeyParameter](DiGi.User.WebAPI.Classes.md#DiGi.User.WebAPI.Classes.UserModelKeyParameter 'DiGi\.User\.WebAPI\.Classes\.UserModelKeyParameter')

<a name='DiGi.User.WebAPI.Classes.UserModelParameter.Kind'></a>

## UserModelParameter\.Kind Property

Gets or sets where the model runs\. Ignored by an update: it never changes\.

```csharp
public DiGi.User.Enums.UserModelKind Kind { get; set; }
```

#### Property Value
[DiGi\.User\.Enums\.UserModelKind](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.usermodelkind 'DiGi\.User\.Enums\.UserModelKind')

<a name='DiGi.User.WebAPI.Classes.UserModelParameter.Model'></a>

## UserModelParameter\.Model Property

Gets or sets the model, as the service or the local program names it\. Required\.

```csharp
public string? Model { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.Classes.UserModelParameter.Name'></a>

## UserModelParameter\.Name Property

Gets or sets the name the user gives the connection, unique within the account\. Required\.

```csharp
public string? Name { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.Classes.UserModelParameter.NodeId'></a>

## UserModelParameter\.NodeId Property

Gets or sets the machine the model runs on; null for a cloud service\. Ignored by an update\.

```csharp
public System.Nullable<System.Guid> NodeId { get; set; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.User.WebAPI.Classes.UserModelParameter.Provider'></a>

## UserModelParameter\.Provider Property

Gets or sets the name of the cloud service; null for a model on the user's own computer\. Ignored by an update: the encrypted key is bound to it\.

```csharp
public string? Provider { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.Classes.UserModelTestParameter'></a>

## UserModelTestParameter Class

The body of `POST user/models/{id}/test`: the outcome of a test the web server made\.

```csharp
public class UserModelTestParameter
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → UserModelTestParameter
### Properties

<a name='DiGi.User.WebAPI.Classes.UserModelTestParameter.TestResult'></a>

## UserModelTestParameter\.TestResult Property

Gets or sets the outcome\. Required\.

```csharp
public System.Nullable<DiGi.User.Enums.UserModelTestResult> TestResult { get; set; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[DiGi\.User\.Enums\.UserModelTestResult](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.usermodeltestresult 'DiGi\.User\.Enums\.UserModelTestResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.User.WebAPI.Classes.UserSettings'></a>

## UserSettings Class

The settings a signed\-in user changes about themselves through `POST /user/settings`: today, their first and last name\.

These two property names are the wire contract of that endpoint and must match `DiGi.User.WebAPI.UI.Classes.UserSettingsParameter`, which relays them over HTTP: nothing checks them at compile time, so diff them by hand whenever either moves (Coding - WebAPI Contracts, section 5).

The email, the level and the credential are deliberately absent: the user is the one the bearer token names, and nothing here can change who that is or what they may do.

```csharp
public class UserSettings
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → UserSettings
### Properties

<a name='DiGi.User.WebAPI.Classes.UserSettings.FirstName'></a>

## UserSettings\.FirstName Property

Gets or sets the first name; blank or null clears it\.

```csharp
public string? FirstName { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.Classes.UserSettings.LastName'></a>

## UserSettings\.LastName Property

Gets or sets the last name; blank or null clears it\.

```csharp
public string? LastName { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')