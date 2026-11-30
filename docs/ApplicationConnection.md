# FilesCom.Models.ApplicationConnection

## Example ApplicationConnection Object

```
{
  "id": 1,
  "workspace_id": 1,
  "name": "example",
  "application_key": "example",
  "origin": "example",
  "secret_id": 1,
  "authentication": "example",
  "created_at": "2000-01-01T01:00:00Z",
  "updated_at": "2000-01-01T01:00:00Z"
}
```

* `id` / `Id`  (Nullable<Int64>): Connection ID.
* `workspace_id` / `WorkspaceId`  (Nullable<Int64>): Workspace that owns this connection.
* `name` / `Name`  (string): Connection display name.
* `application_key` / `ApplicationKey`  (string): Application key from the Automation applications list.
* `origin` / `Origin`  (string): HTTPS origin for this connection.
* `secret_id` / `SecretId`  (Nullable<Int64>): ID of the credential in the Secret Store, if the connection uses a credential.
* `authentication` / `Authentication`  (object): Current credential type and placement, without the secret value.
* `created_at` / `CreatedAt`  (Nullable<DateTime>): Time the connection was created.
* `updated_at` / `UpdatedAt`  (Nullable<DateTime>): Time the connection was updated.


---

## List Application Connections

```
FilesList<ApplicationConnection> ApplicationConnection.List(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials:

```
FilesList<ApplicationConnection> client.ApplicationConnections.List(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

### Parameters

* `cursor` (string): Used for pagination.  When a list request has more records available, cursors are provided in the response headers `X-Files-Cursor-Next` and `X-Files-Cursor-Prev`.  Send one of those cursor value here to resume an existing list from the next available record.  Note: many of our SDKs have iterator methods that will automatically handle cursor-based pagination.
* `per_page` (Nullable<Int64>): Number of records to show per page.  (Max: 10000, 1,000 or less is recommended).
* `sort_by` (object): If set, sort records by the specified field in either `asc` or `desc` direction. Valid fields are `workspace_id`, `name` or `application_key`.
* `filter` (object): If set, return records where the specified field is equal to the supplied value. Valid fields are `workspace_id` and `application_key`. Valid field combinations are `[ workspace_id, application_key ]`.
* `filter_prefix` (object): If set, return records where the specified field is prefixed by the supplied value. Valid fields are `application_key`.


---

## Show Application Connection

```
Task<ApplicationConnection> ApplicationConnection.Find(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task<ApplicationConnection> client.ApplicationConnections.FindAsync(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `id` (Nullable<Int64>): Required - Application Connection ID.


---

## Create Application Connection

```
Task<ApplicationConnection> ApplicationConnection.Create(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task<ApplicationConnection> client.ApplicationConnections.CreateAsync(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `name` (string): Required - Connection display name.
* `secret_id` (Nullable<Int64>): ID of the credential in the Secret Store, if the connection uses a credential.
* `application_key` (string): Required - Application key from the Automation applications list.
* `origin` (string): Required - HTTPS origin for this connection.
* `workspace_id` (Nullable<Int64>): Workspace that owns this connection.


---

## Update Application Connection

```
Task<ApplicationConnection> ApplicationConnection.Update(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task<ApplicationConnection> client.ApplicationConnections.UpdateAsync(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `id` (Nullable<Int64>): Required - Application Connection ID.
* `name` (string): Connection display name.
* `secret_id` (Nullable<Int64>): ID of the credential in the Secret Store, if the connection uses a credential.


---

## Delete Application Connection

```
Task ApplicationConnection.Delete(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task client.ApplicationConnections.DeleteAsync(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `id` (Nullable<Int64>): Required - Application Connection ID.


---

## Update Application Connection

```
var applicationConnection = await ApplicationConnection.Find(1L);

var parameters = new Dictionary<string, object>();

parameters.Add("name", "example");
parameters.Add("secret_id", 1L);

await applicationConnection.Update(parameters);
```

`UpdateAsync(parameters, cancellationToken)` does the same and can be cancelled. The object sends it with the client it came from.
When it succeeds, the object takes the attributes Files.com returns. The `ApplicationConnection` it returns is a separate object with those attributes.

### Parameters

* `id` (Nullable<Int64>): Required - Application Connection ID.
* `name` (string): Connection display name.
* `secret_id` (Nullable<Int64>): ID of the credential in the Secret Store, if the connection uses a credential.


---

## Delete Application Connection

```
var applicationConnection = await ApplicationConnection.Find(1L);

var parameters = new Dictionary<string, object>();

await applicationConnection.Delete(parameters);
```

`DeleteAsync(parameters, cancellationToken)` does the same and can be cancelled. The object sends it with the client it came from.

### Parameters

* `id` (Nullable<Int64>): Required - Application Connection ID.


---

## Save

```
await applicationConnection.SaveAsync(cancellationToken);
```

Creates the object on Files.com, or updates it if it has an ID. It sends the attributes set on the object, in its constructor or with its properties, or changed in place, such as an element of an array, since it was made or last came from Files.com, and only those the operation takes, each in the form its parameter takes. When it succeeds, the object takes the attributes Files.com returns. `Save()` does the same without a cancellation token.
