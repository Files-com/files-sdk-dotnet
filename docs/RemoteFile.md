# FilesCom.Models.RemoteFile

## Example RemoteFile Object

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
* `action` / `Action`  (string): The action to perform.  Can be `append`, `attachment`, `end`, `upload`, `put`, or may not exist
* `length` / `Length`  (Nullable<Int64>): Length of file.
* `mkdir_parents` / `MkdirParents`  (bool): Create parent directories if they do not exist?
* `part` / `Part`  (Nullable<Int64>): Part if uploading a part.
* `parts` / `Parts`  (Nullable<Int64>): How many parts to fetch?
* `ref` / `Ref`  (string): 
* `restart` / `Restart`  (Nullable<Int64>): File byte offset to restart from.
* `copy_behaviors` / `CopyBehaviors`  (bool): If copying a folder, also copy supported behaviors, email notification subscriptions, and per-folder branding to the destination folder tree?
* `structure` / `Structure`  (string): If copying folder, copy just the structure?
* `with_rename` / `WithRename`  (bool): Allow file rename instead of overwrite?
* `buffered_upload` / `BufferedUpload`  (bool): If true, and the path refers to a destination not stored on Files.com (such as a remote server mount), the upload will be uploaded first to Files.com before being sent to the remote server mount. This can allow clients to upload using parallel parts to a remote server destination that does not offer parallel parts support natively.
* `with_direct_connection_info` / `WithDirectConnectionInfo`  (bool): Include optional direct connection information for a direct Agent transfer attempt?


---

## Download File

