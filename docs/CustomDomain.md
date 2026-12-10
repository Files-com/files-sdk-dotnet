# FilesCom.Models.CustomDomain

## Example CustomDomain Object

```
{
  "id": 1,
  "workspace_id": 1,
  "available_to_all_workspaces": false,
  "outbound_ip_addresses": [
    "203.0.113.1",
    "203.0.113.2"
  ],
  "domain": "files.example.com",
  "destination": "site_alias",
  "s3_cors_allowed_origins": [
    "https://portal.example.com"
  ],
  "dns_status": "correct",
  "ssl_certificate_id": 1,
  "brick_managed": true,
  "folder_behavior_id": 1,
  "ip_addresses": [
    "203.0.113.1",
    "203.0.113.2"
  ],
  "created_at": "2000-01-01T01:00:00Z",
  "updated_at": "2000-01-01T01:00:00Z"
}
```

* `id` / `Id`  (Nullable<Int64>): Custom Domain ID.
* `workspace_id` / `WorkspaceId`  (Nullable<Int64>): Workspace ID (0 for the default workspace).
* `available_to_all_workspaces` / `AvailableToAllWorkspaces`  (bool): Allow all workspaces to use this default-workspace Custom Domain.
* `outbound_ip_addresses` / `OutboundIpAddresses`  (string[]): Eligible public IP addresses for Remote Server outbound connections. Empty when this Custom Domain is not eligible for outbound selection.
* `domain` / `Domain`  (string): Customer-owned domain name.
* `destination` / `Destination`  (string): Where this custom domain routes. Can be `site_alias`, `public_hosting`, `s3_endpoint`, `file_content`, or `unassigned` (not routing traffic). Each Site can have one File Content domain in its default workspace. It applies to the whole Site and uses the Site's existing dedicated HTTPS IPs. Set to `unassigned` automatically when a bound `public_hosting` folder behavior is deleted, and can be set manually via the API for any reason.
* `s3_cors_allowed_origins` / `S3CorsAllowedOrigins`  (string[]): Exact HTTP or HTTPS origins allowed to make cross-origin S3 requests on this custom domain. Requires destination s3_endpoint. Include nondefault ports when needed. Wildcards and null origins are not supported. An unset or empty list disables CORS.
* `dns_status` / `DnsStatus`  (string): Current DNS verification status.
* `ssl_certificate_id` / `SslCertificateId`  (Nullable<Int64>): Current SSL certificate ID.
* `brick_managed` / `BrickManaged`  (bool): Is this domain's SSL certificate automatically managed and renewed by Files.com?
* `folder_behavior_id` / `FolderBehaviorId`  (Nullable<Int64>): Public Hosting behavior ID when this domain routes to a specific Public Hosting behavior.  Preserved as historical context when `destination` becomes `unassigned`.
* `ip_addresses` / `IpAddresses`  (string[]): Dedicated public IP addresses allocated to this Custom Domain.
* `created_at` / `CreatedAt`  (Nullable<DateTime>): When this Custom Domain was created.
* `updated_at` / `UpdatedAt`  (Nullable<DateTime>): When this Custom Domain was last updated.


---

## List Custom Domains

