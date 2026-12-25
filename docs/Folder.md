# FilesCom.Models.Folder

## Example Folder Object

```
{
  "path": "path/file.txt",
  "created_by_id": 1,
  "created_by_api_key_id": 1,
  "created_by_as2_incoming_message_id": 1,
  "created_by_automation_id": 1,
  "created_by_bundle_registration_id": 1,
  "created_by_inbox_id": 1,
  "created_by_remote_server_id": 1,
  "created_by_sync_id": 1,
  "custom_metadata": {
    "department": "finance"
  },
  "display_name": "file.txt",
  "type": "file",
  "size": 1024,
  "created_at": "2000-01-01T01:00:00Z",
  "last_modified_by_id": 1,
  "last_modified_by_api_key_id": 1,
  "last_modified_by_automation_id": 1,
  "last_modified_by_bundle_registration_id": 1,
  "last_modified_by_remote_server_id": 1,
  "last_modified_by_sync_id": 1,
  "mtime": "2000-01-01T01:00:00Z",
  "provided_mtime": "2000-01-01T01:00:00Z",
  "crc32": "70976923",
  "md5": "17c54824e9931a4688ca032d03f6663c",
  "sha1": "a94a8fe5ccb19ba61c4c0873d391e987982fbbd3",
  "sha256": "9f86d081884c7d659a2feaa0c55ad015a3bf4f1b2b0b822cd15d6c15b0f00a08",
  "mime_type": "application/octet-stream",
  "region": "us-east-1",
  "permissions": "rwd",
  "subfolders_locked?": true,
  "is_locked": true,
  "download_uri": "https://mysite.files.com/...",
  "direct_connection_info": {
    "version": 1,
    "server_name": "example",
    "addresses": [
      "example"
    ],
    "direct_uri": "example",
    "ca_pem": "example"
  },
  "priority_color": "red",
  "preview_id": 1,
  "preview": {
    "id": 1,
    "status": "complete",
    "download_uri": "https://mysite.files.com/...",
    "type": "image",
    "size": "large"
  }
}
```

