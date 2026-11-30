# FilesCom.Models.Bundle

## Example Bundle Object

```
{
  "code": "abc123",
  "color_left": "#0066a7",
  "color_link": "#d34f5d",
  "color_text": "#0066a7",
  "color_top": "#000000",
  "color_top_text": "#ffffff",
  "url": "https://subdomain.files.com/f/12345678",
  "description": "The public description of the bundle.",
  "expires_at": "2000-01-01T01:00:00Z",
  "password_protected": false,
  "permissions": "read",
  "preview_only": false,
  "require_registration": false,
  "require_share_recipient": false,
  "require_logout": true,
  "clickwrap_body": "[Legal text]",
  "form_field_set": {
    "id": 1,
    "title": "Sample Form Title",
    "require_complete_metadata_capture": false,
    "form_layout": [
      1,
      2,
      3,
      4
    ],
    "form_fields": [
      {
        "id": 1,
        "label": "Sample Label",
        "required": true,
        "help_text": "Help Text",
        "field_type": "text",
        "options_for_select": [
          "red",
          "green",
          "blue"
        ],
        "default_option": "red",
        "form_field_set_id": 1
      }
    ],
    "skip_name": true,
    "skip_email": true,
    "skip_company": true,
    "in_use": true
  },
  "skip_name": true,
  "skip_email": true,
  "start_access_on_date": "2000-01-01T01:00:00Z",
  "skip_company": true,
  "id": 1,
  "bypasses_site_expiration_rules": true,
  "created_at": "2000-01-01T01:00:00Z",
  "deleted": true,
  "deleted_at": "2000-01-01T01:00:00Z",
  "dont_separate_submissions_by_folder": true,
  "effective_expires_at": "2000-01-01T01:00:00Z",
  "max_uses": 1,
  "effective_max_uses": 1,
  "internal_name": "Quarterly reports",
  "note": "The internal note on the bundle.",
  "path_template": "{{name}}_{{ip}}",
  "path_template_time_zone": "Eastern Time (US & Canada)",
  "send_email_receipt_to_uploader": true,
  "snapshot_id": 1,
  "user_id": 1,
  "username": "user",
  "group_id": 1,
  "clickwrap_id": 1,
  "inbox_id": 1,
  "watermark_attachment": {
    "name": "My logo",
    "uri": "https://mysite.files.com/.../my_image.png"
  },
  "watermark_value": {
    "gravity": "SouthWest",
    "max_height_or_width": 20,
    "transparency": 25
  },
  "send_one_time_password_to_recipient_at_registration": true,
  "workspace_id": 1,
  "has_inbox": true,
  "dont_allow_folders_in_uploads": true,
  "requested_upload_slots": [
    {
      "name": "Photo ID"
    }
  ],
  "paths": [
    "file.txt"
  ],
  "bundlepaths": [
    {
      "recursive": true,
      "path": "example"
    }
  ]
}
```

