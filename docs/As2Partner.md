# FilesCom.Models.As2Partner

## Example As2Partner Object

```
{
  "id": 1,
  "workspace_id": 1,
  "as2_station_id": 1,
  "name": "AS2 Partner Name",
  "uri": "example",
  "server_certificate": "require_match",
  "http_auth_username": "username",
  "additional_http_headers": {
    "X-Partner": "acme"
  },
  "default_mime_type": "application/octet-stream",
  "mdn_validation_level": "none",
  "signature_validation_level": "normal",
  "enable_dedicated_ips": true,
  "hex_public_certificate_serial": "A5:EB:C1:95:DC:D8:2B:E7",
  "public_certificate": "example",
  "public_certificate_md5": "example",
  "public_certificate_subject": "example",
  "public_certificate_issuer": "example",
  "public_certificate_serial": "example",
  "public_certificate_not_before": "example",
  "public_certificate_not_after": "example"
}
```

* `id` / `Id`  (Nullable<Int64>): ID of the AS2 Partner.
* `workspace_id` / `WorkspaceId`  (Nullable<Int64>): ID of the Workspace associated with this AS2 Partner.
* `as2_station_id` / `As2StationId`  (Nullable<Int64>): ID of the AS2 Station associated with this partner.
* `name` / `Name`  (string): The partner's formal AS2 name.
* `uri` / `Uri`  (string): Public URI where we will send the AS2 messages (via HTTP/HTTPS). Changing this clears the saved HTTP Authentication password unless http_auth_password is provided with the change.
* `server_certificate` / `ServerCertificate`  (string): Should we require that the remote HTTP server have a valid SSL Certificate for HTTPS? (This only applies to Outgoing AS2 message from Files.com to a Partner.)
* `http_auth_username` / `HttpAuthUsername`  (string): Username to send to server for HTTP Authentication.
* `additional_http_headers` / `AdditionalHttpHeaders`  (object): Additional HTTP Headers for outgoing message sent to this partner.
* `default_mime_type` / `DefaultMimeType`  (string): Default mime type of the file attached to the encrypted message
* `mdn_validation_level` / `MdnValidationLevel`  (string): How should Files.com evaluate message transfer success based on a partner's MDN response?  This setting does not affect MDN storage; all MDNs received from a partner are always stored. `none`: MDN is stored for informational purposes only, a successful HTTPS transfer is a successful AS2 transfer. `weak`: Inspect the MDN for MIC and Disposition only. `normal`: `weak` plus validate MDN signature matches body, `strict`: `normal` but do not allow signatures from self-signed or incorrectly purposed certificates. `auto`: Automatically set the correct value for this setting based on next mdn received.
* `signature_validation_level` / `SignatureValidationLevel`  (string): Should Files.com require signatures on incoming AS2 messages?  `normal`: require that incoming messages are signed with a valid matching signature. `none`: Unsigned incoming messages are allowed. `auto`: A one-time starting state. The next message received is always accepted and switches this to `normal` if it carries a valid signature, or `none` if it does not.
* `enable_dedicated_ips` / `EnableDedicatedIps`  (bool): If `true`, we will use your site's dedicated IPs for all outbound connections to this AS2 Partner.
* `hex_public_certificate_serial` / `HexPublicCertificateSerial`  (string): Serial of public certificate used for message security in hex format.
* `public_certificate` / `PublicCertificate`  (string): Public certificate used for message security.
* `public_certificate_md5` / `PublicCertificateMd5`  (string): MD5 hash of public certificate used for message security.
* `public_certificate_subject` / `PublicCertificateSubject`  (string): Subject of public certificate used for message security.
* `public_certificate_issuer` / `PublicCertificateIssuer`  (string): Issuer of public certificate used for message security.
* `public_certificate_serial` / `PublicCertificateSerial`  (string): Serial of public certificate used for message security.
* `public_certificate_not_before` / `PublicCertificateNotBefore`  (string): Not before value of public certificate used for message security.
* `public_certificate_not_after` / `PublicCertificateNotAfter`  (string): Not after value of public certificate used for message security.
* `http_auth_password` / `HttpAuthPassword`  (string): Password to send to server for HTTP Authentication.
* `pkcs12` / `Pkcs12`  (string): Base64-encoded PKCS#12 (.pfx or .p12) file containing the partner's public certificate. Provide this instead of public_certificate. Any private key in the file is discarded. A public-only file must contain exactly one certificate.
* `pkcs12_password` / `Pkcs12Password`  (string): Password for pkcs12. The file and password are used only for import; the extracted public certificate is stored as PEM.


---

## List AS2 Partners

