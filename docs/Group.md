# FilesCom.Models.Group

## Example Group Object

```
{
  "id": 1,
  "name": "owners",
  "allowed_ips": "10.0.0.0/8\n127.0.0.1",
  "admin_ids": "1",
  "notes": "example",
  "user_ids": "1",
  "usernames": "user",
  "ai_assistant_personality_id": 1,
  "ftp_permission": true,
  "sftp_permission": true,
  "dav_permission": true,
  "restapi_permission": true,
  "s3_compatible_endpoint_permission": true,
  "desktop_configuration_profile_id": 1,
  "integration_centric_profile_id": 1,
  "preferred_workspace_id": 1,
  "site_id": 1,
  "workspace_id": 1
}
```

* `id` / `Id`  (Nullable<Int64>): Group ID
* `name` / `Name`  (string): Group name
* `allowed_ips` / `AllowedIps`  (string): A list of allowed IPs if applicable.  Newline delimited
* `admin_ids` / `AdminIds`  (string): Comma-delimited list of Group Admin user IDs. These users are also group members and are included in `user_ids`.
* `notes` / `Notes`  (string): Notes about this group
* `user_ids` / `UserIds`  (string): Comma-delimited list of user IDs who belong to this group, including all Group Admins.
* `usernames` / `Usernames`  (string): Comma-delimited list of usernames who belong to this group (separated by commas)
* `ai_assistant_personality_id` / `AiAssistantPersonalityId`  (Nullable<Int64>): AI Assistant Personality ID assigned to this Group, if any. Users in the Group inherit it unless a direct per-user or Partner assignment overrides it.
* `ftp_permission` / `FtpPermission`  (bool): If true, users in this group can use FTP to login.  This will override a false value of `ftp_permission` on the user level.
* `sftp_permission` / `SftpPermission`  (bool): If true, users in this group can use SFTP to login.  This will override a false value of `sftp_permission` on the user level.
* `dav_permission` / `DavPermission`  (bool): If true, users in this group can use WebDAV to login.  This will override a false value of `dav_permission` on the user level.
* `restapi_permission` / `RestapiPermission`  (bool): If true, users in this group can use the REST API to login.  This will override a false value of `restapi_permission` on the user level.
* `s3_compatible_endpoint_permission` / `S3CompatibleEndpointPermission`  (bool): If true, users in this group can access the S3-compatible endpoint. This will override a false value of `s3_compatible_endpoint_permission` on the user level. Defaults to false.
* `desktop_configuration_profile_id` / `DesktopConfigurationProfileId`  (Nullable<Int64>): Desktop Configuration Profile ID assigned to this Group, if any. Users in the Group inherit it unless a direct per-user assignment overrides it.
* `integration_centric_profile_id` / `IntegrationCentricProfileId`  (Nullable<Int64>): Integration Centric Profile ID assigned to this Group, if any. Users in the Group inherit it unless a direct per-user assignment overrides it.
* `preferred_workspace_id` / `PreferredWorkspaceId`  (Nullable<Int64>): Custom Workspace a new Group member will use as their Preferred Workspace if they have no saved preference. The Group must have a Permission in that Workspace.
* `site_id` / `SiteId`  (Nullable<Int64>): Site ID
* `workspace_id` / `WorkspaceId`  (Nullable<Int64>): Workspace ID


---

## List Groups