* `code` / `Code`  (string): Bundle code.  This code forms the end part of the Public URL.
* `color_left` / `ColorLeft`  (string): Page link and button color
* `color_link` / `ColorLink`  (string): Top bar link color
* `color_text` / `ColorText`  (string): Page link and button color
* `color_top` / `ColorTop`  (string): Top bar background color
* `color_top_text` / `ColorTopText`  (string): Top bar text color
* `url` / `Url`  (string): Public URL of Share Link
* `description` / `Description`  (string): Public description
* `expires_at` / `ExpiresAt`  (Nullable<DateTime>): Explicit Bundle expiration date/time. If not set, the site-wide expiration setting may apply.
* `password_protected` / `PasswordProtected`  (bool): Is this bundle password protected?
* `permissions` / `Permissions`  (string): Permissions that apply to Folders in this Share Link.
* `preview_only` / `PreviewOnly`  (bool): 
* `require_registration` / `RequireRegistration`  (bool): Show a registration page that captures the downloader's name and email address?
* `require_share_recipient` / `RequireShareRecipient`  (bool): Only allow access to recipients who have explicitly received the share via an email sent through the Files.com UI?
* `require_logout` / `RequireLogout`  (bool): If true, we will hide the 'Remember Me' box on the Bundle registration page, requiring that the user logout and log back in every time they visit the page.
* `clickwrap_body` / `ClickwrapBody`  (string): Legal text that must be agreed to prior to accessing Bundle.
* `form_field_set` / `FormFieldSet`  (FormFieldSet): Custom Form to use
* `skip_name` / `SkipName`  (bool): BundleRegistrations can be saved without providing name?
* `skip_email` / `SkipEmail`  (bool): BundleRegistrations can be saved without providing email?
* `start_access_on_date` / `StartAccessOnDate`  (Nullable<DateTime>): Date when share will start to be accessible. If `nil` access granted right after create.
* `skip_company` / `SkipCompany`  (bool): BundleRegistrations can be saved without providing company?
* `id` / `Id`  (Nullable<Int64>): Bundle ID
* `bypasses_site_expiration_rules` / `BypassesSiteExpirationRules`  (bool): If true, this Share Link bypasses site-wide expiration rules. Only site admins may set this.
* `created_at` / `CreatedAt`  (Nullable<DateTime>): Bundle created at date/time
* `deleted` / `Deleted`  (bool): Indicates if the bundle has been deleted.
* `deleted_at` / `DeletedAt`  (Nullable<DateTime>): Bundle deleted at date/time
* `dont_separate_submissions_by_folder` / `DontSeparateSubmissionsByFolder`  (bool): Do not create subfolders for files uploaded to this share. Upload-only Share Links with non-recursive folder access require this to be true. If omitted on create, the API sets it to true for those links. Note: there are subtle security pitfalls with allowing anonymous uploads from multiple users to live in the same folder. We strongly discourage use of this option unless absolutely required.
* `effective_expires_at` / `EffectiveExpiresAt`  (Nullable<DateTime>): Read-only expiration date/time, using the explicit expiration or the site-wide setting when applicable. Null when the Share Link does not expire.
* `max_uses` / `MaxUses`  (Nullable<Int64>): Visitor limit configured for this Share Link. Null uses the Site-wide cap, if set. The configured limit cannot exceed the Site-wide cap.
* `effective_max_uses` / `EffectiveMaxUses`  (Nullable<Int64>): Read-only visitor limit actually enforced for this Share Link. Uses the lower of the link limit and the Site-wide cap when both are set. Null means unlimited.
* `internal_name` / `InternalName`  (string): Internal name for identifying this Share Link.
* `note` / `Note`  (string): Bundle internal note
* `path_template` / `PathTemplate`  (string): Template for creating submission subfolders. Can use the uploader's name, email address, ip, company, `strftime` directives, and any custom form data.
* `path_template_time_zone` / `PathTemplateTimeZone`  (string): Timezone to use when rendering timestamps in path templates.
* `send_email_receipt_to_uploader` / `SendEmailReceiptToUploader`  (bool): Send delivery receipt to the uploader. Note: For writable share only
* `snapshot_id` / `SnapshotId`  (Nullable<Int64>): ID of the snapshot containing this bundle's contents.
* `user_id` / `UserId`  (Nullable<Int64>): Bundle creator user ID
* `username` / `Username`  (string): Bundle creator username
* `group_id` / `GroupId`  (Nullable<Int64>): Owning group ID. If set, members of this group can view, edit, and share this Share Link.
* `clickwrap_id` / `ClickwrapId`  (Nullable<Int64>): ID of the clickwrap to use with this bundle.
* `inbox_id` / `InboxId`  (Nullable<Int64>): ID of the associated inbox, if available.
* `watermark_attachment` / `WatermarkAttachment`  (Image): Preview watermark image applied to all bundle items.
* `watermark_value` / `WatermarkValue`  (object): Preview watermark settings applied to all bundle items. Uses the same keys as Behavior.value
* `send_one_time_password_to_recipient_at_registration` / `SendOneTimePasswordToRecipientAtRegistration`  (bool): If true, require_share_recipient bundles will send a one-time password to the recipient when they register. Cannot be enabled if the bundle has a password set.
* `workspace_id` / `WorkspaceId`  (Nullable<Int64>): Workspace ID. `0` means the default workspace.
* `has_inbox` / `HasInbox`  (bool): Does this bundle have an associated inbox?
* `dont_allow_folders_in_uploads` / `DontAllowFoldersInUploads`  (bool): Should folder uploads be prevented?
* `requested_upload_slots` / `RequestedUploadSlots`  (object[]): Upload slots requested by the associated Inbox. Each slot contains a name used as its label and destination subfolder name.
* `paths` / `Paths`  (string[]): A list of paths in this bundle.  For performance reasons, this is not provided when listing bundles.
* `bundlepaths` / `Bundlepaths`  (BundlePath[]): A list of bundlepaths in this bundle.  For performance reasons, this is not provided when listing bundles.
* `password` / `Password`  (string): Password for this bundle.
* `form_field_set_id` / `FormFieldSetId`  (Nullable<Int64>): Id of Form Field Set to use with this bundle
* `create_snapshot` / `CreateSnapshot`  (bool): If true, create a snapshot of this bundle's contents.
* `finalize_snapshot` / `FinalizeSnapshot`  (bool): If true, finalize the snapshot of this bundle's contents. Note that `create_snapshot` must also be true.
* `watermark_attachment_file` / `WatermarkAttachmentFile`  (FileAttachment): Preview watermark image applied to all bundle items.
* `watermark_attachment_delete` / `WatermarkAttachmentDelete`  (bool): If true, will delete the file stored in watermark_attachment