```
FilesList<CustomDomain> CustomDomain.List(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials:

```
FilesList<CustomDomain> client.CustomDomains.List(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

### Parameters

* `cursor` (string): Used for pagination.  When a list request has more records available, cursors are provided in the response headers `X-Files-Cursor-Next` and `X-Files-Cursor-Prev`.  Send one of those cursor value here to resume an existing list from the next available record.  Note: many of our SDKs have iterator methods that will automatically handle cursor-based pagination.
* `per_page` (Nullable<Int64>): Number of records to show per page.  (Max: 10000, 1,000 or less is recommended).
* `sort_by` (object): If set, sort records by the specified field in either `asc` or `desc` direction. Valid fields are `workspace_id`, `id` or `available_to_all_workspaces`.
* `filter` (object): If set, return records where the specified field is equal to the supplied value. Valid fields are `workspace_id`.


---

## Show Custom Domain

```
Task<CustomDomain> CustomDomain.Find(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task<CustomDomain> client.CustomDomains.FindAsync(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `id` (Nullable<Int64>): Required - Custom Domain ID.


---

## Create Custom Domain

```
Task<CustomDomain> CustomDomain.Create(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task<CustomDomain> client.CustomDomains.CreateAsync(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `available_to_all_workspaces` (bool): Allow all workspaces to use this default-workspace Custom Domain.
* `workspace_id` (Nullable<Int64>): Workspace ID (0 for the default workspace).
* `destination` (string): Where this custom domain routes. Can be `site_alias`, `public_hosting`, `s3_endpoint`, `file_content`, or `unassigned` (not routing traffic). Each Site can have one File Content domain in its default workspace. It applies to the whole Site and uses the Site's existing dedicated HTTPS IPs. Set to `unassigned` automatically when a bound `public_hosting` folder behavior is deleted, and can be set manually via the API for any reason.
* `s3_cors_allowed_origins` (string[]): Exact HTTP or HTTPS origins allowed to make cross-origin S3 requests on this custom domain. Requires destination s3_endpoint. Include nondefault ports when needed. Wildcards and null origins are not supported. An unset or empty list disables CORS.
* `folder_behavior_id` (Nullable<Int64>): Public Hosting behavior ID when this domain routes to a specific Public Hosting behavior.  Preserved as historical context when `destination` becomes `unassigned`.
* `ssl_certificate_id` (Nullable<Int64>): Current SSL certificate ID.
* `domain` (string): Required - Customer-owned domain name.


---

## Allocate dedicated IP addresses to this Custom Domain

```
Task<CustomDomain> CustomDomain.CreateAllocateIp(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task<CustomDomain> client.CustomDomains.CreateAllocateIpAsync(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `id` (Nullable<Int64>): Required - Custom Domain ID.
* `count` (Nullable<Int64>): Required - Number of dedicated IP addresses to allocate.


---

## Update Custom Domain

```
Task<CustomDomain> CustomDomain.Update(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task<CustomDomain> client.CustomDomains.UpdateAsync(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `id` (Nullable<Int64>): Required - Custom Domain ID.
* `available_to_all_workspaces` (bool): Allow all workspaces to use this default-workspace Custom Domain.
* `workspace_id` (Nullable<Int64>): Workspace ID (0 for the default workspace).
* `destination` (string): Where this custom domain routes. Can be `site_alias`, `public_hosting`, `s3_endpoint`, `file_content`, or `unassigned` (not routing traffic). Each Site can have one File Content domain in its default workspace. It applies to the whole Site and uses the Site's existing dedicated HTTPS IPs. Set to `unassigned` automatically when a bound `public_hosting` folder behavior is deleted, and can be set manually via the API for any reason.
* `s3_cors_allowed_origins` (string[]): Exact HTTP or HTTPS origins allowed to make cross-origin S3 requests on this custom domain. Requires destination s3_endpoint. Include nondefault ports when needed. Wildcards and null origins are not supported. An unset or empty list disables CORS.
* `folder_behavior_id` (Nullable<Int64>): Public Hosting behavior ID when this domain routes to a specific Public Hosting behavior.  Preserved as historical context when `destination` becomes `unassigned`.
* `ssl_certificate_id` (Nullable<Int64>): Current SSL certificate ID.
* `domain` (string): Customer-owned domain name.


---

## Delete Custom Domain

```
Task CustomDomain.Delete(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task client.CustomDomains.DeleteAsync(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `id` (Nullable<Int64>): Required - Custom Domain ID.


---

## Update Custom Domain

```
var customDomain = await CustomDomain.Find(1L);

var parameters = new Dictionary<string, object>();

parameters.Add("available_to_all_workspaces", false);
parameters.Add("workspace_id", 0L);
parameters.Add("destination", "site_alias");
parameters.Add("s3_cors_allowed_origins", new string[] { "https://portal.example.com" });
parameters.Add("folder_behavior_id", 1L);
parameters.Add("ssl_certificate_id", 1L);
parameters.Add("domain", "files.example.com");

await customDomain.Update(parameters);
```

`UpdateAsync(parameters, cancellationToken)` does the same and can be cancelled. The object sends it with the client it came from.
When it succeeds, the object takes the attributes Files.com returns. The `CustomDomain` it returns is a separate object with those attributes.

### Parameters

* `id` (Nullable<Int64>): Required - Custom Domain ID.
* `available_to_all_workspaces` (bool): Allow all workspaces to use this default-workspace Custom Domain.
* `workspace_id` (Nullable<Int64>): Workspace ID (0 for the default workspace).
* `destination` (string): Where this custom domain routes. Can be `site_alias`, `public_hosting`, `s3_endpoint`, `file_content`, or `unassigned` (not routing traffic). Each Site can have one File Content domain in its default workspace. It applies to the whole Site and uses the Site's existing dedicated HTTPS IPs. Set to `unassigned` automatically when a bound `public_hosting` folder behavior is deleted, and can be set manually via the API for any reason.
* `s3_cors_allowed_origins` (string[]): Exact HTTP or HTTPS origins allowed to make cross-origin S3 requests on this custom domain. Requires destination s3_endpoint. Include nondefault ports when needed. Wildcards and null origins are not supported. An unset or empty list disables CORS.
* `folder_behavior_id` (Nullable<Int64>): Public Hosting behavior ID when this domain routes to a specific Public Hosting behavior.  Preserved as historical context when `destination` becomes `unassigned`.
* `ssl_certificate_id` (Nullable<Int64>): Current SSL certificate ID.
* `domain` (string): Customer-owned domain name.


---

## Delete Custom Domain

```
var customDomain = await CustomDomain.Find(1L);

var parameters = new Dictionary<string, object>();

await customDomain.Delete(parameters);
```

`DeleteAsync(parameters, cancellationToken)` does the same and can be cancelled. The object sends it with the client it came from.

### Parameters

* `id` (Nullable<Int64>): Required - Custom Domain ID.


---

## Save

```
await customDomain.SaveAsync(cancellationToken);
```

Creates the object on Files.com, or updates it if it has an ID. It sends the attributes set on the object, in its constructor or with its properties, or changed in place, such as an element of an array, since it was made or last came from Files.com, and only those the operation takes, each in the form its parameter takes. When it succeeds, the object takes the attributes Files.com returns. `Save()` does the same without a cancellation token.