* `path` / `Path`  (string): File/Folder path. This must be slash-delimited, but it must neither start nor end with a slash. Maximum of 5000 characters.
* `created_by_id` / `CreatedById`  (Nullable<Int64>): User ID of the User who created the file/folder. Returned only to site-wide API keys, Site Admins, Read-Only Site Admins, Workspace Admins, Partner Admins, Group Admins, and Folder Admins outside Custom Workspaces. Not returned for files on another Site opened through Connected Sites or a Files.com Remote Server.
* `created_by_api_key_id` / `CreatedByApiKeyId`  (Nullable<Int64>): ID of the API key that created the file/folder. Returned only to site-wide API keys, Site Admins, Read-Only Site Admins, Workspace Admins, Partner Admins, Group Admins, and Folder Admins outside Custom Workspaces. Not returned for files on another Site opened through Connected Sites or a Files.com Remote Server.
* `created_by_as2_incoming_message_id` / `CreatedByAs2IncomingMessageId`  (Nullable<Int64>): ID of the AS2 Incoming Message that created the file/folder. Returned only to site-wide API keys, Site Admins, Read-Only Site Admins, Workspace Admins, Partner Admins, Group Admins, and Folder Admins outside Custom Workspaces. Not returned for files on another Site opened through Connected Sites or a Files.com Remote Server.
* `created_by_automation_id` / `CreatedByAutomationId`  (Nullable<Int64>): ID of the Automation that created the file/folder. Returned only to site-wide API keys, Site Admins, Read-Only Site Admins, Workspace Admins, Partner Admins, Group Admins, and Folder Admins outside Custom Workspaces. Not returned for files on another Site opened through Connected Sites or a Files.com Remote Server.
* `created_by_bundle_registration_id` / `CreatedByBundleRegistrationId`  (Nullable<Int64>): ID of the Bundle Registration that created the file/folder. Returned only to site-wide API keys, Site Admins, Read-Only Site Admins, Workspace Admins, Partner Admins, Group Admins, and Folder Admins outside Custom Workspaces. Not returned for files on another Site opened through Connected Sites or a Files.com Remote Server.
* `created_by_inbox_id` / `CreatedByInboxId`  (Nullable<Int64>): ID of the Inbox that created the file/folder. Returned only to site-wide API keys, Site Admins, Read-Only Site Admins, Workspace Admins, Partner Admins, Group Admins, and Folder Admins outside Custom Workspaces. Not returned for files on another Site opened through Connected Sites or a Files.com Remote Server.
* `created_by_remote_server_id` / `CreatedByRemoteServerId`  (Nullable<Int64>): ID of the Remote Server that created the file/folder. Returned only to site-wide API keys, Site Admins, Read-Only Site Admins, Workspace Admins, Partner Admins, Group Admins, and Folder Admins outside Custom Workspaces. Not returned for files on another Site opened through Connected Sites or a Files.com Remote Server.
* `created_by_sync_id` / `CreatedBySyncId`  (Nullable<Int64>): ID of the Sync that created the file/folder. Returned only to site-wide API keys, Site Admins, Read-Only Site Admins, Workspace Admins, Partner Admins, Group Admins, and Folder Admins outside Custom Workspaces. Not returned for files on another Site opened through Connected Sites or a Files.com Remote Server.
* `custom_metadata` / `CustomMetadata`  (object): Custom metadata map of keys and values. Limited to 32 keys, 256 characters per key and 1024 characters per value.
* `display_name` / `DisplayName`  (string): File/Folder display name
* `type` / `Type`  (string): Type: `directory` or `file`.
* `size` / `Size`  (Nullable<Int64>): File/Folder size
* `created_at` / `CreatedAt`  (Nullable<DateTime>): File created date/time
* `last_modified_by_id` / `LastModifiedById`  (Nullable<Int64>): User ID of the User who last modified the file/folder. Returned only to site-wide API keys, Site Admins, Read-Only Site Admins, Workspace Admins, Partner Admins, Group Admins, and Folder Admins outside Custom Workspaces. Not returned for files on another Site opened through Connected Sites or a Files.com Remote Server.
* `last_modified_by_api_key_id` / `LastModifiedByApiKeyId`  (Nullable<Int64>): ID of the API key that last modified the file/folder. Returned only to site-wide API keys, Site Admins, Read-Only Site Admins, Workspace Admins, Partner Admins, Group Admins, and Folder Admins outside Custom Workspaces. Not returned for files on another Site opened through Connected Sites or a Files.com Remote Server.
* `last_modified_by_automation_id` / `LastModifiedByAutomationId`  (Nullable<Int64>): ID of the Automation that last modified the file/folder. Returned only to site-wide API keys, Site Admins, Read-Only Site Admins, Workspace Admins, Partner Admins, Group Admins, and Folder Admins outside Custom Workspaces. Not returned for files on another Site opened through Connected Sites or a Files.com Remote Server.
* `last_modified_by_bundle_registration_id` / `LastModifiedByBundleRegistrationId`  (Nullable<Int64>): ID of the Bundle Registration that last modified the file/folder. Returned only to site-wide API keys, Site Admins, Read-Only Site Admins, Workspace Admins, Partner Admins, Group Admins, and Folder Admins outside Custom Workspaces. Not returned for files on another Site opened through Connected Sites or a Files.com Remote Server.
* `last_modified_by_remote_server_id` / `LastModifiedByRemoteServerId`  (Nullable<Int64>): ID of the Remote Server that last modified the file/folder. Returned only to site-wide API keys, Site Admins, Read-Only Site Admins, Workspace Admins, Partner Admins, Group Admins, and Folder Admins outside Custom Workspaces. Not returned for files on another Site opened through Connected Sites or a Files.com Remote Server.
* `last_modified_by_sync_id` / `LastModifiedBySyncId`  (Nullable<Int64>): ID of the Sync that last modified the file/folder. Returned only to site-wide API keys, Site Admins, Read-Only Site Admins, Workspace Admins, Partner Admins, Group Admins, and Folder Admins outside Custom Workspaces. Not returned for files on another Site opened through Connected Sites or a Files.com Remote Server.
* `mtime` / `Mtime`  (Nullable<DateTime>): File last modified date/time, according to the server.  This is the timestamp of the last Files.com operation of the file, regardless of what modified timestamp was sent.
* `provided_mtime` / `ProvidedMtime`  (Nullable<DateTime>): File last modified date/time, according to the client who set it.  Files.com allows desktop, FTP, SFTP, and WebDAV clients to set modified at times.  This allows Desktop<->Cloud syncing to preserve modified at times.
* `crc32` / `Crc32`  (string): File CRC32 checksum. This is sometimes delayed, so if you get a blank response, wait and try again.
* `md5` / `Md5`  (string): File MD5 checksum. This is sometimes delayed, so if you get a blank response, wait and try again.
* `sha1` / `Sha1`  (string): File SHA1 checksum. This is sometimes delayed, so if you get a blank response, wait and try again.
* `sha256` / `Sha256`  (string): File SHA256 checksum. This is sometimes delayed, so if you get a blank response, wait and try again.
* `mime_type` / `MimeType`  (string): MIME Type.  This is determined by the filename extension and is not stored separately internally.
* `region` / `Region`  (string): Region location
* `permissions` / `Permissions`  (string): A short string representing the current user's permissions.  Can be `r` (Read),`w` (Write),`d` (Delete), `l` (List) or any combination
* `subfolders_locked?` / `SubfoldersLocked`  (bool): Are subfolders locked and unable to be modified?
* `is_locked` / `IsLocked`  (bool): Is this folder locked and unable to be modified?
* `download_uri` / `DownloadUri`  (string): Link to download file. Provided only in response to a download request.
* `direct_connection_info` / `DirectConnectionInfo`  (DirectConnectionInfo): Optional direct connection information for direct Agent transfer attempts
* `priority_color` / `PriorityColor`  (string): Bookmark/priority color of file/folder
* `preview_id` / `PreviewId`  (Nullable<Int64>): File preview ID
* `preview` / `Preview`  (Preview): File preview
* `mkdir_parents` / `MkdirParents`  (bool): Create parent directories if they do not exist?


