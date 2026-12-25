#### [DiGi\.User\.WebAPI](DiGi.User.WebAPI.Overview.md 'DiGi\.User\.WebAPI\.Overview')

## DiGi\.User\.WebAPI\.Classes Namespace
### Classes

<a name='DiGi.User.WebAPI.Classes.AssistantSettingParameter'></a>

## AssistantSettingParameter Class

The body of `POST user/assistant/settings`: one assistant limit and the value the signed\-in user gives their own account, or null to take it away\.

```csharp
public class AssistantSettingParameter
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → AssistantSettingParameter
### Properties

<a name='DiGi.User.WebAPI.Classes.AssistantSettingParameter.Key'></a>

## AssistantSettingParameter\.Key Property

Gets or sets the name of the key\. Only `assistant.ownMessagesPerDay` may be set by a user; any other name is refused\.

```csharp
public string? Key { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.Classes.AssistantSettingParameter.Value'></a>

## AssistantSettingParameter\.Value Property

Gets or sets the new value of the account's own setting; null resets it, so the allowed value counts again\. A value looser than the allowed one, or outside the range of the key, is refused\.

```csharp
public System.Nullable<long> Value { get; set; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.User.WebAPI.Classes.AssistantUsageParameter'></a>

## AssistantUsageParameter Class

The body of `POST user/assistant/usage`: the messages the web server served today on a model, added to today's count\. The route answers with the totals of the day\.

```csharp
public class AssistantUsageParameter
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → AssistantUsageParameter
### Properties

<a name='DiGi.User.WebAPI.Classes.AssistantUsageParameter.Messages'></a>

## AssistantUsageParameter\.Messages Property

Gets or sets the number of messages to add; a negative number is refused\.

```csharp
public int Messages { get; set; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.User.WebAPI.Classes.AssistantUsageParameter.OwnModel'></a>

## AssistantUsageParameter\.OwnModel Property

Gets or sets whether the messages ran on the user's own model; false counts the messages on DiGi's model\.

```csharp
public bool OwnModel { get; set; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.User.WebAPI.Classes.AssistantUsageParameter.Tokens'></a>

## AssistantUsageParameter\.Tokens Property

Gets or sets the number of tokens to add; a negative number is refused\.

```csharp
public long Tokens { get; set; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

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

Which address a request is counted against is decided by [DiGi\.WebAPI\.Query\.ClientAddress\(Microsoft\.AspNetCore\.Http\.HttpContext,DiGi\.WebAPI\.Classes\.ClientAddressOptions\)](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.query.clientaddress#digi-webapi-query-clientaddress(microsoft-aspnetcore-http-httpcontext-digi-webapi-classes-clientaddressoptions) 'DiGi\.WebAPI\.Query\.ClientAddress\(Microsoft\.AspNetCore\.Http\.HttpContext,DiGi\.WebAPI\.Classes\.ClientAddressOptions\)')
            with the options this limiter was created with - one rule shared by every limit that is per address, rather
            than a copy here that would drift apart from the others (DiGi-Organization/DiGi.WebAPI#9).

```csharp
public class SignInAttemptLimiter
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → SignInAttemptLimiter
### Constructors

<a name='DiGi.User.WebAPI.Classes.SignInAttemptLimiter.SignInAttemptLimiter(DiGi.WebAPI.Classes.ClientAddressOptions,System.TimeProvider)'></a>

## SignInAttemptLimiter\(ClientAddressOptions, TimeProvider\) Constructor

Initializes a new instance of the [SignInAttemptLimiter](DiGi.User.WebAPI.Classes.md#DiGi.User.WebAPI.Classes.SignInAttemptLimiter 'DiGi\.User\.WebAPI\.Classes\.SignInAttemptLimiter') class\.

```csharp
public SignInAttemptLimiter(DiGi.WebAPI.Classes.ClientAddressOptions? clientAddressOptions=null, System.TimeProvider? timeProvider=null);
```
#### Parameters

<a name='DiGi.User.WebAPI.Classes.SignInAttemptLimiter.SignInAttemptLimiter(DiGi.WebAPI.Classes.ClientAddressOptions,System.TimeProvider).clientAddressOptions'></a>

`clientAddressOptions` [DiGi\.WebAPI\.Classes\.ClientAddressOptions](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.clientaddressoptions 'DiGi\.WebAPI\.Classes\.ClientAddressOptions')

The proxies and relays whose forwarded headers are accepted when an address is resolved \(see [ClientAddress\(HttpContext\)](DiGi.User.WebAPI.Classes.md#DiGi.User.WebAPI.Classes.SignInAttemptLimiter.ClientAddress(Microsoft.AspNetCore.Http.HttpContext) 'DiGi\.User\.WebAPI\.Classes\.SignInAttemptLimiter\.ClientAddress\(Microsoft\.AspNetCore\.Http\.HttpContext\)')\); null trusts nobody\.

<a name='DiGi.User.WebAPI.Classes.SignInAttemptLimiter.SignInAttemptLimiter(DiGi.WebAPI.Classes.ClientAddressOptions,System.TimeProvider).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock the window is measured against; null uses [System\.TimeProvider\.System](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider.system 'System\.TimeProvider\.System')\.
### Methods

<a name='DiGi.User.WebAPI.Classes.SignInAttemptLimiter.ClientAddress(Microsoft.AspNetCore.Http.HttpContext)'></a>

## SignInAttemptLimiter\.ClientAddress\(HttpContext\) Method

The address a request is counted against: [DiGi\.WebAPI\.Query\.ClientAddress\(Microsoft\.AspNetCore\.Http\.HttpContext,DiGi\.WebAPI\.Classes\.ClientAddressOptions\)](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.query.clientaddress#digi-webapi-query-clientaddress(microsoft-aspnetcore-http-httpcontext-digi-webapi-classes-clientaddressoptions) 'DiGi\.WebAPI\.Query\.ClientAddress\(Microsoft\.AspNetCore\.Http\.HttpContext,DiGi\.WebAPI\.Classes\.ClientAddressOptions\)') with the options
this limiter was created with\. The rule and its rationale live there, shared with every other limit that
is per address \(DiGi\-Organization/DiGi\.WebAPI\#9\)\.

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

Gets or sets the lifetime of the token in days, from 1 to [LifetimeDays\_Maximum](DiGi.User.WebAPI.Constants.md#DiGi.User.WebAPI.Constants.AccessToken.LifetimeDays_Maximum 'DiGi\.User\.WebAPI\.Constants\.AccessToken\.LifetimeDays\_Maximum'), or to [LifetimeDays\_Maximum\_NodeRun](DiGi.User.WebAPI.Constants.md#DiGi.User.WebAPI.Constants.AccessToken.LifetimeDays_Maximum_NodeRun 'DiGi\.User\.WebAPI\.Constants\.AccessToken\.LifetimeDays\_Maximum\_NodeRun') for a [DiGi\.WebAPI\.Constants\.AccessTokenScope\.NodeRun](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.constants.accesstokenscope.noderun 'DiGi\.WebAPI\.Constants\.AccessTokenScope\.NodeRun') token; null for [LifetimeDays\_Default](DiGi.User.WebAPI.Constants.md#DiGi.User.WebAPI.Constants.AccessToken.LifetimeDays_Default 'DiGi\.User\.WebAPI\.Constants\.AccessToken\.LifetimeDays\_Default'), or for the scope's longest where that is shorter\.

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

<a name='DiGi.User.WebAPI.Classes.UserAccessTokenValidator.IdentityAsync(string,System.Collections.Generic.IReadOnlyCollection_string_,System.Threading.CancellationToken)'></a>

## UserAccessTokenValidator\.IdentityAsync\(string, IReadOnlyCollection\<string\>, CancellationToken\) Method

Resolves the personal access token in an `Authorization: Bearer` header to its owner and to the token itself, for a route that takes more than one scope or that has to know which token called\.

```csharp
public System.Threading.Tasks.Task<DiGi.WebAPI.Classes.AccessTokenIdentity?> IdentityAsync(string? authorizationHeader, System.Collections.Generic.IReadOnlyCollection<string> scopes, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.Classes.UserAccessTokenValidator.IdentityAsync(string,System.Collections.Generic.IReadOnlyCollection_string_,System.Threading.CancellationToken).authorizationHeader'></a>

`authorizationHeader` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The value of the request's `Authorization` header, or null\.

<a name='DiGi.User.WebAPI.Classes.UserAccessTokenValidator.IdentityAsync(string,System.Collections.Generic.IReadOnlyCollection_string_,System.Threading.CancellationToken).scopes'></a>

`scopes` [System\.Collections\.Generic\.IReadOnlyCollection&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlycollection-1 'System\.Collections\.Generic\.IReadOnlyCollection\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlycollection-1 'System\.Collections\.Generic\.IReadOnlyCollection\`1')

The scopes the calling route accepts; a token issued for none of them is refused\.

<a name='DiGi.User.WebAPI.Classes.UserAccessTokenValidator.IdentityAsync(string,System.Collections.Generic.IReadOnlyCollection_string_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the lookup\.

Implements [IdentityAsync\(string, IReadOnlyCollection&lt;string&gt;, CancellationToken\)](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.interfaces.iaccesstokenvalidator.identityasync#digi-webapi-interfaces-iaccesstokenvalidator-identityasync(system-string-system-collections-generic-ireadonlycollection{system-string}-system-threading-cancellationtoken) 'DiGi\.WebAPI\.Interfaces\.IAccessTokenValidator\.IdentityAsync\(System\.String,System\.Collections\.Generic\.IReadOnlyCollection\{System\.String\},System\.Threading\.CancellationToken\)')

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.WebAPI\.Classes\.AccessTokenIdentity](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.accesstokenidentity 'DiGi\.WebAPI\.Classes\.AccessTokenIdentity')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The identity, or null when the header holds no personal access token, or the token is unknown, expired, revoked or issued for none of the accepted scopes\.

<a name='DiGi.User.WebAPI.Classes.UserController'></a>

## UserController Class

Controller responsible for handling user\-related operations, including authentication, session lifecycle and access to protected data\.

```csharp
public class UserController : DiGi.WebAPI.Classes.WebAPIController
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [Microsoft\.AspNetCore\.Mvc\.ControllerBase](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.controllerbase 'Microsoft\.AspNetCore\.Mvc\.ControllerBase') → [DiGi\.WebAPI\.Classes\.WebAPIController](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.webapicontroller 'DiGi\.WebAPI\.Classes\.WebAPIController') → UserController
### Constructors

<a name='DiGi.User.WebAPI.Classes.UserController.UserController(DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter,DiGi.User.WebAPI.Classes.SignInAttemptLimiter,DiGi.WebAPI.Classes.SessionValidityStore)'></a>

## UserController\(SecurityKeyManager, TokenRevocationStore, UserPostgreSQLConverter, SignInAttemptLimiter, SessionValidityStore\) Constructor

Initializes a new instance of the [UserController](DiGi.User.WebAPI.Classes.md#DiGi.User.WebAPI.Classes.UserController 'DiGi\.User\.WebAPI\.Classes\.UserController') class\.

This is deliberately the only public constructor: a second one makes the controller ambiguous to the
            activator and every endpoint answers 500 at request time, with the build still green.

```csharp
public UserController(DiGi.WebAPI.Classes.SecurityKeyManager securityKeyManager, DiGi.WebAPI.Classes.TokenRevocationStore tokenRevocationStore, DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter userPostgreSQLConverter, DiGi.User.WebAPI.Classes.SignInAttemptLimiter signInAttemptLimiter, DiGi.WebAPI.Classes.SessionValidityStore sessionValidityStore);
```
#### Parameters

<a name='DiGi.User.WebAPI.Classes.UserController.UserController(DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter,DiGi.User.WebAPI.Classes.SignInAttemptLimiter,DiGi.WebAPI.Classes.SessionValidityStore).securityKeyManager'></a>

`securityKeyManager` [DiGi\.WebAPI\.Classes\.SecurityKeyManager](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.securitykeymanager 'DiGi\.WebAPI\.Classes\.SecurityKeyManager')

The security key manager used for managing cryptographic keys\.

<a name='DiGi.User.WebAPI.Classes.UserController.UserController(DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter,DiGi.User.WebAPI.Classes.SignInAttemptLimiter,DiGi.WebAPI.Classes.SessionValidityStore).tokenRevocationStore'></a>

`tokenRevocationStore` [DiGi\.WebAPI\.Classes\.TokenRevocationStore](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.tokenrevocationstore 'DiGi\.WebAPI\.Classes\.TokenRevocationStore')

The token revocation store used for terminating sessions\.

<a name='DiGi.User.WebAPI.Classes.UserController.UserController(DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter,DiGi.User.WebAPI.Classes.SignInAttemptLimiter,DiGi.WebAPI.Classes.SessionValidityStore).userPostgreSQLConverter'></a>

`userPostgreSQLConverter` [DiGi\.User\.PostgreSQL\.Classes\.UserPostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.user.postgresql.classes.userpostgresqlconverter 'DiGi\.User\.PostgreSQL\.Classes\.UserPostgreSQLConverter')

The converter used to read users and their credentials from PostgreSQL\.

<a name='DiGi.User.WebAPI.Classes.UserController.UserController(DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter,DiGi.User.WebAPI.Classes.SignInAttemptLimiter,DiGi.WebAPI.Classes.SessionValidityStore).signInAttemptLimiter'></a>

`signInAttemptLimiter` [SignInAttemptLimiter](DiGi.User.WebAPI.Classes.md#DiGi.User.WebAPI.Classes.SignInAttemptLimiter 'DiGi\.User\.WebAPI\.Classes\.SignInAttemptLimiter')

The limiter counting failed sign\-in attempts against the address each one came from\.

<a name='DiGi.User.WebAPI.Classes.UserController.UserController(DiGi.WebAPI.Classes.SecurityKeyManager,DiGi.WebAPI.Classes.TokenRevocationStore,DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter,DiGi.User.WebAPI.Classes.SignInAttemptLimiter,DiGi.WebAPI.Classes.SessionValidityStore).sessionValidityStore'></a>

`sessionValidityStore` [DiGi\.WebAPI\.Classes\.SessionValidityStore](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.sessionvaliditystore 'DiGi\.WebAPI\.Classes\.SessionValidityStore')

The store refusing the sessions a password change has ended; the password change drops what it remembers of the account\.
### Methods

<a name='DiGi.User.WebAPI.Classes.UserController.AddAssistantUsageAsync(DiGi.User.WebAPI.Classes.AssistantUsageParameter,System.Threading.CancellationToken)'></a>

## UserController\.AddAssistantUsageAsync\(AssistantUsageParameter, CancellationToken\) Method

Adds the messages the web server served today on one kind of model to today's count, in one statement, and answers with the totals of the day\. A negative count is refused, so nobody can win room with it\.

Session only, and closed to AI models. The web server's call carries no such header. The body is JSON only, of at most [RequestByteCount\_Maximum](DiGi.User.WebAPI.Constants.md#DiGi.User.WebAPI.Constants.UserModel.RequestByteCount_Maximum 'DiGi\.User\.WebAPI\.Constants\.UserModel\.RequestByteCount\_Maximum') bytes.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> AddAssistantUsageAsync(DiGi.User.WebAPI.Classes.AssistantUsageParameter? assistantUsageParameter, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.Classes.UserController.AddAssistantUsageAsync(DiGi.User.WebAPI.Classes.AssistantUsageParameter,System.Threading.CancellationToken).assistantUsageParameter'></a>

`assistantUsageParameter` [AssistantUsageParameter](DiGi.User.WebAPI.Classes.md#DiGi.User.WebAPI.Classes.AssistantUsageParameter 'DiGi\.User\.WebAPI\.Classes\.AssistantUsageParameter')

The counts to add\.

<a name='DiGi.User.WebAPI.Classes.UserController.AddAssistantUsageAsync(DiGi.User.WebAPI.Classes.AssistantUsageParameter,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by other objects or threads to receive notice of cancellation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') containing the totals of the day, 400 for a missing body or a negative count, 401 without a session, 403 for a call of an AI model, 413 when the body is too large, 415 when it is not JSON, or 503 when the count could not be read or written\.

<a name='DiGi.User.WebAPI.Classes.UserController.ChangePasswordAsync(DiGi.User.WebAPI.Classes.UserPasswordParameter,System.Threading.CancellationToken)'></a>

## UserController\.ChangePasswordAsync\(UserPasswordParameter, CancellationToken\) Method

Changes the password of the authenticated user, ends every other session of the account and answers a new token for the calling one\.

The account is the one whose email the presented token carries. A current password that does not match is refused exactly like a wrong password at `user/login`: the same 401, the same work, and it counts against the same limits (429). The new password must pass [DiGi\.User\.PostgreSQL\.Query\.IsPasswordAcceptable\(System\.String,System\.String\)](https://learn.microsoft.com/en-us/dotnet/api/digi.user.postgresql.query.ispasswordacceptable#digi-user-postgresql-query-ispasswordacceptable(system-string-system-string) 'DiGi\.User\.PostgreSQL\.Query\.IsPasswordAcceptable\(System\.String,System\.String\)'), otherwise the answer is 400. Nothing is stored for either refusal.

The password, `users.sessions_valid_from` and the end of the personal access tokens - unless [EndAccessTokens](DiGi.User.WebAPI.Classes.md#DiGi.User.WebAPI.Classes.UserPasswordParameter.EndAccessTokens 'DiGi\.User\.WebAPI\.Classes\.UserPasswordParameter\.EndAccessTokens') is false - are written in one transaction. Every token signed in before that moment is then refused, the presented one included, and cannot be refreshed. The answered token counts as signed in at the moment of the change, because the current password has just been proven.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> ChangePasswordAsync(DiGi.User.WebAPI.Classes.UserPasswordParameter? userPasswordParameter, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.Classes.UserController.ChangePasswordAsync(DiGi.User.WebAPI.Classes.UserPasswordParameter,System.Threading.CancellationToken).userPasswordParameter'></a>

`userPasswordParameter` [UserPasswordParameter](DiGi.User.WebAPI.Classes.md#DiGi.User.WebAPI.Classes.UserPasswordParameter 'DiGi\.User\.WebAPI\.Classes\.UserPasswordParameter')

The current password, the new one and the choice about the personal access tokens\.

<a name='DiGi.User.WebAPI.Classes.UserController.ChangePasswordAsync(DiGi.User.WebAPI.Classes.UserPasswordParameter,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by other objects or threads to receive notice of cancellation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') containing the new token; 400 for a missing body or a refused new password; 401 without a session or for a wrong current password; 404 when the account is gone; 429 with a `Retry-After` header when a limit of failures is reached; 500 when the token cannot be issued; 503 when the presented session cannot be checked\.

<a name='DiGi.User.WebAPI.Classes.UserController.CreateAccessTokenAsync(DiGi.User.WebAPI.Classes.UserAccessTokenParameter,System.Threading.CancellationToken)'></a>

## UserController\.CreateAccessTokenAsync\(UserAccessTokenParameter, CancellationToken\) Method

Creates a personal access token for the authenticated user: a long\-lived, revocable credential limited to one scope \- [DiGi\.WebAPI\.Constants\.AccessTokenScope\.OrtoAreaRead](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.constants.accesstokenscope.ortoarearead 'DiGi\.WebAPI\.Constants\.AccessTokenScope\.OrtoAreaRead'), the default when the body omits it, [DiGi\.WebAPI\.Constants\.AccessTokenScope\.NodeRead](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.constants.accesstokenscope.noderead 'DiGi\.WebAPI\.Constants\.AccessTokenScope\.NodeRead') or [DiGi\.WebAPI\.Constants\.AccessTokenScope\.NodeRun](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.constants.accesstokenscope.noderun 'DiGi\.WebAPI\.Constants\.AccessTokenScope\.NodeRun') \- for a script or an AI model to act as this user without the one\-hour session\.

The secret is returned once, in `Token`, and never again: only its SHA-256 hash is stored ([AccessTokenHash\(string\)](DiGi.User.WebAPI.md#DiGi.User.WebAPI.Query.AccessTokenHash(string) 'DiGi\.User\.WebAPI\.Query\.AccessTokenHash\(string\)')). Every token expires - after [LifetimeDays\_Default](DiGi.User.WebAPI.Constants.md#DiGi.User.WebAPI.Constants.AccessToken.LifetimeDays_Default 'DiGi\.User\.WebAPI\.Constants\.AccessToken\.LifetimeDays\_Default') days unless the body asks for 1 to [LifetimeDays\_Maximum](DiGi.User.WebAPI.Constants.md#DiGi.User.WebAPI.Constants.AccessToken.LifetimeDays_Maximum 'DiGi\.User\.WebAPI\.Constants\.AccessToken\.LifetimeDays\_Maximum'); a [DiGi\.WebAPI\.Constants\.AccessTokenScope\.NodeRun](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.constants.accesstokenscope.noderun 'DiGi\.WebAPI\.Constants\.AccessTokenScope\.NodeRun') token after, and for at most, [LifetimeDays\_Maximum\_NodeRun](DiGi.User.WebAPI.Constants.md#DiGi.User.WebAPI.Constants.AccessToken.LifetimeDays_Maximum_NodeRun 'DiGi\.User\.WebAPI\.Constants\.AccessToken\.LifetimeDays\_Maximum\_NodeRun') days - and a user holds at most [ActiveTokenCount\_Maximum](DiGi.User.WebAPI.Constants.md#DiGi.User.WebAPI.Constants.AccessToken.ActiveTokenCount_Maximum 'DiGi\.User\.WebAPI\.Constants\.AccessToken\.ActiveTokenCount\_Maximum') active tokens.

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
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') containing the secret and the token description; 400 for a missing or too long name, a lifetime out of range or an unknown scope; 409 when the user already holds the maximum; 401 without a session; 500 when the token could not be stored\. A call with the subject header of an AI model answers 403 `NotForModels`\.

<a name='DiGi.User.WebAPI.Classes.UserController.CreateModelAsync(DiGi.User.WebAPI.Classes.UserModelParameter,System.Threading.CancellationToken)'></a>

## UserController\.CreateModelAsync\(UserModelParameter, CancellationToken\) Method

Connects an AI model to the authenticated user's account: a cloud service with an encrypted key, or a model on the user's own computer\. It is never the default at first\. At most the effective value of `assistant.maxOwnModels` connections may exist\.

Needs a fresh session (a password entered within [DiGi\.WebAPI\.Constants\.Session\.FreshMinutes](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.constants.session.freshminutes 'DiGi\.WebAPI\.Constants\.Session\.FreshMinutes') minutes), and is closed to AI models. The body is JSON only, of at most [RequestByteCount\_Maximum](DiGi.User.WebAPI.Constants.md#DiGi.User.WebAPI.Constants.UserModel.RequestByteCount_Maximum 'DiGi\.User\.WebAPI\.Constants\.UserModel\.RequestByteCount\_Maximum') bytes.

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
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult'): 200 when it was added, 400 for an invalid value, 401 without a session, 403 for a session that is not fresh or a call of an AI model, 404 when the account does not exist, 409 when the name or the identifier is taken or the account has the maximum, 413 when the body is too large, 415 when it is not JSON, 500 when it could not be stored, 503 when the limit could not be read\.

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
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') containing the token descriptions, or an authorization error, or 500 when they could not be read\. A call with the subject header of an AI model answers 403 `NotForModels`\.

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

<a name='DiGi.User.WebAPI.Classes.UserController.GetAssistantSettingsAsync(System.Threading.CancellationToken)'></a>

## UserController\.GetAssistantSettingsAsync\(CancellationToken\) Method

Gives the authenticated user the effective values of the five assistant limits, where each comes from, the value of each level, the defaults, the ranges and today's use of both kinds of model\. The web server reads it too, before it serves a message\.

Session only: a personal access token is refused, and so is a call of an AI model (403 `NotForModels`), which must not loosen its own limits.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetAssistantSettingsAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.Classes.UserController.GetAssistantSettingsAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by other objects or threads to receive notice of cancellation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') containing the settings and the use, 401 without a session, 403 for a call of an AI model, or 503 when they could not be read\.

<a name='DiGi.User.WebAPI.Classes.UserController.GetModelsAsync(System.Threading.CancellationToken)'></a>

## UserController\.GetModelsAsync\(CancellationToken\) Method

Lists the AI models the authenticated user connected, in the order they were added\. A key is never returned, only its last characters\.

Session only, like every route of this group: a personal access token is refused, and so is a call of an AI model (403 `NotForModels`).

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetModelsAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.Classes.UserController.GetModelsAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by other objects or threads to receive notice of cancellation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') containing the connections, 401 without a session, 403 for a call of an AI model, or 500 when they could not be read\.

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
            [DiGi\.WebAPI\.Constants\.ClientAddress\.HeaderName](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.constants.clientaddress.headername 'DiGi\.WebAPI\.Constants\.ClientAddress\.HeaderName') only from its own relays (see
            [ClientAddress\(HttpContext\)](DiGi.User.WebAPI.Classes.md#DiGi.User.WebAPI.Classes.SignInAttemptLimiter.ClientAddress(Microsoft.AspNetCore.Http.HttpContext) 'DiGi\.User\.WebAPI\.Classes\.SignInAttemptLimiter\.ClientAddress\(Microsoft\.AspNetCore\.Http\.HttpContext\)'), which is the shared rule of
            [DiGi\.WebAPI\.Query\.ClientAddress\(Microsoft\.AspNetCore\.Http\.HttpContext,DiGi\.WebAPI\.Classes\.ClientAddressOptions\)](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.query.clientaddress#digi-webapi-query-clientaddress(microsoft-aspnetcore-http-httpcontext-digi-webapi-classes-clientaddressoptions) 'DiGi\.WebAPI\.Query\.ClientAddress\(Microsoft\.AspNetCore\.Http\.HttpContext,DiGi\.WebAPI\.Classes\.ClientAddressOptions\)')), so a caller cannot choose which counter it is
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

<a name='DiGi.User.WebAPI.Classes.UserController.PasswordFailure(string)'></a>

## UserController\.PasswordFailure\(string\) Method

Counts a password that did not match and answers it: 401, or 429 with `Retry-After` when the failure reaches a limit\.

Failures are counted here, and only here: a correct password is accepted whatever the counters say, so a limit can only ever be reached through failures - which is what stops one caller's failures from keeping the owner of the account out of it. An unknown account counts the same, so the 429 does not tell the two apart either.

```csharp
private Microsoft.AspNetCore.Mvc.IActionResult PasswordFailure(string email);
```
#### Parameters

<a name='DiGi.User.WebAPI.Classes.UserController.PasswordFailure(string).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the account the password was presented for\.

#### Returns
[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')  
The refusal\.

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
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult'): 200 when the token was revoked, 400 without an identifier, 404 when no active token of this user has it, 401 without a session\. A call with the subject header of an AI model answers 403 `NotForModels`\.

<a name='DiGi.User.WebAPI.Classes.UserController.SetAssistantSettingAsync(DiGi.User.WebAPI.Classes.AssistantSettingParameter,System.Threading.CancellationToken)'></a>

## UserController\.SetAssistantSettingAsync\(AssistantSettingParameter, CancellationToken\) Method

Sets or resets the one assistant limit the signed\-in user owns for their own account: `assistant.ownMessagesPerDay`\. Only stricter values are kept \- the allowed value is the ceiling \- and a value outside the range of the key is refused; both refusals name the range\.

Needs a fresh session, and is closed to AI models. The body is JSON only, of at most [RequestByteCount\_Maximum](DiGi.User.WebAPI.Constants.md#DiGi.User.WebAPI.Constants.UserModel.RequestByteCount_Maximum 'DiGi\.User\.WebAPI\.Constants\.UserModel\.RequestByteCount\_Maximum') bytes.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> SetAssistantSettingAsync(DiGi.User.WebAPI.Classes.AssistantSettingParameter? assistantSettingParameter, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.Classes.UserController.SetAssistantSettingAsync(DiGi.User.WebAPI.Classes.AssistantSettingParameter,System.Threading.CancellationToken).assistantSettingParameter'></a>

`assistantSettingParameter` [AssistantSettingParameter](DiGi.User.WebAPI.Classes.md#DiGi.User.WebAPI.Classes.AssistantSettingParameter 'DiGi\.User\.WebAPI\.Classes\.AssistantSettingParameter')

The key and the new value, or null to reset it\.

<a name='DiGi.User.WebAPI.Classes.UserController.SetAssistantSettingAsync(DiGi.User.WebAPI.Classes.AssistantSettingParameter,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by other objects or threads to receive notice of cancellation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult'): 200 when it was stored, 400 for a value outside the range or looser than the allowed one, naming the range, 401 without a session, 403 for a session that is not fresh, a call of an AI model or a key the user may not set, 404 when the account does not exist, 413 when the body is too large, 415 when it is not JSON, 503 when the settings could not be read or stored\.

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
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult'): 200 when it was set, 401 without a session, 403 for a session that is not fresh or a call of an AI model, 404 when this account has no such connection, 413 when the body is too large, 415 when it is not JSON\.

<a name='DiGi.User.WebAPI.Classes.UserController.SetModelStatusAsync(System.Guid,DiGi.User.WebAPI.Classes.UserModelStatusParameter,System.Threading.CancellationToken)'></a>

## UserController\.SetModelStatusAsync\(Guid, UserModelStatusParameter, CancellationToken\) Method

Writes the status of a connection of the authenticated user in one call: the result of a test the web server made, the time of its last use, and its key encrypted again with a newer secret\. Every part is optional and nothing else changes; a key whose version is not higher than the stored one refuses the whole call, so a thief of a session cannot downgrade what the user's web server holds\.

It needs no fresh session, because a user may test a connection at any time, and is closed to AI models. The body is JSON only, of at most [RequestByteCount\_Maximum](DiGi.User.WebAPI.Constants.md#DiGi.User.WebAPI.Constants.UserModel.RequestByteCount_Maximum 'DiGi\.User\.WebAPI\.Constants\.UserModel\.RequestByteCount\_Maximum') bytes.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> SetModelStatusAsync(System.Guid id, DiGi.User.WebAPI.Classes.UserModelStatusParameter? userModelStatusParameter, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.Classes.UserController.SetModelStatusAsync(System.Guid,DiGi.User.WebAPI.Classes.UserModelStatusParameter,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The identifier of the connection\.

<a name='DiGi.User.WebAPI.Classes.UserController.SetModelStatusAsync(System.Guid,DiGi.User.WebAPI.Classes.UserModelStatusParameter,System.Threading.CancellationToken).userModelStatusParameter'></a>

`userModelStatusParameter` [UserModelStatusParameter](DiGi.User.WebAPI.Classes.md#DiGi.User.WebAPI.Classes.UserModelStatusParameter 'DiGi\.User\.WebAPI\.Classes\.UserModelStatusParameter')

The status to write; an empty body changes nothing\.

<a name='DiGi.User.WebAPI.Classes.UserController.SetModelStatusAsync(System.Guid,DiGi.User.WebAPI.Classes.UserModelStatusParameter,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by other objects or threads to receive notice of cancellation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult'): 200 when it was stored, 400 for a missing or unknown outcome or a malformed key, 401 without a session, 403 for a call of an AI model, 404 when this account has no such connection, 409 when the key is not encrypted with a newer secret, 413 when the body is too large, 415 when it is not JSON\.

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
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult'): 200 when it was changed, 400 for an invalid value, 401 without a session, 403 for a session that is not fresh or a call of an AI model, 404 when this account has no such connection, 409 when the name is taken, 413 when the body is too large, 415 when it is not JSON, 500 when it could not be stored\.

<a name='DiGi.User.WebAPI.Classes.UserDirectory'></a>

## UserDirectory Class

Reads accounts for DiGi\.Node from the user database \([DiGi\.Node\.Interfaces\.IUserDirectory](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.iuserdirectory 'DiGi\.Node\.Interfaces\.IUserDirectory')\), so that DiGi\.Node never holds the connection to it\.

Registered as a singleton by [InitializeAsync\(this IServiceCollection\)](DiGi.User.WebAPI.md#DiGi.User.WebAPI.Modify.InitializeAsync(thisMicrosoft.Extensions.DependencyInjection.IServiceCollection) 'DiGi\.User\.WebAPI\.Modify\.InitializeAsync\(this Microsoft\.Extensions\.DependencyInjection\.IServiceCollection\)'). It keeps no cache, and nothing caches its answers: every check reads the user database. A database error is logged and answered as a read that failed, never as an account that does not exist.

```csharp
public class UserDirectory : DiGi.Node.Interfaces.IUserDirectory
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → UserDirectory

Implements [DiGi\.Node\.Interfaces\.IUserDirectory](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.iuserdirectory 'DiGi\.Node\.Interfaces\.IUserDirectory')
### Constructors

<a name='DiGi.User.WebAPI.Classes.UserDirectory.UserDirectory(DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter)'></a>

## UserDirectory\(UserPostgreSQLConverter\) Constructor

Initializes a new instance of the [UserDirectory](DiGi.User.WebAPI.Classes.md#DiGi.User.WebAPI.Classes.UserDirectory 'DiGi\.User\.WebAPI\.Classes\.UserDirectory') class\.

```csharp
public UserDirectory(DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter userPostgreSQLConverter);
```
#### Parameters

<a name='DiGi.User.WebAPI.Classes.UserDirectory.UserDirectory(DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter).userPostgreSQLConverter'></a>

`userPostgreSQLConverter` [DiGi\.User\.PostgreSQL\.Classes\.UserPostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.user.postgresql.classes.userpostgresqlconverter 'DiGi\.User\.PostgreSQL\.Classes\.UserPostgreSQLConverter')

The converter the accounts are read through\.
### Methods

<a name='DiGi.User.WebAPI.Classes.UserDirectory.ExistingUserIdsAsync(System.Collections.Generic.IEnumerable_int_,int,System.Threading.CancellationToken)'></a>

## UserDirectory\.ExistingUserIdsAsync\(IEnumerable\<int\>, int, CancellationToken\) Method

Gets those of the identifiers that belong to an existing account\. This is the only answer from which an account is taken to be gone\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.List<int>?> ExistingUserIdsAsync(System.Collections.Generic.IEnumerable<int>? userIds, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.Classes.UserDirectory.ExistingUserIdsAsync(System.Collections.Generic.IEnumerable_int_,int,System.Threading.CancellationToken).userIds'></a>

`userIds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The identifiers\.

<a name='DiGi.User.WebAPI.Classes.UserDirectory.ExistingUserIdsAsync(System.Collections.Generic.IEnumerable_int_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a database command in seconds\.

<a name='DiGi.User.WebAPI.Classes.UserDirectory.ExistingUserIdsAsync(System.Collections.Generic.IEnumerable_int_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

Implements [ExistingUserIdsAsync\(IEnumerable&lt;int&gt;, int, CancellationToken\)](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.iuserdirectory.existinguseridsasync#digi-node-interfaces-iuserdirectory-existinguseridsasync(system-collections-generic-ienumerable{system-int32}-system-int32-system-threading-cancellationtoken) 'DiGi\.Node\.Interfaces\.IUserDirectory\.ExistingUserIdsAsync\(System\.Collections\.Generic\.IEnumerable\{System\.Int32\},System\.Int32,System\.Threading\.CancellationToken\)')

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The existing identifiers, empty when none exists; null when they could not be read, which says nothing about any account\.

<a name='DiGi.User.WebAPI.Classes.UserDirectory.IsSharedDataWriterAsync(int,int,System.Threading.CancellationToken)'></a>

## UserDirectory\.IsSharedDataWriterAsync\(int, int, CancellationToken\) Method

Gets the answer whether an account may write shared data\.

```csharp
public System.Threading.Tasks.Task<bool> IsSharedDataWriterAsync(int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.Classes.UserDirectory.IsSharedDataWriterAsync(int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The identifier of the account\.

<a name='DiGi.User.WebAPI.Classes.UserDirectory.IsSharedDataWriterAsync(int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a database command in seconds\.

<a name='DiGi.User.WebAPI.Classes.UserDirectory.IsSharedDataWriterAsync(int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

Implements [IsSharedDataWriterAsync\(int, int, CancellationToken\)](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.iuserdirectory.isshareddatawriterasync#digi-node-interfaces-iuserdirectory-isshareddatawriterasync(system-int32-system-int32-system-threading-cancellationtoken) 'DiGi\.Node\.Interfaces\.IUserDirectory\.IsSharedDataWriterAsync\(System\.Int32,System\.Int32,System\.Threading\.CancellationToken\)')

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the account may; false when it may not, does not exist or could not be read\.

<a name='DiGi.User.WebAPI.Classes.UserDirectory.NodeAccessTokensAsync(System.Nullable_int_,int,System.Threading.CancellationToken)'></a>

## UserDirectory\.NodeAccessTokensAsync\(Nullable\<int\>, int, CancellationToken\) Method

Gets the active personal access tokens of the node scopes: not revoked and not expired\. A token itself is never part of the answer\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.Classes.NodeAccessToken>?> NodeAccessTokensAsync(System.Nullable<int> userId=null, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.Classes.UserDirectory.NodeAccessTokensAsync(System.Nullable_int_,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The account, or null for every account\.

<a name='DiGi.User.WebAPI.Classes.UserDirectory.NodeAccessTokensAsync(System.Nullable_int_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a database command in seconds\.

<a name='DiGi.User.WebAPI.Classes.UserDirectory.NodeAccessTokensAsync(System.Nullable_int_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

Implements [NodeAccessTokensAsync\(Nullable&lt;int&gt;, int, CancellationToken\)](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.iuserdirectory.nodeaccesstokensasync#digi-node-interfaces-iuserdirectory-nodeaccesstokensasync(system-nullable{system-int32}-system-int32-system-threading-cancellationtoken) 'DiGi\.Node\.Interfaces\.IUserDirectory\.NodeAccessTokensAsync\(System\.Nullable\{System\.Int32\},System\.Int32,System\.Threading\.CancellationToken\)')

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeAccessToken](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeaccesstoken 'DiGi\.Node\.Classes\.NodeAccessToken')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The tokens, empty when there is none; null when they could not be read, which says nothing about any token\.

<a name='DiGi.User.WebAPI.Classes.UserDirectory.TryGetUserAsync(int,int,System.Threading.CancellationToken)'></a>

## UserDirectory\.TryGetUserAsync\(int, int, CancellationToken\) Method

Gets the account with an identifier\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.Classes.NodeUserResult?> TryGetUserAsync(int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.Classes.UserDirectory.TryGetUserAsync(int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The identifier of the account\.

<a name='DiGi.User.WebAPI.Classes.UserDirectory.TryGetUserAsync(int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a database command in seconds\.

<a name='DiGi.User.WebAPI.Classes.UserDirectory.TryGetUserAsync(int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

Implements [TryGetUserAsync\(int, int, CancellationToken\)](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.iuserdirectory.trygetuserasync#digi-node-interfaces-iuserdirectory-trygetuserasync(system-int32-system-int32-system-threading-cancellationtoken) 'DiGi\.Node\.Interfaces\.IUserDirectory\.TryGetUserAsync\(System\.Int32,System\.Int32,System\.Threading\.CancellationToken\)')

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Classes\.NodeUserResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuserresult 'DiGi\.Node\.Classes\.NodeUserResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer, holding no account when there is no such account; null when the accounts could not be read, which says nothing about any account\.

<a name='DiGi.User.WebAPI.Classes.UserDirectory.TryGetUserAsync(string,int,System.Threading.CancellationToken)'></a>

## UserDirectory\.TryGetUserAsync\(string, int, CancellationToken\) Method

Gets the account with an email\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.Classes.NodeUserResult?> TryGetUserAsync(string? email, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.Classes.UserDirectory.TryGetUserAsync(string,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email\.

<a name='DiGi.User.WebAPI.Classes.UserDirectory.TryGetUserAsync(string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a database command in seconds\.

<a name='DiGi.User.WebAPI.Classes.UserDirectory.TryGetUserAsync(string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

Implements [TryGetUserAsync\(string, int, CancellationToken\)](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.iuserdirectory.trygetuserasync#digi-node-interfaces-iuserdirectory-trygetuserasync(system-string-system-int32-system-threading-cancellationtoken) 'DiGi\.Node\.Interfaces\.IUserDirectory\.TryGetUserAsync\(System\.String,System\.Int32,System\.Threading\.CancellationToken\)')

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Classes\.NodeUserResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuserresult 'DiGi\.Node\.Classes\.NodeUserResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer, holding no account when there is no such account; null when the accounts could not be read, which says nothing about any account\.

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

<a name='DiGi.User.WebAPI.Classes.UserModelStatusParameter'></a>

## UserModelStatusParameter Class

The body of `POST user/models/{id}/status`: what the web server learned about a connection \- the result of a test, the time of the last use, and the same key encrypted again with a newer secret\. Every part is optional, and nothing outside these three changes\.

The web server sends it. The key itself never reaches this service, and no answer of the route carries it back.

```csharp
public class UserModelStatusParameter
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → UserModelStatusParameter
### Properties

<a name='DiGi.User.WebAPI.Classes.UserModelStatusParameter.Key'></a>

## UserModelStatusParameter\.Key Property

Gets or sets the key encrypted again with a newer secret; null keeps the stored key\. A version that is not higher than the stored one refuses the whole call\.

```csharp
public DiGi.User.WebAPI.Classes.UserModelKeyParameter? Key { get; set; }
```

#### Property Value
[UserModelKeyParameter](DiGi.User.WebAPI.Classes.md#DiGi.User.WebAPI.Classes.UserModelKeyParameter 'DiGi\.User\.WebAPI\.Classes\.UserModelKeyParameter')

<a name='DiGi.User.WebAPI.Classes.UserModelStatusParameter.TestResult'></a>

## UserModelStatusParameter\.TestResult Property

Gets or sets the outcome of a test the web server made; null leaves the stored outcome alone\.

```csharp
public System.Nullable<DiGi.User.Enums.UserModelTestResult> TestResult { get; set; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[DiGi\.User\.Enums\.UserModelTestResult](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.usermodeltestresult 'DiGi\.User\.Enums\.UserModelTestResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.User.WebAPI.Classes.UserModelStatusParameter.Used'></a>

## UserModelStatusParameter\.Used Property

Gets or sets the time of the last use of the connection; null leaves the stored time alone\.

```csharp
public System.Nullable<System.DateTimeOffset> Used { get; set; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.User.WebAPI.Classes.UserPasswordParameter'></a>

## UserPasswordParameter Class

The body of `POST user/password/change`: the current password of the signed\-in user, the new one, and what happens to their personal access tokens\.

These property names are the wire contract of that route: a relay sends them over HTTP and nothing checks them at compile time (Coding - WebAPI Contracts, section 5).

The account is not named here: it is the one the bearer token carries.

```csharp
public class UserPasswordParameter
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → UserPasswordParameter
### Properties

<a name='DiGi.User.WebAPI.Classes.UserPasswordParameter.CurrentPassword'></a>

## UserPasswordParameter\.CurrentPassword Property

Gets or sets the password the account has now\. Required\.

```csharp
public string? CurrentPassword { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.Classes.UserPasswordParameter.EndAccessTokens'></a>

## UserPasswordParameter\.EndAccessTokens Property

Gets or sets whether the personal access tokens of the account end with the password; null, as when the body does not send it, ends them\.

```csharp
public System.Nullable<bool> EndAccessTokens { get; set; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.User.WebAPI.Classes.UserPasswordParameter.NewPassword'></a>

## UserPasswordParameter\.NewPassword Property

Gets or sets the password to set, checked by [DiGi\.User\.PostgreSQL\.Query\.IsPasswordAcceptable\(System\.String,System\.String\)](https://learn.microsoft.com/en-us/dotnet/api/digi.user.postgresql.query.ispasswordacceptable#digi-user-postgresql-query-ispasswordacceptable(system-string-system-string) 'DiGi\.User\.PostgreSQL\.Query\.IsPasswordAcceptable\(System\.String,System\.String\)')\. Required\.

```csharp
public string? NewPassword { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.Classes.UserSessionsValidFromProvider'></a>

## UserSessionsValidFromProvider Class

Reads `users.sessions_valid_from` for [DiGi\.WebAPI\.Classes\.SessionValidityStore](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.sessionvaliditystore 'DiGi\.WebAPI\.Classes\.SessionValidityStore'), which refuses the sessions a password change has ended\.

Registered as a singleton by [InitializeAsync\(this IServiceCollection\)](DiGi.User.WebAPI.md#DiGi.User.WebAPI.Modify.InitializeAsync(thisMicrosoft.Extensions.DependencyInjection.IServiceCollection) 'DiGi\.User\.WebAPI\.Modify\.InitializeAsync\(this Microsoft\.Extensions\.DependencyInjection\.IServiceCollection\)'). A value that cannot be read throws, so that the store denies: null would let every session of the account through.

```csharp
public class UserSessionsValidFromProvider : DiGi.WebAPI.Interfaces.ISessionsValidFromProvider
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → UserSessionsValidFromProvider

Implements [DiGi\.WebAPI\.Interfaces\.ISessionsValidFromProvider](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.interfaces.isessionsvalidfromprovider 'DiGi\.WebAPI\.Interfaces\.ISessionsValidFromProvider')
### Constructors

<a name='DiGi.User.WebAPI.Classes.UserSessionsValidFromProvider.UserSessionsValidFromProvider(DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter)'></a>

## UserSessionsValidFromProvider\(UserPostgreSQLConverter\) Constructor

Initializes a new instance of the [UserSessionsValidFromProvider](DiGi.User.WebAPI.Classes.md#DiGi.User.WebAPI.Classes.UserSessionsValidFromProvider 'DiGi\.User\.WebAPI\.Classes\.UserSessionsValidFromProvider') class\.

```csharp
public UserSessionsValidFromProvider(DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter userPostgreSQLConverter);
```
#### Parameters

<a name='DiGi.User.WebAPI.Classes.UserSessionsValidFromProvider.UserSessionsValidFromProvider(DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter).userPostgreSQLConverter'></a>

`userPostgreSQLConverter` [DiGi\.User\.PostgreSQL\.Classes\.UserPostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.user.postgresql.classes.userpostgresqlconverter 'DiGi\.User\.PostgreSQL\.Classes\.UserPostgreSQLConverter')

The converter whose connection data addresses the user database\.
### Methods

<a name='DiGi.User.WebAPI.Classes.UserSessionsValidFromProvider.SessionsValidFromAsync(string,System.Threading.CancellationToken)'></a>

## UserSessionsValidFromProvider\.SessionsValidFromAsync\(string, CancellationToken\) Method

Reads from when the sessions of one account are valid\.

A database whose users table does not have the column yet answers null: only a write adds the column, a password change among them, so no moment has been stored there. Without this every signed-in request would be refused between a deployment and the first write.

```csharp
public System.Threading.Tasks.Task<System.Nullable<System.DateTimeOffset>> SessionsValidFromAsync(string email, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.Classes.UserSessionsValidFromProvider.SessionsValidFromAsync(string,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The e\-mail of the account\.

<a name='DiGi.User.WebAPI.Classes.UserSessionsValidFromProvider.SessionsValidFromAsync(string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the lookup\.

Implements [SessionsValidFromAsync\(string, CancellationToken\)](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.interfaces.isessionsvalidfromprovider.sessionsvalidfromasync#digi-webapi-interfaces-isessionsvalidfromprovider-sessionsvalidfromasync(system-string-system-threading-cancellationtoken) 'DiGi\.WebAPI\.Interfaces\.ISessionsValidFromProvider\.SessionsValidFromAsync\(System\.String,System\.Threading\.CancellationToken\)')

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The moment a session of the account must not be older than, or null when no moment ends them\.

#### Exceptions

[System\.InvalidOperationException](https://learn.microsoft.com/en-us/dotnet/api/system.invalidoperationexception 'System\.InvalidOperationException')  
There is no connection data for the user database\.

[Npgsql\.NpgsqlException](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlexception 'Npgsql\.NpgsqlException')  
The value could not be read from the database\.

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