```
FilesList<Group> Group.List(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials:

```
FilesList<Group> client.Groups.List(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

### Parameters

* `cursor` (string): Used for pagination.  When a list request has more records available, cursors are provided in the response headers `X-Files-Cursor-Next` and `X-Files-Cursor-Prev`.  Send one of those cursor value here to resume an existing list from the next available record.  Note: many of our SDKs have iterator methods that will automatically handle cursor-based pagination.
* `per_page` (Nullable<Int64>): Number of records to show per page.  (Max: 10000, 1,000 or less is recommended).
* `sort_by` (object): If set, sort records by the specified field in either `asc` or `desc` direction. Valid fields are `site_id`, `workspace_id` or `name`.
* `filter` (object): If set, return records where the specified field is equal to the supplied value. Valid fields are `name` and `workspace_id`. Valid field combinations are `[ workspace_id, name ]`.
* `filter_prefix` (object): If set, return records where the specified field is prefixed by the supplied value. Valid fields are `name`.
* `ids` (string): Comma-separated list of group ids to include in results.
* `include_parent_site_groups` (bool): Include groups from the parent site.
* `include_default_workspace_groups` (bool): When scoped to a Custom Workspace, include Default Workspace groups that have permissions in that Workspace. Available to Site Administrators, and to Workspace Administrators and Folder Admins in that Workspace when the site shares its Default Workspace directory with Workspaces.


---

## Show Group

```
Task<Group> Group.Find(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task<Group> client.Groups.FindAsync(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `id` (Nullable<Int64>): Required - Group ID.


---

## Create Group

```
Task<Group> Group.Create(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task<Group> client.Groups.CreateAsync(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `notes` (string): Group notes.
* `user_ids` (string): A list of group member user IDs. Users listed in `admin_ids` are also members, even if omitted from this list. If sent as a string, use a comma-delimited list.
* `admin_ids` (string): A list of Group Admin user IDs. Each listed user is also a group member and receives the group's access, even if omitted from `user_ids`. If sent as a string, use a comma-delimited list.
* `ai_assistant_personality_id` (Nullable<Int64>): AI Assistant Personality ID assigned to this Group, if any. Users in the Group inherit it unless a direct per-user or Partner assignment overrides it.
* `ftp_permission` (bool): If true, users in this group can use FTP to login.  This will override a false value of `ftp_permission` on the user level.
* `sftp_permission` (bool): If true, users in this group can use SFTP to login.  This will override a false value of `sftp_permission` on the user level.
* `dav_permission` (bool): If true, users in this group can use WebDAV to login.  This will override a false value of `dav_permission` on the user level.
* `restapi_permission` (bool): If true, users in this group can use the REST API to login.  This will override a false value of `restapi_permission` on the user level.
* `s3_compatible_endpoint_permission` (bool): If true, users in this group can access the S3-compatible endpoint. This will override a false value of `s3_compatible_endpoint_permission` on the user level. Defaults to false.
* `desktop_configuration_profile_id` (Nullable<Int64>): Desktop Configuration Profile ID assigned to this Group, if any. Users in the Group inherit it unless a direct per-user assignment overrides it.
* `integration_centric_profile_id` (Nullable<Int64>): Integration Centric Profile ID assigned to this Group, if any. Users in the Group inherit it unless a direct per-user assignment overrides it.
* `allowed_ips` (string): A list of allowed IPs if applicable.  Newline delimited
* `name` (string): Required - Group name.
* `workspace_id` (Nullable<Int64>): Workspace ID


---

## Update Group

```
Task<Group> Group.Update(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task<Group> client.Groups.UpdateAsync(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `id` (Nullable<Int64>): Required - Group ID.
* `notes` (string): Group notes.
* `user_ids` (string): A list of group member user IDs. Users listed in `admin_ids` are also members, even if omitted from this list. If sent as a string, use a comma-delimited list.
* `admin_ids` (string): A list of Group Admin user IDs. Each listed user is also a group member and receives the group's access, even if omitted from `user_ids`. If sent as a string, use a comma-delimited list.
* `ai_assistant_personality_id` (Nullable<Int64>): AI Assistant Personality ID assigned to this Group, if any. Users in the Group inherit it unless a direct per-user or Partner assignment overrides it.
* `ftp_permission` (bool): If true, users in this group can use FTP to login.  This will override a false value of `ftp_permission` on the user level.
* `sftp_permission` (bool): If true, users in this group can use SFTP to login.  This will override a false value of `sftp_permission` on the user level.
* `dav_permission` (bool): If true, users in this group can use WebDAV to login.  This will override a false value of `dav_permission` on the user level.
* `restapi_permission` (bool): If true, users in this group can use the REST API to login.  This will override a false value of `restapi_permission` on the user level.
* `s3_compatible_endpoint_permission` (bool): If true, users in this group can access the S3-compatible endpoint. This will override a false value of `s3_compatible_endpoint_permission` on the user level. Defaults to false.
* `desktop_configuration_profile_id` (Nullable<Int64>): Desktop Configuration Profile ID assigned to this Group, if any. Users in the Group inherit it unless a direct per-user assignment overrides it.
* `integration_centric_profile_id` (Nullable<Int64>): Integration Centric Profile ID assigned to this Group, if any. Users in the Group inherit it unless a direct per-user assignment overrides it.
* `allowed_ips` (string): A list of allowed IPs if applicable.  Newline delimited
* `name` (string): Group name.
* `preferred_workspace_id` (Nullable<Int64>): Custom Workspace a new Group member will use as their Preferred Workspace if they have no saved preference. The Group must have a Permission in that Workspace.


---

## Delete Group

```
Task Group.Delete(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task client.Groups.DeleteAsync(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `id` (Nullable<Int64>): Required - Group ID.


---

## Update Group

```
var group = await Group.Find(1L);

var parameters = new Dictionary<string, object>();

parameters.Add("notes", "example");
parameters.Add("user_ids", "1");
parameters.Add("admin_ids", "1");
parameters.Add("ai_assistant_personality_id", 1L);
parameters.Add("ftp_permission", true);
parameters.Add("sftp_permission", true);
parameters.Add("dav_permission", true);
parameters.Add("restapi_permission", true);
parameters.Add("s3_compatible_endpoint_permission", true);
parameters.Add("desktop_configuration_profile_id", 1L);
parameters.Add("integration_centric_profile_id", 1L);
parameters.Add("allowed_ips", "10.0.0.0/8\n127.0.0.1");
parameters.Add("name", "owners");
parameters.Add("preferred_workspace_id", 1L);

await group.Update(parameters);
```

`UpdateAsync(parameters, cancellationToken)` does the same and can be cancelled. The object sends it with the client it came from.
When it succeeds, the object takes the attributes Files.com returns. The `Group` it returns is a separate object with those attributes.

### Parameters

* `id` (Nullable<Int64>): Required - Group ID.
* `notes` (string): Group notes.
* `user_ids` (string): A list of group member user IDs. Users listed in `admin_ids` are also members, even if omitted from this list. If sent as a string, use a comma-delimited list.
* `admin_ids` (string): A list of Group Admin user IDs. Each listed user is also a group member and receives the group's access, even if omitted from `user_ids`. If sent as a string, use a comma-delimited list.
* `ai_assistant_personality_id` (Nullable<Int64>): AI Assistant Personality ID assigned to this Group, if any. Users in the Group inherit it unless a direct per-user or Partner assignment overrides it.
* `ftp_permission` (bool): If true, users in this group can use FTP to login.  This will override a false value of `ftp_permission` on the user level.
* `sftp_permission` (bool): If true, users in this group can use SFTP to login.  This will override a false value of `sftp_permission` on the user level.
* `dav_permission` (bool): If true, users in this group can use WebDAV to login.  This will override a false value of `dav_permission` on the user level.
* `restapi_permission` (bool): If true, users in this group can use the REST API to login.  This will override a false value of `restapi_permission` on the user level.
* `s3_compatible_endpoint_permission` (bool): If true, users in this group can access the S3-compatible endpoint. This will override a false value of `s3_compatible_endpoint_permission` on the user level. Defaults to false.
* `desktop_configuration_profile_id` (Nullable<Int64>): Desktop Configuration Profile ID assigned to this Group, if any. Users in the Group inherit it unless a direct per-user assignment overrides it.
* `integration_centric_profile_id` (Nullable<Int64>): Integration Centric Profile ID assigned to this Group, if any. Users in the Group inherit it unless a direct per-user assignment overrides it.
* `allowed_ips` (string): A list of allowed IPs if applicable.  Newline delimited
* `name` (string): Group name.
* `preferred_workspace_id` (Nullable<Int64>): Custom Workspace a new Group member will use as their Preferred Workspace if they have no saved preference. The Group must have a Permission in that Workspace.


---

## Delete Group

```
var group = await Group.Find(1L);

var parameters = new Dictionary<string, object>();

await group.Delete(parameters);
```

`DeleteAsync(parameters, cancellationToken)` does the same and can be cancelled. The object sends it with the client it came from.

### Parameters

* `id` (Nullable<Int64>): Required - Group ID.


---

## Save

```
await group.SaveAsync(cancellationToken);
```

Creates the object on Files.com, or updates it if it has an ID. It sends the attributes set on the object, in its constructor or with its properties, or changed in place, such as an element of an array, since it was made or last came from Files.com, and only those the operation takes, each in the form its parameter takes. When it succeeds, the object takes the attributes Files.com returns. `Save()` does the same without a cancellation token.