---

## List Folders by Path

```
FilesList<RemoteFile> Folder.ListFor(
    string path, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials:

```
FilesList<RemoteFile> client.Folders.ListFor(
    string path, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

### Parameters

* `path` (string): Required - Path to operate on.
* `cursor` (string): Send cursor to resume an existing list from the point at which you left off.  Get a cursor from an existing list via the X-Files-Cursor-Next header or the X-Files-Cursor-Prev header.
* `per_page` (Nullable<Int64>): Number of records to show per page.  (Max: 10000, 1,000 or less is recommended).
* `preview_size` (string): Request a preview size.  Can be `small` (default), `large`, `xlarge`, or `pdf`.
* `sort_by` (object): Search by field and direction. Valid fields are `path`, `size`, `modified_at_datetime`, `provided_modified_at`.  Valid directions are `asc` and `desc`.  Defaults to `{"path":"asc"}`.
* `search` (string): If specified, will search the folders/files list by name. Ignores text before last `/`. This is the same API used by the search bar in the web UI when running 'Search This Folder'.  Search results are a best effort, not real time, and not guaranteed to perfectly match the latest folder listing.  Results may be truncated if 10,000 or more possible matches exist, in which case the response includes the header `X-Files-Search-Truncated: true`.  This field should only be used for ad-hoc (human) searching, and not as part of an automated process.
* `search_custom_metadata_key` (string): If provided, the search string in `search` will search for files where this custom metadata key matches the value sent in `search`.  Set this to `*` to allow any metadata key to match the value sent in `search`.
* `search_all` (bool): Search entire site?  If true, we will search the entire site.  Do not provide a path when using this parameter.  The search term must contain at least 3 characters after replacing `*` with spaces and trimming leading and trailing whitespace.  This is the same API used by the search bar in the web UI when running 'Search All Files'.  Search results are a best effort, not real time, and not guaranteed to match every file.  Results may be truncated if 10,000 or more possible matches exist, in which case the response includes the header `X-Files-Search-Truncated: true`.  This field should only be used for ad-hoc (human) searching, and not as part of an automated process.
* `with_previews` (bool): Include file previews?
* `with_priority_color` (bool): Include file priority color information?
* `type` (string): Type of objects to return.  Can be `folder` or `file`.
* `modified_at_datetime` (string): If provided, will only return files/folders modified after this time. Can be used only in combination with `type` filter.


---

## Create Folder

```
Task<RemoteFile> Folder.Create(
    string path, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task<RemoteFile> client.Folders.CreateAsync(
    string path, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `path` (string): Required - Path to operate on.
* `mkdir_parents` (bool): Create parent directories if they do not exist?
* `provided_mtime` (string): User provided modification time.


---

## Save

```
await folder.SaveAsync(cancellationToken);
```

Creates the object on Files.com. It sends the attributes set on the object, in its constructor or with its properties, or changed in place, such as an element of an array, since it was made or last came from Files.com, and only those the operation takes, each in the form its parameter takes. When it succeeds, the object takes the attributes Files.com returns. `Save()` does the same without a cancellation token.