```
Task<RemoteFile> RemoteFile.Download(
    string path, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task<RemoteFile> client.RemoteFiles.DownloadAsync(
    string path, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `path` (string): Required - Path to operate on.
* `action` (string): Can be blank, `redirect` or `stat`.  If set to `stat`, we will return file information but without a download URL, and without logging a download.  If set to `redirect` we will serve a 302 redirect directly to the file.  This is used for integrations with Zapier, and is not recommended for most integrations.
* `preview_size` (string): Request a preview size.  Can be `small` (default), `large`, `xlarge`, or `pdf`.
* `with_previews` (bool): Include file preview information?
* `with_priority_color` (bool): Include file priority color information?
* `with_direct_connection_info` (bool): Include optional direct connection information for a direct Agent transfer attempt?


---

## Upload File

```
Task<RemoteFile> RemoteFile.Create(
    string path, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task<RemoteFile> client.RemoteFiles.CreateAsync(
    string path, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `path` (string): Required - Path to operate on.
* `action` (string): The action to perform.  Can be `append`, `attachment`, `end`, `upload`, `put`, or may not exist
* `custom_metadata` (object): Custom metadata map to save when `action=end` completes the upload.  Replaces existing metadata; an empty map clears it.  No separate metadata-edit permission is required.  Supported on native files and configured remote mounts, excluding remote server automount paths.  Limited to 32 keys, 256 characters per key and 1024 characters per value.
* `etags[etag]` (string[]): etag identifier.
* `etags[part]` (Nullable<Int64>[]): Part number.
* `length` (Nullable<Int64>): Length of file.
* `mkdir_parents` (bool): Create parent directories if they do not exist?
* `part` (Nullable<Int64>): Part if uploading a part.
* `parts` (Nullable<Int64>): How many parts to fetch?
* `provided_mtime` (string): User provided modification time.
* `ref` (string): 
* `restart` (Nullable<Int64>): File byte offset to restart from.
* `size` (Nullable<Int64>): Size of file.
* `copy_behaviors` (bool): If copying a folder, also copy supported behaviors, email notification subscriptions, and per-folder branding to the destination folder tree?
* `structure` (string): If copying folder, copy just the structure?
* `with_rename` (bool): Allow file rename instead of overwrite?
* `buffered_upload` (bool): If true, and the path refers to a destination not stored on Files.com (such as a remote server mount), the upload will be uploaded first to Files.com before being sent to the remote server mount. This can allow clients to upload using parallel parts to a remote server destination that does not offer parallel parts support natively.
* `with_direct_connection_info` (bool): Include optional direct connection information for a direct Agent transfer attempt?


---

## Update File/Folder Metadata

```
Task<RemoteFile> RemoteFile.Update(
    string path, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task<RemoteFile> client.RemoteFiles.UpdateAsync(
    string path, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `path` (string): Required - Path to operate on.
* `custom_metadata` (object): Custom metadata map. Replaces existing metadata; an empty map clears it. Requires Full or Admin permission. Uploaders with Write permission can supply custom metadata when completing an upload instead.
* `provided_mtime` (string): Modified time of file.
* `priority_color` (string): Priority/Bookmark color of file.


---

## Delete File/Folder

```
Task RemoteFile.Delete(
    string path, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task client.RemoteFiles.DeleteAsync(
    string path, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `path` (string): Required - Path to operate on.
* `recursive` (bool): If true, will recursively delete folders.  Otherwise, will error on non-empty folders.


---

## List the contents of a ZIP file

```
Task<ZipListEntry[]> RemoteFile.ZipListContents(
    string path, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task<ZipListEntry[]> client.RemoteFiles.ZipListContentsAsync(
    string path, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `path` (string): Required - Path to operate on.


---

## Find File/Folder by Path

```
Task<RemoteFile> RemoteFile.Find(
    string path, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task<RemoteFile> client.RemoteFiles.FindAsync(
    string path, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `path` (string): Required - Path to operate on.
* `preview_size` (string): Request a preview size.  Can be `small` (default), `large`, `xlarge`, or `pdf`.
* `with_previews` (bool): Include file preview information?
* `with_priority_color` (bool): Include file priority color information?


---

## Create a ZIP from one or more paths and save it to a destination path

```
Task<FileAction> RemoteFile.Zip(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task<FileAction> client.RemoteFiles.ZipAsync(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `paths` (string[]): Required - Paths to include in the ZIP.
* `destination` (string): Required - Destination file path for the ZIP.
* `archive_format` (string): Archive format to create.
* `overwrite` (bool): Overwrite existing file in the destination?


---

## Extract a ZIP file to a destination folder

```
Task<FileAction> RemoteFile.Unzip(
    string path, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task<FileAction> client.RemoteFiles.UnzipAsync(
    string path, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `path` (string): Required - ZIP file path to extract.
* `destination` (string): Required - Destination folder path for extracted files.
* `filename` (string): Optional single entry filename to extract.
* `overwrite` (bool): Overwrite existing files in the destination?


---

## Encrypt a file with GPG and save it to a destination path

```
Task<FileAction> RemoteFile.GpgEncrypt(
    string path, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task<FileAction> client.RemoteFiles.GpgEncryptAsync(
    string path, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `path` (string): Required - Path to operate on.
* `destination` (string): Required - Destination file path for the encrypted file.
* `gpg_key_ids` (Nullable<Int64>[]): GPG Key IDs to encrypt with.
* `gpg_key_partner_id` (Nullable<Int64>): Partner ID whose GPG keys should be used for encryption.
* `signing_key_id` (Nullable<Int64>): Optional GPG Key ID to sign with.
* `armor` (bool): Output ASCII-armored encrypted data.
* `overwrite` (bool): Overwrite existing file in the destination?


---

## Decrypt a GPG-encrypted file and save it to a destination path

```
Task<FileAction> RemoteFile.GpgDecrypt(
    string path, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task<FileAction> client.RemoteFiles.GpgDecryptAsync(
    string path, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `path` (string): Required - Path to operate on.
* `destination` (string): Required - Destination file path for the decrypted file.
* `gpg_key_ids` (Nullable<Int64>[]): GPG Key IDs to decrypt with. If omitted, every accessible private GPG key in the source workspace is used.
* `gpg_key_partner_id` (Nullable<Int64>): Partner ID whose GPG keys should be used for decryption.
* `use_all_private_keys` (bool): Use every accessible private GPG key in the source workspace for decryption.
* `ignore_mdc_error` (bool): Ignore errors from the MDC (modification detection code) check.
* `overwrite` (bool): Overwrite existing file in the destination?


---

## Transform a file and save the output to a destination path

```
Task<FileAction> RemoteFile.Transform(
    string path, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task<FileAction> client.RemoteFiles.TransformAsync(
    string path, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `path` (string): Required - Path to operate on.
* `destination` (string): Required - Destination file path for the transformed output.
* `transform_type` (string): Required - Transform type. Supported values are `image_convert`, `document_convert`, and `files_transform_script_execute`.
* `target_format` (string): Required - Destination format to create.
* `script` (string): Files TransformScript source. Required when transform_type is `files_transform_script_execute`.
* `width` (Nullable<Int64>): Maximum output width for image_convert.
* `height` (Nullable<Int64>): Maximum output height for image_convert.
* `overwrite` (bool): Overwrite existing file in the destination?


---

## Move File/Folder

```
Task<FileAction> RemoteFile.Move(
    string path, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task<FileAction> client.RemoteFiles.MoveAsync(
    string path, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `path` (string): Required - Path to operate on.
* `destination` (string): Required - Move destination path.
* `overwrite` (bool): Overwrite existing file(s) in the destination?


---

## Copy File/Folder

```
Task<FileAction> RemoteFile.Copy(
    string path, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task<FileAction> client.RemoteFiles.CopyAsync(
    string path, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `path` (string): Required - Path to operate on.
* `destination` (string): Required - Copy destination path.
* `copy_behaviors` (bool): If copying a folder, also copy supported behaviors, email notification subscriptions, and per-folder branding to the destination folder tree?
* `structure` (bool): Copy structure only?
* `overwrite` (bool): Overwrite existing file(s) in the destination?


---

## Delete File/Folder and return its File Action.  A pending or processing deletion continues in the background after this returns; check its File Migration for completion.  Waiting for the File Migration does not cancel the deletion

```
Task<FileAction> RemoteFile.BeginDelete(
    string path, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task<FileAction> client.RemoteFiles.BeginDeleteAsync(
    string path, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `path` (string): Required - Path to operate on.
* `recursive` (bool): If true, will recursively delete folders.  Otherwise, will error on non-empty folders.


---

## Begin File Upload

```
Task<FileUploadPart[]> RemoteFile.BeginUpload(
    string path, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task<FileUploadPart[]> client.RemoteFiles.BeginUploadAsync(
    string path, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `path` (string): Required - Path to operate on.
* `mkdir_parents` (bool): Create parent directories if they do not exist?
* `part` (Nullable<Int64>): Part if uploading a part.
* `parts` (Nullable<Int64>): How many parts to fetch?
* `ref` (string): 
* `restart` (Nullable<Int64>): File byte offset to restart from.
* `size` (Nullable<Int64>): Total bytes of file being uploaded (include bytes being retained if appending/restarting).
* `with_rename` (bool): Allow file rename instead of overwrite?
* `buffered_upload` (bool): If true, and the path refers to a destination not stored on Files.com (such as a remote server mount), the upload will be uploaded first to Files.com before being sent to the remote server mount. This can allow clients to upload using parallel parts to a remote server destination that does not offer parallel parts support natively.
* `with_direct_connection_info` (bool): Include optional direct connection information for a direct Agent transfer attempt?


---

## Download File

```
var remoteFile = await RemoteFile.Find("path/file.txt");

var parameters = new Dictionary<string, object>();

parameters.Add("with_previews", false);
parameters.Add("with_priority_color", false);
parameters.Add("with_direct_connection_info", false);

await remoteFile.Download(parameters);
```

`DownloadAsync(parameters, cancellationToken)` does the same and can be cancelled. The object sends it with the client it came from.

### Parameters

* `path` (string): Required - Path to operate on.
* `action` (string): Can be blank, `redirect` or `stat`.  If set to `stat`, we will return file information but without a download URL, and without logging a download.  If set to `redirect` we will serve a 302 redirect directly to the file.  This is used for integrations with Zapier, and is not recommended for most integrations.
* `preview_size` (string): Request a preview size.  Can be `small` (default), `large`, `xlarge`, or `pdf`.
* `with_previews` (bool): Include file preview information?
* `with_priority_color` (bool): Include file priority color information?
* `with_direct_connection_info` (bool): Include optional direct connection information for a direct Agent transfer attempt?


---

## Update File/Folder Metadata

```
var remoteFile = await RemoteFile.Find("path/file.txt");

var parameters = new Dictionary<string, object>();

parameters.Add("custom_metadata", new Dictionary<string, object> { { "department", "finance" } });
parameters.Add("provided_mtime", "2000-01-01T01:00:00Z");
parameters.Add("priority_color", "red");

await remoteFile.Update(parameters);
```

`UpdateAsync(parameters, cancellationToken)` does the same and can be cancelled. The object sends it with the client it came from.
When it succeeds, the object takes the attributes Files.com returns. The `RemoteFile` it returns is a separate object with those attributes.

### Parameters

* `path` (string): Required - Path to operate on.
* `custom_metadata` (object): Custom metadata map. Replaces existing metadata; an empty map clears it. Requires Full or Admin permission. Uploaders with Write permission can supply custom metadata when completing an upload instead.
* `provided_mtime` (string): Modified time of file.
* `priority_color` (string): Priority/Bookmark color of file.


---

## Delete File/Folder

```
var remoteFile = await RemoteFile.Find("path/file.txt");

var parameters = new Dictionary<string, object>();

parameters.Add("recursive", false);

await remoteFile.Delete(parameters);
```

`DeleteAsync(parameters, cancellationToken)` does the same and can be cancelled. The object sends it with the client it came from.

### Parameters

* `path` (string): Required - Path to operate on.
* `recursive` (bool): If true, will recursively delete folders.  Otherwise, will error on non-empty folders.


---

## List the contents of a ZIP file

```
var remoteFile = await RemoteFile.Find("path/file.txt");

var parameters = new Dictionary<string, object>();

await remoteFile.ZipListContents(parameters);
```

`ZipListContentsAsync(parameters, cancellationToken)` does the same and can be cancelled. The object sends it with the client it came from.

### Parameters

* `path` (string): Required - Path to operate on.


---

## Extract a ZIP file to a destination folder

```
var remoteFile = await RemoteFile.Find("path/file.txt");

var parameters = new Dictionary<string, object>();

parameters.Add("destination", "destination");
parameters.Add("overwrite", false);

await remoteFile.Unzip(parameters);
```

`UnzipAsync(parameters, cancellationToken)` does the same and can be cancelled. The object sends it with the client it came from.

### Parameters

* `path` (string): Required - ZIP file path to extract.
* `destination` (string): Required - Destination folder path for extracted files.
* `filename` (string): Optional single entry filename to extract.
* `overwrite` (bool): Overwrite existing files in the destination?


---

## Encrypt a file with GPG and save it to a destination path

```
var remoteFile = await RemoteFile.Find("path/file.txt");

var parameters = new Dictionary<string, object>();

parameters.Add("destination", "destination");
parameters.Add("gpg_key_partner_id", 1L);
parameters.Add("signing_key_id", 1L);
parameters.Add("armor", false);
parameters.Add("overwrite", false);

await remoteFile.GpgEncrypt(parameters);
```

`GpgEncryptAsync(parameters, cancellationToken)` does the same and can be cancelled. The object sends it with the client it came from.

### Parameters

* `path` (string): Required - Path to operate on.
* `destination` (string): Required - Destination file path for the encrypted file.
* `gpg_key_ids` (Nullable<Int64>[]): GPG Key IDs to encrypt with.
* `gpg_key_partner_id` (Nullable<Int64>): Partner ID whose GPG keys should be used for encryption.
* `signing_key_id` (Nullable<Int64>): Optional GPG Key ID to sign with.
* `armor` (bool): Output ASCII-armored encrypted data.
* `overwrite` (bool): Overwrite existing file in the destination?


---

## Decrypt a GPG-encrypted file and save it to a destination path

```
var remoteFile = await RemoteFile.Find("path/file.txt");

var parameters = new Dictionary<string, object>();

parameters.Add("destination", "destination");
parameters.Add("gpg_key_partner_id", 1L);
parameters.Add("use_all_private_keys", false);
parameters.Add("ignore_mdc_error", false);
parameters.Add("overwrite", false);

await remoteFile.GpgDecrypt(parameters);
```

`GpgDecryptAsync(parameters, cancellationToken)` does the same and can be cancelled. The object sends it with the client it came from.

### Parameters

* `path` (string): Required - Path to operate on.
* `destination` (string): Required - Destination file path for the decrypted file.
* `gpg_key_ids` (Nullable<Int64>[]): GPG Key IDs to decrypt with. If omitted, every accessible private GPG key in the source workspace is used.
* `gpg_key_partner_id` (Nullable<Int64>): Partner ID whose GPG keys should be used for decryption.
* `use_all_private_keys` (bool): Use every accessible private GPG key in the source workspace for decryption.
* `ignore_mdc_error` (bool): Ignore errors from the MDC (modification detection code) check.
* `overwrite` (bool): Overwrite existing file in the destination?


---

## Transform a file and save the output to a destination path

```
var remoteFile = await RemoteFile.Find("path/file.txt");

var parameters = new Dictionary<string, object>();

parameters.Add("destination", "destination");
parameters.Add("transform_type", "transform_type");
parameters.Add("target_format", "target_format");
parameters.Add("width", 1L);
parameters.Add("height", 1L);
parameters.Add("overwrite", false);

await remoteFile.Transform(parameters);
```

`TransformAsync(parameters, cancellationToken)` does the same and can be cancelled. The object sends it with the client it came from.

### Parameters

* `path` (string): Required - Path to operate on.
* `destination` (string): Required - Destination file path for the transformed output.
* `transform_type` (string): Required - Transform type. Supported values are `image_convert`, `document_convert`, and `files_transform_script_execute`.
* `target_format` (string): Required - Destination format to create.
* `script` (string): Files TransformScript source. Required when transform_type is `files_transform_script_execute`.
* `width` (Nullable<Int64>): Maximum output width for image_convert.
* `height` (Nullable<Int64>): Maximum output height for image_convert.
* `overwrite` (bool): Overwrite existing file in the destination?


---

## Move File/Folder

```
var remoteFile = await RemoteFile.Find("path/file.txt");

var parameters = new Dictionary<string, object>();

parameters.Add("destination", "destination");
parameters.Add("overwrite", false);

await remoteFile.Move(parameters);
```

`MoveAsync(parameters, cancellationToken)` does the same and can be cancelled. The object sends it with the client it came from.

### Parameters

* `path` (string): Required - Path to operate on.
* `destination` (string): Required - Move destination path.
* `overwrite` (bool): Overwrite existing file(s) in the destination?


---

## Copy File/Folder

```
var remoteFile = await RemoteFile.Find("path/file.txt");

var parameters = new Dictionary<string, object>();

parameters.Add("destination", "destination");
parameters.Add("copy_behaviors", false);
parameters.Add("structure", false);
parameters.Add("overwrite", false);

await remoteFile.Copy(parameters);
```

`CopyAsync(parameters, cancellationToken)` does the same and can be cancelled. The object sends it with the client it came from.

### Parameters

* `path` (string): Required - Path to operate on.
* `destination` (string): Required - Copy destination path.
* `copy_behaviors` (bool): If copying a folder, also copy supported behaviors, email notification subscriptions, and per-folder branding to the destination folder tree?
* `structure` (bool): Copy structure only?
* `overwrite` (bool): Overwrite existing file(s) in the destination?


---

## Delete File/Folder and return its File Action.  A pending or processing deletion continues in the background after this returns; check its File Migration for completion.  Waiting for the File Migration does not cancel the deletion

```
var remoteFile = await RemoteFile.Find("path/file.txt");

var parameters = new Dictionary<string, object>();

parameters.Add("recursive", false);

await remoteFile.BeginDelete(parameters);
```

`BeginDeleteAsync(parameters, cancellationToken)` does the same and can be cancelled. The object sends it with the client it came from.

### Parameters

* `path` (string): Required - Path to operate on.
* `recursive` (bool): If true, will recursively delete folders.  Otherwise, will error on non-empty folders.


---

## Begin File Upload

```
var remoteFile = await RemoteFile.Find("path/file.txt");

var parameters = new Dictionary<string, object>();

parameters.Add("mkdir_parents", false);
parameters.Add("part", 1L);
parameters.Add("parts", 1L);
parameters.Add("ref", "upload-1");
parameters.Add("restart", 1L);
parameters.Add("size", 1L);
parameters.Add("with_rename", false);
parameters.Add("buffered_upload", false);
parameters.Add("with_direct_connection_info", false);

await remoteFile.BeginUpload(parameters);
```

`BeginUploadAsync(parameters, cancellationToken)` does the same and can be cancelled. The object sends it with the client it came from.

### Parameters

* `path` (string): Required - Path to operate on.
* `mkdir_parents` (bool): Create parent directories if they do not exist?
* `part` (Nullable<Int64>): Part if uploading a part.
* `parts` (Nullable<Int64>): How many parts to fetch?
* `ref` (string): 
* `restart` (Nullable<Int64>): File byte offset to restart from.
* `size` (Nullable<Int64>): Total bytes of file being uploaded (include bytes being retained if appending/restarting).
* `with_rename` (bool): Allow file rename instead of overwrite?
* `buffered_upload` (bool): If true, and the path refers to a destination not stored on Files.com (such as a remote server mount), the upload will be uploaded first to Files.com before being sent to the remote server mount. This can allow clients to upload using parallel parts to a remote server destination that does not offer parallel parts support natively.
* `with_direct_connection_info` (bool): Include optional direct connection information for a direct Agent transfer attempt?


---

## Save

```
await remoteFile.SaveAsync(cancellationToken);
```

Creates the object on Files.com if its action is set, or else updates it. It sends the attributes set on the object, in its constructor or with its properties, or changed in place, such as an element of an array, since it was made or last came from Files.com, and only those the operation takes, each in the form its parameter takes. When it succeeds, the object takes the attributes Files.com returns. `Save()` does the same without a cancellation token.