```
FilesList<As2Partner> As2Partner.List(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials:

```
FilesList<As2Partner> client.As2Partners.List(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

### Parameters

* `cursor` (string): Used for pagination.  When a list request has more records available, cursors are provided in the response headers `X-Files-Cursor-Next` and `X-Files-Cursor-Prev`.  Send one of those cursor value here to resume an existing list from the next available record.  Note: many of our SDKs have iterator methods that will automatically handle cursor-based pagination.
* `per_page` (Nullable<Int64>): Number of records to show per page.  (Max: 10000, 1,000 or less is recommended).
* `sort_by` (object): If set, sort records by the specified field in either `asc` or `desc` direction. Valid fields are `workspace_id`, `as2_station_id` or `name`.
* `filter` (object): If set, return records where the specified field is equal to the supplied value. Valid fields are `as2_station_id` and `workspace_id`. Valid field combinations are `[ workspace_id, as2_station_id ]`.


---

## Show AS2 Partner

```
Task<As2Partner> As2Partner.Find(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task<As2Partner> client.As2Partners.FindAsync(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `id` (Nullable<Int64>): Required - As2 Partner ID.


---

## Create AS2 Partner

```
Task<As2Partner> As2Partner.Create(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task<As2Partner> client.As2Partners.CreateAsync(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `enable_dedicated_ips` (bool): If `true`, we will use your site's dedicated IPs for all outbound connections to this AS2 Partner.
* `http_auth_username` (string): Username to send to server for HTTP Authentication.
* `http_auth_password` (string): Password to send to server for HTTP Authentication.
* `mdn_validation_level` (string): How should Files.com evaluate message transfer success based on a partner's MDN response?  This setting does not affect MDN storage; all MDNs received from a partner are always stored. `none`: MDN is stored for informational purposes only, a successful HTTPS transfer is a successful AS2 transfer. `weak`: Inspect the MDN for MIC and Disposition only. `normal`: `weak` plus validate MDN signature matches body, `strict`: `normal` but do not allow signatures from self-signed or incorrectly purposed certificates. `auto`: Automatically set the correct value for this setting based on next mdn received.
* `signature_validation_level` (string): Should Files.com require signatures on incoming AS2 messages?  `normal`: require that incoming messages are signed with a valid matching signature. `none`: Unsigned incoming messages are allowed. `auto`: A one-time starting state. The next message received is always accepted and switches this to `normal` if it carries a valid signature, or `none` if it does not.
* `server_certificate` (string): Should we require that the remote HTTP server have a valid SSL Certificate for HTTPS? (This only applies to Outgoing AS2 message from Files.com to a Partner.)
* `default_mime_type` (string): Default mime type of the file attached to the encrypted message
* `additional_http_headers` (object): Additional HTTP Headers for outgoing message sent to this partner.
* `as2_station_id` (Nullable<Int64>): Required - ID of the AS2 Station associated with this partner.
* `name` (string): Required - The partner's formal AS2 name.
* `uri` (string): Required - Public URI where we will send the AS2 messages (via HTTP/HTTPS). Changing this clears the saved HTTP Authentication password unless http_auth_password is provided with the change.
* `public_certificate` (string): Public certificate for AS2 Partner.  Note: This is the certificate for AS2 message security, not a certificate used for HTTPS authentication.
* `pkcs12` (string): Base64-encoded PKCS#12 (.pfx or .p12) file containing the partner's public certificate. Provide this instead of public_certificate. Any private key in the file is discarded. A public-only file must contain exactly one certificate.
* `pkcs12_password` (string): Password for pkcs12. The file and password are used only for import; the extracted public certificate is stored as PEM.


---

## Update AS2 Partner

```
Task<As2Partner> As2Partner.Update(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task<As2Partner> client.As2Partners.UpdateAsync(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `id` (Nullable<Int64>): Required - As2 Partner ID.
* `enable_dedicated_ips` (bool): If `true`, we will use your site's dedicated IPs for all outbound connections to this AS2 Partner.
* `http_auth_username` (string): Username to send to server for HTTP Authentication.
* `http_auth_password` (string): Password to send to server for HTTP Authentication.
* `mdn_validation_level` (string): How should Files.com evaluate message transfer success based on a partner's MDN response?  This setting does not affect MDN storage; all MDNs received from a partner are always stored. `none`: MDN is stored for informational purposes only, a successful HTTPS transfer is a successful AS2 transfer. `weak`: Inspect the MDN for MIC and Disposition only. `normal`: `weak` plus validate MDN signature matches body, `strict`: `normal` but do not allow signatures from self-signed or incorrectly purposed certificates. `auto`: Automatically set the correct value for this setting based on next mdn received.
* `signature_validation_level` (string): Should Files.com require signatures on incoming AS2 messages?  `normal`: require that incoming messages are signed with a valid matching signature. `none`: Unsigned incoming messages are allowed. `auto`: A one-time starting state. The next message received is always accepted and switches this to `normal` if it carries a valid signature, or `none` if it does not.
* `server_certificate` (string): Should we require that the remote HTTP server have a valid SSL Certificate for HTTPS? (This only applies to Outgoing AS2 message from Files.com to a Partner.)
* `default_mime_type` (string): Default mime type of the file attached to the encrypted message
* `additional_http_headers` (object): Additional HTTP Headers for outgoing message sent to this partner.
* `name` (string): The partner's formal AS2 name.
* `uri` (string): Public URI where we will send the AS2 messages (via HTTP/HTTPS). Changing this clears the saved HTTP Authentication password unless http_auth_password is provided with the change.
* `public_certificate` (string): Public certificate for AS2 Partner.  Note: This is the certificate for AS2 message security, not a certificate used for HTTPS authentication.
* `pkcs12` (string): Base64-encoded PKCS#12 (.pfx or .p12) file containing the partner's public certificate. Provide this instead of public_certificate. Any private key in the file is discarded. A public-only file must contain exactly one certificate.
* `pkcs12_password` (string): Password for pkcs12. The file and password are used only for import; the extracted public certificate is stored as PEM.


---

## Delete AS2 Partner

```
Task As2Partner.Delete(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task client.As2Partners.DeleteAsync(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `id` (Nullable<Int64>): Required - As2 Partner ID.


---

## Update AS2 Partner

```
var as2Partner = await As2Partner.Find(1L);

var parameters = new Dictionary<string, object>();

parameters.Add("enable_dedicated_ips", true);
parameters.Add("http_auth_username", "username");
parameters.Add("mdn_validation_level", "none");
parameters.Add("signature_validation_level", "normal");
parameters.Add("server_certificate", "require_match");
parameters.Add("default_mime_type", "application/octet-stream");
parameters.Add("additional_http_headers", new Dictionary<string, object> { { "X-Partner", "acme" } });
parameters.Add("name", "AS2 Partner Name");
parameters.Add("uri", "example");
parameters.Add("public_certificate", "example");

await as2Partner.Update(parameters);
```

`UpdateAsync(parameters, cancellationToken)` does the same and can be cancelled. The object sends it with the client it came from.
When it succeeds, the object takes the attributes Files.com returns. The `As2Partner` it returns is a separate object with those attributes.

### Parameters

* `id` (Nullable<Int64>): Required - As2 Partner ID.
* `enable_dedicated_ips` (bool): If `true`, we will use your site's dedicated IPs for all outbound connections to this AS2 Partner.
* `http_auth_username` (string): Username to send to server for HTTP Authentication.
* `http_auth_password` (string): Password to send to server for HTTP Authentication.
* `mdn_validation_level` (string): How should Files.com evaluate message transfer success based on a partner's MDN response?  This setting does not affect MDN storage; all MDNs received from a partner are always stored. `none`: MDN is stored for informational purposes only, a successful HTTPS transfer is a successful AS2 transfer. `weak`: Inspect the MDN for MIC and Disposition only. `normal`: `weak` plus validate MDN signature matches body, `strict`: `normal` but do not allow signatures from self-signed or incorrectly purposed certificates. `auto`: Automatically set the correct value for this setting based on next mdn received.
* `signature_validation_level` (string): Should Files.com require signatures on incoming AS2 messages?  `normal`: require that incoming messages are signed with a valid matching signature. `none`: Unsigned incoming messages are allowed. `auto`: A one-time starting state. The next message received is always accepted and switches this to `normal` if it carries a valid signature, or `none` if it does not.
* `server_certificate` (string): Should we require that the remote HTTP server have a valid SSL Certificate for HTTPS? (This only applies to Outgoing AS2 message from Files.com to a Partner.)
* `default_mime_type` (string): Default mime type of the file attached to the encrypted message
* `additional_http_headers` (object): Additional HTTP Headers for outgoing message sent to this partner.
* `name` (string): The partner's formal AS2 name.
* `uri` (string): Public URI where we will send the AS2 messages (via HTTP/HTTPS). Changing this clears the saved HTTP Authentication password unless http_auth_password is provided with the change.
* `public_certificate` (string): Public certificate for AS2 Partner.  Note: This is the certificate for AS2 message security, not a certificate used for HTTPS authentication.
* `pkcs12` (string): Base64-encoded PKCS#12 (.pfx or .p12) file containing the partner's public certificate. Provide this instead of public_certificate. Any private key in the file is discarded. A public-only file must contain exactly one certificate.
* `pkcs12_password` (string): Password for pkcs12. The file and password are used only for import; the extracted public certificate is stored as PEM.


---

## Delete AS2 Partner

```
var as2Partner = await As2Partner.Find(1L);

var parameters = new Dictionary<string, object>();

await as2Partner.Delete(parameters);
```

`DeleteAsync(parameters, cancellationToken)` does the same and can be cancelled. The object sends it with the client it came from.

### Parameters

* `id` (Nullable<Int64>): Required - As2 Partner ID.


---

## Save

```
await as2Partner.SaveAsync(cancellationToken);
```

Creates the object on Files.com, or updates it if it has an ID. It sends the attributes set on the object, in its constructor or with its properties, or changed in place, such as an element of an array, since it was made or last came from Files.com, and only those the operation takes, each in the form its parameter takes. When it succeeds, the object takes the attributes Files.com returns. `Save()` does the same without a cancellation token.
