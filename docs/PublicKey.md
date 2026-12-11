# FilesCom.Models.PublicKey

## Example PublicKey Object

```
{
  "id": 1,
  "workspace_id": 1,
  "title": "My public key",
  "created_at": "2000-01-01T01:00:00Z",
  "expires_at": "2000-01-01T01:00:00Z",
  "expired": true,
  "fingerprint": "43:51:43:a1:b5:fc:8b:b7:0a:3a:a9:b1:0f:66:73:a8",
  "fingerprint_sha256": "V5Q5t/ghT3R8Tol5GX9385bzmpygWVRnLuI9EXNrjCX",
  "key_type": "ssh-rsa",
  "key_size": 4096,
  "status": "complete",
  "last_login_at": "2000-01-01T01:00:00Z",
  "generated_private_key": "example",
  "generated_public_key": "example",
  "username": "User",
  "user_id": 1
}
```

* `id` / `Id`  (Nullable<Int64>): Public key ID
* `workspace_id` / `WorkspaceId`  (Nullable<Int64>): Workspace ID (0 for default workspace).
* `title` / `Title`  (string): Public key title
* `created_at` / `CreatedAt`  (Nullable<DateTime>): Public key created at date/time
* `expires_at` / `ExpiresAt`  (Nullable<DateTime>): Public key expiration date/time
* `expired` / `Expired`  (bool): Is this public key expired?
* `fingerprint` / `Fingerprint`  (string): Public key fingerprint (MD5)
* `fingerprint_sha256` / `FingerprintSha256`  (string): Public key fingerprint (SHA256)
* `key_type` / `KeyType`  (string): SSH public key type. Not available while a key is being generated or if the key cannot be parsed.
* `key_size` / `KeySize`  (Nullable<Int64>): SSH public key size in bits. Not available while a key is being generated or if the key cannot be parsed.
* `status` / `Status`  (string): Only returned when generating keys. Can be invalid, not_generated, generating, complete
* `last_login_at` / `LastLoginAt`  (Nullable<DateTime>): Key's most recent login time via SFTP
* `generated_private_key` / `GeneratedPrivateKey`  (string): Available for 60 minutes after key creation, only to the API key or login session that requested generation.
* `generated_public_key` / `GeneratedPublicKey`  (string): Only returned when generating keys. Public key generated for the user.
* `username` / `Username`  (string): Username of the user this public key is associated with
* `user_id` / `UserId`  (Nullable<Int64>): User ID this public key is associated with
* `public_key` / `PublicKeyType`  (string): Actual contents of SSH key.
* `generate_keypair` / `GenerateKeypair`  (bool): If true, generate a new SSH key pair. Can not be used with `public_key`
* `generate_private_key_password` / `GeneratePrivateKeyPassword`  (string): Password for the private key. Used for the generation of the key. Will be ignored if `generate_keypair` is false.
* `generate_algorithm` / `GenerateAlgorithm`  (string): Type of key to generate.  One of rsa, dsa, ecdsa, ed25519. Used for the generation of the key. Will be ignored if `generate_keypair` is false.
* `generate_length` / `GenerateLength`  (Nullable<Int64>): Length of key to generate. If algorithm is ecdsa, this is the signature size. Used for the generation of the key. Will be ignored if `generate_keypair` is false.


---

## List Public Keys

```
FilesList<PublicKey> PublicKey.List(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials:

```
FilesList<PublicKey> client.PublicKeys.List(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

### Parameters

* `user_id` (Nullable<Int64>): User ID.  Provide a value of `0` to operate the current session's user.
* `cursor` (string): Used for pagination.  When a list request has more records available, cursors are provided in the response headers `X-Files-Cursor-Next` and `X-Files-Cursor-Prev`.  Send one of those cursor value here to resume an existing list from the next available record.  Note: many of our SDKs have iterator methods that will automatically handle cursor-based pagination.
* `per_page` (Nullable<Int64>): Number of records to show per page.  (Max: 10000, 1,000 or less is recommended).
* `sort_by` (object): If set, sort records by the specified field in either `asc` or `desc` direction. Valid fields are `workspace_id`, `user_id`, `title` or `created_at`.
* `filter` (object): If set, return records where the specified field is equal to the supplied value. Valid fields are `created_at` and `workspace_id`. Valid field combinations are `[ workspace_id, created_at ]`.
* `filter_gt` (object): If set, return records where the specified field is greater than the supplied value. Valid fields are `created_at`.
* `filter_gteq` (object): If set, return records where the specified field is greater than or equal the supplied value. Valid fields are `created_at`.
* `filter_lt` (object): If set, return records where the specified field is less than the supplied value. Valid fields are `created_at`.
* `filter_lteq` (object): If set, return records where the specified field is less than or equal the supplied value. Valid fields are `created_at`.


---

## Show Public Key

```
Task<PublicKey> PublicKey.Find(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task<PublicKey> client.PublicKeys.FindAsync(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `id` (Nullable<Int64>): Required - Public Key ID.


---

## Create Public Key

```
Task<PublicKey> PublicKey.Create(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task<PublicKey> client.PublicKeys.CreateAsync(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `user_id` (Nullable<Int64>): User ID.  Provide a value of `0` to operate the current session's user.
* `title` (string): Required - Internal reference for key.
* `public_key` (string): Actual contents of SSH key.
* `generate_keypair` (bool): If true, generate a new SSH key pair. Can not be used with `public_key`
* `generate_private_key_password` (string): Password for the private key. Used for the generation of the key. Will be ignored if `generate_keypair` is false.
* `generate_algorithm` (string): Type of key to generate.  One of rsa, dsa, ecdsa, ed25519. Used for the generation of the key. Will be ignored if `generate_keypair` is false.
* `generate_length` (Nullable<Int64>): Length of key to generate. If algorithm is ecdsa, this is the signature size. Used for the generation of the key. Will be ignored if `generate_keypair` is false.


---

## Update Public Key

```
Task<PublicKey> PublicKey.Update(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task<PublicKey> client.PublicKeys.UpdateAsync(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `id` (Nullable<Int64>): Required - Public Key ID.
* `title` (string): Required - Internal reference for key.


---

## Delete Public Key

```
Task PublicKey.Delete(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task client.PublicKeys.DeleteAsync(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `id` (Nullable<Int64>): Required - Public Key ID.


---

## Update Public Key

```
var publicKey = await PublicKey.Find(1L);

var parameters = new Dictionary<string, object>();

parameters.Add("title", "My Main Key");

await publicKey.Update(parameters);
```

`UpdateAsync(parameters, cancellationToken)` does the same and can be cancelled. The object sends it with the client it came from.
When it succeeds, the object takes the attributes Files.com returns. The `PublicKey` it returns is a separate object with those attributes.

### Parameters

* `id` (Nullable<Int64>): Required - Public Key ID.
* `title` (string): Required - Internal reference for key.


---

## Delete Public Key

```
var publicKey = await PublicKey.Find(1L);

var parameters = new Dictionary<string, object>();

await publicKey.Delete(parameters);
```

`DeleteAsync(parameters, cancellationToken)` does the same and can be cancelled. The object sends it with the client it came from.

### Parameters

* `id` (Nullable<Int64>): Required - Public Key ID.


---

## Save

```
await publicKey.SaveAsync(cancellationToken);
```

Creates the object on Files.com, or updates it if it has an ID. It sends the attributes set on the object, in its constructor or with its properties, or changed in place, such as an element of an array, since it was made or last came from Files.com, and only those the operation takes, each in the form its parameter takes. When it succeeds, the object takes the attributes Files.com returns. `Save()` does the same without a cancellation token.
