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

<a name='DiGi.User.WebAPI.Constants.Session.TokenLifetime'></a>

## Session\.TokenLifetime Field

The lifetime of a token issued by login or refresh; a session token expires naturally after this duration\.

```csharp
public static readonly TimeSpan TokenLifetime;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')