---

## List Share Links

```
FilesList<Bundle> Bundle.List(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials:

```
FilesList<Bundle> client.Bundles.List(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

### Parameters

* `user_id` (Nullable<Int64>): User ID.  Provide a value of `0` to operate the current session's user.
* `cursor` (string): Used for pagination.  When a list request has more records available, cursors are provided in the response headers `X-Files-Cursor-Next` and `X-Files-Cursor-Prev`.  Send one of those cursor value here to resume an existing list from the next available record.  Note: many of our SDKs have iterator methods that will automatically handle cursor-based pagination.
* `per_page` (Nullable<Int64>): Number of records to show per page.  (Max: 10000, 1,000 or less is recommended).
* `sort_by` (object): If set, sort records by the specified field in either `asc` or `desc` direction. Valid fields are `expires_at`.
* `filter` (object): If set, return records where the specified field is equal to the supplied value. Valid fields are `created_at`, `expires_at`, `code`, `group_id`, `user_id` or `bypasses_site_expiration_rules`. Valid field combinations are `[ group_id, expires_at ]` and `[ user_id, expires_at ]`.
* `filter_gt` (object): If set, return records where the specified field is greater than the supplied value. Valid fields are `created_at` and `expires_at`.
* `filter_gteq` (object): If set, return records where the specified field is greater than or equal the supplied value. Valid fields are `created_at` and `expires_at`.
* `filter_prefix` (object): If set, return records where the specified field is prefixed by the supplied value. Valid fields are `code`.
* `filter_lt` (object): If set, return records where the specified field is less than the supplied value. Valid fields are `created_at` and `expires_at`.
* `filter_lteq` (object): If set, return records where the specified field is less than or equal the supplied value. Valid fields are `created_at` and `expires_at`.
* `deleted` (bool): If true, only list deleted Share Links.


---

## Show Share Link

```
Task<Bundle> Bundle.Find(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task<Bundle> client.Bundles.FindAsync(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `id` (Nullable<Int64>): Required - Bundle ID.
* `deleted` (bool): If true, show a deleted Share Link.


---

## Create Share Link

```
Task<Bundle> Bundle.Create(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task<Bundle> client.Bundles.CreateAsync(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `user_id` (Nullable<Int64>): User ID.  Provide a value of `0` to operate the current session's user.
* `paths` (string[]): Required - A list of paths to include in this bundle.
* `password` (string): Password for this bundle.
* `bypasses_site_expiration_rules` (bool): If true, this Share Link bypasses site-wide expiration rules. Only site admins may set this.
* `form_field_set_id` (Nullable<Int64>): Id of Form Field Set to use with this bundle
* `create_snapshot` (bool): If true, create a snapshot of this bundle's contents.
* `dont_separate_submissions_by_folder` (bool): Do not create subfolders for files uploaded to this share. Upload-only Share Links with non-recursive folder access require this to be true. If omitted on create, the API sets it to true for those links. Note: there are subtle security pitfalls with allowing anonymous uploads from multiple users to live in the same folder. We strongly discourage use of this option unless absolutely required.
* `expires_at` (string): Explicit Bundle expiration date/time. If not set, the site-wide expiration setting may apply.
* `finalize_snapshot` (bool): If true, finalize the snapshot of this bundle's contents. Note that `create_snapshot` must also be true.
* `max_uses` (Nullable<Int64>): Visitor limit configured for this Share Link. Null uses the Site-wide cap, if set. The configured limit cannot exceed the Site-wide cap.
* `group_id` (Nullable<Int64>): Owning group ID. If set, members of this group can view, edit, and share this Share Link.
* `internal_name` (string): Internal name for identifying this Share Link.
* `description` (string): Public description
* `note` (string): Bundle internal note
* `code` (string): Bundle code.  This code forms the end part of the Public URL.
* `path_template` (string): Template for creating submission subfolders. Can use the uploader's name, email address, ip, company, `strftime` directives, and any custom form data.
* `path_template_time_zone` (string): Timezone to use when rendering timestamps in path templates.
* `permissions` (string): Permissions that apply to Folders in this Share Link.
* `require_registration` (bool): Show a registration page that captures the downloader's name and email address?
* `clickwrap_id` (Nullable<Int64>): ID of the clickwrap to use with this bundle.
* `inbox_id` (Nullable<Int64>): ID of the associated inbox, if available.
* `require_share_recipient` (bool): Only allow access to recipients who have explicitly received the share via an email sent through the Files.com UI?
* `send_one_time_password_to_recipient_at_registration` (bool): If true, require_share_recipient bundles will send a one-time password to the recipient when they register. Cannot be enabled if the bundle has a password set.
* `send_email_receipt_to_uploader` (bool): Send delivery receipt to the uploader. Note: For writable share only
* `skip_email` (bool): BundleRegistrations can be saved without providing email?
* `skip_name` (bool): BundleRegistrations can be saved without providing name?
* `skip_company` (bool): BundleRegistrations can be saved without providing company?
* `start_access_on_date` (string): Date when share will start to be accessible. If `nil` access granted right after create.
* `snapshot_id` (Nullable<Int64>): ID of the snapshot containing this bundle's contents.
* `workspace_id` (Nullable<Int64>): Workspace ID. `0` means the default workspace.
* `watermark_attachment_file` (FileAttachment): Preview watermark image applied to all bundle items.
* `watermark_value` (object): Preview watermark settings applied to all bundle items. Uses the same keys as Behavior.value


---

## Send email(s) with a link to bundle

```
Task Bundle.Share(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task client.Bundles.ShareAsync(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `id` (Nullable<Int64>): Required - Bundle ID.
* `to` (string[]): A list of email addresses to share this bundle with. Required unless `recipients` is used.
* `note` (string): Note to include in email.
* `recipients` (object[]): A list of recipients to share this bundle with. Required unless `to` is used.


---

## Update Share Link

```
Task<Bundle> Bundle.Update(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task<Bundle> client.Bundles.UpdateAsync(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `id` (Nullable<Int64>): Required - Bundle ID.
* `paths` (string[]): A list of paths to include in this bundle.
* `password` (string): Password for this bundle.
* `bypasses_site_expiration_rules` (bool): If true, this Share Link bypasses site-wide expiration rules. Only site admins may set this.
* `form_field_set_id` (Nullable<Int64>): Id of Form Field Set to use with this bundle
* `clickwrap_id` (Nullable<Int64>): ID of the clickwrap to use with this bundle.
* `code` (string): Bundle code.  This code forms the end part of the Public URL.
* `create_snapshot` (bool): If true, create a snapshot of this bundle's contents.
* `description` (string): Public description
* `dont_separate_submissions_by_folder` (bool): Do not create subfolders for files uploaded to this share. Upload-only Share Links with non-recursive folder access require this to be true. If omitted on create, the API sets it to true for those links. Note: there are subtle security pitfalls with allowing anonymous uploads from multiple users to live in the same folder. We strongly discourage use of this option unless absolutely required.
* `expires_at` (string): Explicit Bundle expiration date/time. If not set, the site-wide expiration setting may apply.
* `finalize_snapshot` (bool): If true, finalize the snapshot of this bundle's contents. Note that `create_snapshot` must also be true.
* `inbox_id` (Nullable<Int64>): ID of the associated inbox, if available.
* `max_uses` (Nullable<Int64>): Visitor limit configured for this Share Link. Null uses the Site-wide cap, if set. The configured limit cannot exceed the Site-wide cap.
* `group_id` (Nullable<Int64>): Owning group ID. If set, members of this group can view, edit, and share this Share Link.
* `internal_name` (string): Internal name for identifying this Share Link.
* `note` (string): Bundle internal note
* `path_template` (string): Template for creating submission subfolders. Can use the uploader's name, email address, ip, company, `strftime` directives, and any custom form data.
* `path_template_time_zone` (string): Timezone to use when rendering timestamps in path templates.
* `permissions` (string): Permissions that apply to Folders in this Share Link.
* `require_registration` (bool): Show a registration page that captures the downloader's name and email address?
* `require_share_recipient` (bool): Only allow access to recipients who have explicitly received the share via an email sent through the Files.com UI?
* `send_one_time_password_to_recipient_at_registration` (bool): If true, require_share_recipient bundles will send a one-time password to the recipient when they register. Cannot be enabled if the bundle has a password set.
* `send_email_receipt_to_uploader` (bool): Send delivery receipt to the uploader. Note: For writable share only
* `skip_company` (bool): BundleRegistrations can be saved without providing company?
* `start_access_on_date` (string): Date when share will start to be accessible. If `nil` access granted right after create.
* `skip_email` (bool): BundleRegistrations can be saved without providing email?
* `skip_name` (bool): BundleRegistrations can be saved without providing name?
* `user_id` (Nullable<Int64>): The owning user id. Only site admins can set this.
* `watermark_attachment_delete` (bool): If true, will delete the file stored in watermark_attachment
* `watermark_attachment_file` (FileAttachment): Preview watermark image applied to all bundle items.
* `watermark_value` (object): Preview watermark settings applied to all bundle items. Uses the same keys as Behavior.value
* `workspace_id` (Nullable<Int64>): Workspace ID. `0` means the default workspace.


---

## Update Bundle Path

```
Task<BundlePath> Bundle.UpdateBundle(
    Nullable<Int64> id, string path, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task<BundlePath> client.Bundles.UpdateBundleAsync(
    Nullable<Int64> id, string path, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `id` (Nullable<Int64>): Required - Bundle ID.
* `path` (string): Required - Path to operate on.
* `recursive` (bool): Required - Allow access to subfolders content?


---

## Delete Share Link

```
Task Bundle.Delete(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task client.Bundles.DeleteAsync(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `id` (Nullable<Int64>): Required - Bundle ID.


---

## Send email(s) with a link to bundle

```
var bundle = await Bundle.Find(1L);

var parameters = new Dictionary<string, object>();

parameters.Add("to", new string[] { "johndoe@gmail.com" });
parameters.Add("note", "Just a note.");
parameters.Add("recipients", new object[] { new Dictionary<string, object> { { "name", "John Doe" }, { "company", "Acme Ltd" }, { "recipient", "johndoe@gmail.com" } } });

await bundle.Share(parameters);
```

`ShareAsync(parameters, cancellationToken)` does the same and can be cancelled. The object sends it with the client it came from.

### Parameters

* `id` (Nullable<Int64>): Required - Bundle ID.
* `to` (string[]): A list of email addresses to share this bundle with. Required unless `recipients` is used.
* `note` (string): Note to include in email.
* `recipients` (object[]): A list of recipients to share this bundle with. Required unless `to` is used.


---

## Update Share Link

```
var bundle = await Bundle.Find(1L);

var parameters = new Dictionary<string, object>();

parameters.Add("paths", new string[] { "file.txt" });
parameters.Add("password", "Password");
parameters.Add("bypasses_site_expiration_rules", true);
parameters.Add("form_field_set_id", 1L);
parameters.Add("clickwrap_id", 1L);
parameters.Add("code", "abc123");
parameters.Add("create_snapshot", false);
parameters.Add("description", "The public description of the bundle.");
parameters.Add("dont_separate_submissions_by_folder", true);
parameters.Add("expires_at", "2000-01-01T01:00:00Z");
parameters.Add("finalize_snapshot", false);
parameters.Add("inbox_id", 1L);
parameters.Add("max_uses", 1L);
parameters.Add("group_id", 1L);
parameters.Add("internal_name", "Quarterly reports");
parameters.Add("note", "The internal note on the bundle.");
parameters.Add("path_template", "{{name}}_{{ip}}");
parameters.Add("path_template_time_zone", "Eastern Time (US & Canada)");
parameters.Add("permissions", "read");
parameters.Add("require_registration", false);
parameters.Add("require_share_recipient", false);
parameters.Add("send_one_time_password_to_recipient_at_registration", true);
parameters.Add("send_email_receipt_to_uploader", true);
parameters.Add("skip_company", true);
parameters.Add("start_access_on_date", "2000-01-01T01:00:00Z");
parameters.Add("skip_email", true);
parameters.Add("skip_name", true);
parameters.Add("user_id", 1L);
parameters.Add("watermark_attachment_delete", false);
parameters.Add("watermark_value", new Dictionary<string, object> { { "gravity", "SouthWest" }, { "max_height_or_width", 20 }, { "transparency", 25 } });
parameters.Add("workspace_id", 1L);

await bundle.Update(parameters);
```

`UpdateAsync(parameters, cancellationToken)` does the same and can be cancelled. The object sends it with the client it came from.
When it succeeds, the object takes the attributes Files.com returns. The `Bundle` it returns is a separate object with those attributes.

### Parameters

* `id` (Nullable<Int64>): Required - Bundle ID.
* `paths` (string[]): A list of paths to include in this bundle.
* `password` (string): Password for this bundle.
* `bypasses_site_expiration_rules` (bool): If true, this Share Link bypasses site-wide expiration rules. Only site admins may set this.
* `form_field_set_id` (Nullable<Int64>): Id of Form Field Set to use with this bundle
* `clickwrap_id` (Nullable<Int64>): ID of the clickwrap to use with this bundle.
* `code` (string): Bundle code.  This code forms the end part of the Public URL.
* `create_snapshot` (bool): If true, create a snapshot of this bundle's contents.
* `description` (string): Public description
* `dont_separate_submissions_by_folder` (bool): Do not create subfolders for files uploaded to this share. Upload-only Share Links with non-recursive folder access require this to be true. If omitted on create, the API sets it to true for those links. Note: there are subtle security pitfalls with allowing anonymous uploads from multiple users to live in the same folder. We strongly discourage use of this option unless absolutely required.
* `expires_at` (string): Explicit Bundle expiration date/time. If not set, the site-wide expiration setting may apply.
* `finalize_snapshot` (bool): If true, finalize the snapshot of this bundle's contents. Note that `create_snapshot` must also be true.
* `inbox_id` (Nullable<Int64>): ID of the associated inbox, if available.
* `max_uses` (Nullable<Int64>): Visitor limit configured for this Share Link. Null uses the Site-wide cap, if set. The configured limit cannot exceed the Site-wide cap.
* `group_id` (Nullable<Int64>): Owning group ID. If set, members of this group can view, edit, and share this Share Link.
* `internal_name` (string): Internal name for identifying this Share Link.
* `note` (string): Bundle internal note
* `path_template` (string): Template for creating submission subfolders. Can use the uploader's name, email address, ip, company, `strftime` directives, and any custom form data.
* `path_template_time_zone` (string): Timezone to use when rendering timestamps in path templates.
* `permissions` (string): Permissions that apply to Folders in this Share Link.
* `require_registration` (bool): Show a registration page that captures the downloader's name and email address?
* `require_share_recipient` (bool): Only allow access to recipients who have explicitly received the share via an email sent through the Files.com UI?
* `send_one_time_password_to_recipient_at_registration` (bool): If true, require_share_recipient bundles will send a one-time password to the recipient when they register. Cannot be enabled if the bundle has a password set.
* `send_email_receipt_to_uploader` (bool): Send delivery receipt to the uploader. Note: For writable share only
* `skip_company` (bool): BundleRegistrations can be saved without providing company?
* `start_access_on_date` (string): Date when share will start to be accessible. If `nil` access granted right after create.
* `skip_email` (bool): BundleRegistrations can be saved without providing email?
* `skip_name` (bool): BundleRegistrations can be saved without providing name?
* `user_id` (Nullable<Int64>): The owning user id. Only site admins can set this.
* `watermark_attachment_delete` (bool): If true, will delete the file stored in watermark_attachment
* `watermark_attachment_file` (FileAttachment): Preview watermark image applied to all bundle items.
* `watermark_value` (object): Preview watermark settings applied to all bundle items. Uses the same keys as Behavior.value
* `workspace_id` (Nullable<Int64>): Workspace ID. `0` means the default workspace.


---

## Update Bundle Path

```
var bundle = await Bundle.Find(1L);

var parameters = new Dictionary<string, object>();

parameters.Add("path", "path");
parameters.Add("recursive", true);

await bundle.UpdateBundle(parameters);
```

`UpdateBundleAsync(parameters, cancellationToken)` does the same and can be cancelled. The object sends it with the client it came from.

### Parameters

* `id` (Nullable<Int64>): Required - Bundle ID.
* `path` (string): Required - Path to operate on.
* `recursive` (bool): Required - Allow access to subfolders content?


---

## Delete Share Link

```
var bundle = await Bundle.Find(1L);

var parameters = new Dictionary<string, object>();

await bundle.Delete(parameters);
```

`DeleteAsync(parameters, cancellationToken)` does the same and can be cancelled. The object sends it with the client it came from.

### Parameters

* `id` (Nullable<Int64>): Required - Bundle ID.


---

## Save

```
await bundle.SaveAsync(cancellationToken);
```

Creates the object on Files.com, or updates it if it has an ID. It sends the attributes set on the object, in its constructor or with its properties, or changed in place, such as an element of an array, since it was made or last came from Files.com, and only those the operation takes, each in the form its parameter takes. When it succeeds, the object takes the attributes Files.com returns. `Save()` does the same without a cancellation token.
