#### [DiGi\.User\.WebAPI](DiGi.User.WebAPI.Overview.md 'DiGi\.User\.WebAPI\.Overview')

## DiGi\.User\.WebAPI Namespace
### Classes

<a name='DiGi.User.WebAPI.Create'></a>

## Create Class

```csharp
public static class Create
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Create
### Methods

<a name='DiGi.User.WebAPI.Create.TokenString(thisDiGi.WebAPI.Classes.SecurityKeyManager,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_)'></a>

## Create\.TokenString\(this SecurityKeyManager, string, Nullable\<DateTimeOffset\>, Nullable\<DateTimeOffset\>\) Method

Creates a signed JWT string identifying the given email, carrying a fresh JWT identifier \(jti claim\) and expiring after the session token lifetime\.

Each call starts an independent session: the fresh jti makes the issued token individually revocable.

The token's own age says nothing about when the user last entered their password, because a refresh issues a new one without it. That time travels in the `auth_time` claim: login sets it, a refresh copies it.

Every token carries its issue time in the `iat` claim.

```csharp
public static string? TokenString(this DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager, string? email, System.Nullable<System.DateTimeOffset> authenticatedAt=null, System.Nullable<System.DateTimeOffset> issuedAt=null);
```
#### Parameters

<a name='DiGi.User.WebAPI.Create.TokenString(thisDiGi.WebAPI.Classes.SecurityKeyManager,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_).securityKeyManager'></a>

`securityKeyManager` [DiGi\.WebAPI\.Classes\.SecurityKeyManager](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.securitykeymanager 'DiGi\.WebAPI\.Classes\.SecurityKeyManager')

The security key manager providing the active signing key\.

<a name='DiGi.User.WebAPI.Create.TokenString(thisDiGi.WebAPI.Classes.SecurityKeyManager,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the identity the token is issued for\.

<a name='DiGi.User.WebAPI.Create.TokenString(thisDiGi.WebAPI.Classes.SecurityKeyManager,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_).authenticatedAt'></a>

`authenticatedAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

When the user entered their password, written as the `auth_time` claim; null writes none, and the session never counts as fresh\.

<a name='DiGi.User.WebAPI.Create.TokenString(thisDiGi.WebAPI.Classes.SecurityKeyManager,string,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_).issuedAt'></a>

`issuedAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The issue time written as the `iat` claim; null writes the present time\. A password change passes its own moment, which the database clock may put a little ahead of this host's\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The signed token string, or null when the manager, its active key or the email is missing\.

<a name='DiGi.User.WebAPI.Create.UserAccessTokenString()'></a>

## Create\.UserAccessTokenString\(\) Method

Creates the secret of a new personal access token: [Prefix](DiGi.User.WebAPI.Constants.md#DiGi.User.WebAPI.Constants.AccessToken.Prefix 'DiGi\.User\.WebAPI\.Constants\.AccessToken\.Prefix') followed by [SecretByteCount](DiGi.User.WebAPI.Constants.md#DiGi.User.WebAPI.Constants.AccessToken.SecretByteCount 'DiGi\.User\.WebAPI\.Constants\.AccessToken\.SecretByteCount') cryptographically random bytes as unpadded Base64url\.

The secret is shown to its owner once and never stored; only [AccessTokenHash\(string\)](DiGi.User.WebAPI.md#DiGi.User.WebAPI.Query.AccessTokenHash(string) 'DiGi\.User\.WebAPI\.Query\.AccessTokenHash\(string\)') of it is.

```csharp
public static string UserAccessTokenString();
```

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The secret\.

<a name='DiGi.User.WebAPI.Create.UserModelKey(thisDiGi.User.WebAPI.Classes.UserModelKeyParameter)'></a>

## Create\.UserModelKey\(this UserModelKeyParameter\) Method

Creates the stored form of an encrypted key, when it has the shape the web server's encryption produces\.

Only the shape can be checked here: this service has no secret to open the key with.

```csharp
public static DiGi.User.Classes.UserModelKey? UserModelKey(this DiGi.User.WebAPI.Classes.UserModelKeyParameter? userModelKeyParameter);
```
#### Parameters

<a name='DiGi.User.WebAPI.Create.UserModelKey(thisDiGi.User.WebAPI.Classes.UserModelKeyParameter).userModelKeyParameter'></a>

`userModelKeyParameter` [UserModelKeyParameter](DiGi.User.WebAPI.Classes.md#DiGi.User.WebAPI.Classes.UserModelKeyParameter 'DiGi\.User\.WebAPI\.Classes\.UserModelKeyParameter')

The submitted key\.

#### Returns
[DiGi\.User\.Classes\.UserModelKey](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.usermodelkey 'DiGi\.User\.Classes\.UserModelKey')  
The key, or null when a part is missing, not Base64, or of the wrong size, or the hint shows more than the last characters\.

<a name='DiGi.User.WebAPI.Modify'></a>

## Modify Class

```csharp
public static class Modify
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Modify
### Methods

<a name='DiGi.User.WebAPI.Modify.InitializeAsync(thisMicrosoft.Extensions.DependencyInjection.IServiceCollection)'></a>

## Modify\.InitializeAsync\(this IServiceCollection\) Method

Initializes the authentication and authorization services for the Web API, including security key management,
token revocation, the check of ended sessions and the PostgreSQL converters the controllers read users from\.

A session token is accepted only when it has not been revoked and the account's sessions have not been
            ended since its user signed in (`users.sessions_valid_from`, read through
            [DiGi\.WebAPI\.Classes\.SessionValidityStore](https://learn.microsoft.com/en-us/dotnet/api/digi.webapi.classes.sessionvaliditystore 'DiGi\.WebAPI\.Classes\.SessionValidityStore')). When that moment cannot be read the request answers 503, not 401, which
            the web pages would take as a spent session.

```csharp
public static System.Threading.Tasks.Task InitializeAsync(this Microsoft.Extensions.DependencyInjection.IServiceCollection serviceCollection);
```
#### Parameters

<a name='DiGi.User.WebAPI.Modify.InitializeAsync(thisMicrosoft.Extensions.DependencyInjection.IServiceCollection).serviceCollection'></a>

`serviceCollection` [Microsoft\.Extensions\.DependencyInjection\.IServiceCollection](https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.dependencyinjection.iservicecollection 'Microsoft\.Extensions\.DependencyInjection\.IServiceCollection')

The [Microsoft\.Extensions\.DependencyInjection\.IServiceCollection](https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.dependencyinjection.iservicecollection 'Microsoft\.Extensions\.DependencyInjection\.IServiceCollection') to add services to\.

#### Returns
[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')  
A [System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task') representing the asynchronous operation\.

<a name='DiGi.User.WebAPI.Query'></a>

## Query Class

```csharp
public static class Query
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Query
### Methods

<a name='DiGi.User.WebAPI.Query.AccessTokenHash(string)'></a>

## Query\.AccessTokenHash\(string\) Method

Hashes a personal access token secret for storage and lookup: SHA\-256 of its UTF\-8 bytes, as lowercase hex\.

An unsalted hash is enough here, unlike for a password: the secret is 256 random bits, so it cannot be guessed from its hash, and an unsalted hash is what lets a presented token be found by one unique-index lookup.

```csharp
public static string? AccessTokenHash(string? accessToken);
```
#### Parameters

<a name='DiGi.User.WebAPI.Query.AccessTokenHash(string).accessToken'></a>

`accessToken` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The secret, prefix included\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The hash, or null when the secret is null or blank\.

<a name='DiGi.User.WebAPI.Query.AccessTokenString(string)'></a>

## Query\.AccessTokenString\(string\) Method

Reads the personal access token secret from an `Authorization` header value: `Bearer` followed by a value carrying [Prefix](DiGi.User.WebAPI.Constants.md#DiGi.User.WebAPI.Constants.AccessToken.Prefix 'DiGi\.User\.WebAPI\.Constants\.AccessToken\.Prefix')\.

A session JWT, a header in another scheme, and a value without the prefix all answer null, so a route never sends a session token to the access token lookup.

```csharp
public static string? AccessTokenString(string? authorizationHeader);
```
#### Parameters

<a name='DiGi.User.WebAPI.Query.AccessTokenString(string).authorizationHeader'></a>

`authorizationHeader` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The value of the request's `Authorization` header, or null\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The secret, or null\.

<a name='DiGi.User.WebAPI.Query.TryGetText(string,int,string)'></a>

## Query\.TryGetText\(string, int, string\) Method

Trims a required one\-line text and says whether it can be stored: it must not be blank, longer than the limit, or hold a control character\.

```csharp
public static bool TryGetText(string? value, int maxLength, out string? text);
```
#### Parameters

<a name='DiGi.User.WebAPI.Query.TryGetText(string,int,string).value'></a>

`value` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The submitted text\.

<a name='DiGi.User.WebAPI.Query.TryGetText(string,int,string).maxLength'></a>

`maxLength` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The most characters after trimming\.

<a name='DiGi.User.WebAPI.Query.TryGetText(string,int,string).text'></a>

`text` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The trimmed text, or null when it is refused\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the text can be stored; otherwise, false\.

<a name='DiGi.User.WebAPI.Query.TryGetUserName(string,string)'></a>

## Query\.TryGetUserName\(string, string\) Method

Normalizes a submitted first or last name and says whether it can be stored\.

The value is trimmed, and a blank one becomes null (the name is cleared). It is refused when it is longer than [UserNameMaxLength](DiGi.User.WebAPI.Constants.md#DiGi.User.WebAPI.Constants.Default.UserNameMaxLength 'DiGi\.User\.WebAPI\.Constants\.Default\.UserNameMaxLength') after trimming, or holds a control character - a line break or a tab in a name would break every page and file that shows it on one line.

```csharp
public static bool TryGetUserName(string? value, out string? userName);
```
#### Parameters

<a name='DiGi.User.WebAPI.Query.TryGetUserName(string,string).value'></a>

`value` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The submitted name\. This value can be null\.

<a name='DiGi.User.WebAPI.Query.TryGetUserName(string,string).userName'></a>

`userName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name to store: trimmed, or null to clear it\. Null when the value is refused\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the value can be stored; false when it is refused\.