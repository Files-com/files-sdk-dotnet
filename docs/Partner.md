# FilesCom.Models.Partner

## Example Partner Object

```
{
  "allow_bypassing_2fa_policies": false,
  "allowed_ips": "10.0.0.0/8\n127.0.0.1",
  "allow_credential_changes": false,
  "allow_providing_gpg_keys": false,
  "allow_user_creation": false,
  "cc_emails_to_responsible_party": false,
  "connections": [
    {
      "id": 1,
      "role": "guest",
      "site_id": 2,
      "site_name": "Acme Site",
      "mount_path": "_/Sites/2"
    }
  ],
  "id": 1,
  "ai_assistant_personality_id": 1,
  "workspace_id": 1,
  "name": "Acme Corp",
  "notes": "This is a note about the partner.",
  "partner_admin_ids": [
    1,
    2,
    3
  ],
  "partner_channel_template_id": 1,
  "partner_channel_template_ids": [
    1,
    2
  ],
  "partnership_role": "host",
  "responsible_group_id": 1,
  "responsible_user_id": 1,
  "root_folder": "/AcmeCorp",
  "show_partner_channel_home_page": false,
  "tags": "example",
  "user_ids": [
    1,
    2,
    3
  ]
}
```

* `allow_bypassing_2fa_policies` / `AllowBypassing2faPolicies`  (bool): Allow Partner Admins to change Two-Factor Authentication requirements for Partner Users.
* `allowed_ips` / `AllowedIps`  (string): A list of allowed IPs for this Partner. Newline delimited. Partner User IP access is allowed when the IP matches the Partner, User, or Site allowed IP lists.
* `allow_credential_changes` / `AllowCredentialChanges`  (bool): Allow Partner Admins to change usernames and email addresses, and change or reset credentials, for users belonging to this Partner.
* `allow_providing_gpg_keys` / `AllowProvidingGpgKeys`  (bool): Allow Partner Admins to provide GPG keys.
* `allow_user_creation` / `AllowUserCreation`  (bool): Allow Partner Admins to create users.
* `cc_emails_to_responsible_party` / `CcEmailsToResponsibleParty`  (bool): When `true`, the responsible User or Group receives eligible email copies for Partner Users without their own Responsible Party. Welcome emails trigger a separate onboarding notice. Password recovery links, email verification codes, and signed export links go only to the primary email address.
* `connections` / `Connections`  (PartnerConnection[]): Approved Connected Sites relationships for this Partner, in both directions. Empty when this Partner has no connections. Read-only.
* `id` / `Id`  (Nullable<Int64>): The unique ID of the Partner.
* `ai_assistant_personality_id` / `AiAssistantPersonalityId`  (Nullable<Int64>): AI Assistant Personality ID assigned to this Partner, if any. Users in the Partner inherit it unless a direct per-user assignment overrides it.
* `workspace_id` / `WorkspaceId`  (Nullable<Int64>): ID of the Workspace associated with this Partner.
* `name` / `Name`  (string): The name of the Partner.
* `notes` / `Notes`  (string): Notes about this Partner.
* `partner_admin_ids` / `PartnerAdminIds`  (Nullable<Int64>[]): Array of User IDs that are Partner Admins for this Partner.
* `partner_channel_template_id` / `PartnerChannelTemplateId`  (Nullable<Int64>): First assigned Partner Channel Template ID, for compatibility. Use partner_channel_template_ids for all assignments. Writing this field replaces all assignments with this one Template; null removes all assignments. The list takes precedence when both fields are provided.
* `partner_channel_template_ids` / `PartnerChannelTemplateIds`  (Nullable<Int64>[]): IDs of Partner Channel Templates assigned to this Partner, in the same Site and Workspace. Providing this replaces all assignments; an empty array removes all assignments. Each Template maintains its own Channel. Unassigned Channels remain in place as manually managed Channels.
* `partnership_role` / `PartnershipRole`  (string): This site's role for this Partner in Connected Sites relationships. `host` is a Partner this site configured. `guest` is a Partner created by approving another site's connection request; it has no root folder and cannot hold users, permissions, or Partner Channels, or host a connection. `host_and_guest` is a configured Partner that is also the guest side of a connection. Promote a `guest` Partner by setting this to `host_and_guest` together with a `root_folder`.
* `responsible_group_id` / `ResponsibleGroupId`  (Nullable<Int64>): ID of the Group responsible for this Partner.
* `responsible_user_id` / `ResponsibleUserId`  (Nullable<Int64>): ID of the User responsible for this Partner.
* `root_folder` / `RootFolder`  (string): The root folder path for this Partner.
* `show_partner_channel_home_page` / `ShowPartnerChannelHomePage`  (bool): Show Partner users a simplified home page built from this Partner's Channels.
* `tags` / `Tags`  (string): Comma-separated list of Tags for this Partner. Tags are used for other features, such as UserLifecycleRules, which can target specific tags.  Tags must only contain lowercase letters, numbers, and hyphens.
* `user_ids` / `UserIds`  (Nullable<Int64>[]): Array of User IDs that belong to this Partner.


---

## List Partners

```
FilesList<Partner> Partner.List(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials:

```
FilesList<Partner> client.Partners.List(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

### Parameters

* `cursor` (string): Used for pagination.  When a list request has more records available, cursors are provided in the response headers `X-Files-Cursor-Next` and `X-Files-Cursor-Prev`.  Send one of those cursor value here to resume an existing list from the next available record.  Note: many of our SDKs have iterator methods that will automatically handle cursor-based pagination.
* `per_page` (Nullable<Int64>): Number of records to show per page.  (Max: 10000, 1,000 or less is recommended).
* `sort_by` (object): If set, sort records by the specified field in either `asc` or `desc` direction. Valid fields are `workspace_id` and `name`.
* `filter` (object): If set, return records where the specified field is equal to the supplied value. Valid fields are `workspace_id`.


---

## Show Partner

```
Task<Partner> Partner.Find(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task<Partner> client.Partners.FindAsync(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `id` (Nullable<Int64>): Required - Partner ID.


---

## Create Partner

```
Task<Partner> Partner.Create(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task<Partner> client.Partners.CreateAsync(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `ai_assistant_personality_id` (Nullable<Int64>): AI Assistant Personality ID assigned to this Partner, if any. Users in the Partner inherit it unless a direct per-user assignment overrides it.
* `allowed_ips` (string): A list of allowed IPs for this Partner. Newline delimited. Partner User IP access is allowed when the IP matches the Partner, User, or Site allowed IP lists.
* `allow_bypassing_2fa_policies` (bool): Allow Partner Admins to change Two-Factor Authentication requirements for Partner Users.
* `allow_credential_changes` (bool): Allow Partner Admins to change usernames and email addresses, and change or reset credentials, for users belonging to this Partner.
* `allow_providing_gpg_keys` (bool): Allow Partner Admins to provide GPG keys.
* `allow_user_creation` (bool): Allow Partner Admins to create users.
* `cc_emails_to_responsible_party` (bool): When `true`, the responsible User or Group receives eligible email copies for Partner Users without their own Responsible Party. Welcome emails trigger a separate onboarding notice. Password recovery links, email verification codes, and signed export links go only to the primary email address.
* `notes` (string): Notes about this Partner.
* `partner_channel_template_id` (Nullable<Int64>): First assigned Partner Channel Template ID, for compatibility. Use partner_channel_template_ids for all assignments. Writing this field replaces all assignments with this one Template; null removes all assignments. The list takes precedence when both fields are provided.
* `partner_channel_template_ids` (Nullable<Int64>[]): IDs of Partner Channel Templates assigned to this Partner, in the same Site and Workspace. Providing this replaces all assignments; an empty array removes all assignments. Each Template maintains its own Channel. Unassigned Channels remain in place as manually managed Channels.
* `responsible_group_id` (Nullable<Int64>): ID of the Group responsible for this Partner.
* `responsible_user_id` (Nullable<Int64>): ID of the User responsible for this Partner.
* `show_partner_channel_home_page` (bool): Show Partner users a simplified home page built from this Partner's Channels.
* `tags` (string): Comma-separated list of Tags for this Partner. Tags are used for other features, such as UserLifecycleRules, which can target specific tags.  Tags must only contain lowercase letters, numbers, and hyphens.
* `name` (string): Required - The name of the Partner.
* `root_folder` (string): Required - The root folder path for this Partner.
* `workspace_id` (Nullable<Int64>): ID of the Workspace associated with this Partner.


---

## Update Partner

```
Task<Partner> Partner.Update(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task<Partner> client.Partners.UpdateAsync(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `id` (Nullable<Int64>): Required - Partner ID.
* `ai_assistant_personality_id` (Nullable<Int64>): AI Assistant Personality ID assigned to this Partner, if any. Users in the Partner inherit it unless a direct per-user assignment overrides it.
* `allowed_ips` (string): A list of allowed IPs for this Partner. Newline delimited. Partner User IP access is allowed when the IP matches the Partner, User, or Site allowed IP lists.
* `allow_bypassing_2fa_policies` (bool): Allow Partner Admins to change Two-Factor Authentication requirements for Partner Users.
* `allow_credential_changes` (bool): Allow Partner Admins to change usernames and email addresses, and change or reset credentials, for users belonging to this Partner.
* `allow_providing_gpg_keys` (bool): Allow Partner Admins to provide GPG keys.
* `allow_user_creation` (bool): Allow Partner Admins to create users.
* `cc_emails_to_responsible_party` (bool): When `true`, the responsible User or Group receives eligible email copies for Partner Users without their own Responsible Party. Welcome emails trigger a separate onboarding notice. Password recovery links, email verification codes, and signed export links go only to the primary email address.
* `notes` (string): Notes about this Partner.
* `partner_channel_template_id` (Nullable<Int64>): First assigned Partner Channel Template ID, for compatibility. Use partner_channel_template_ids for all assignments. Writing this field replaces all assignments with this one Template; null removes all assignments. The list takes precedence when both fields are provided.
* `partner_channel_template_ids` (Nullable<Int64>[]): IDs of Partner Channel Templates assigned to this Partner, in the same Site and Workspace. Providing this replaces all assignments; an empty array removes all assignments. Each Template maintains its own Channel. Unassigned Channels remain in place as manually managed Channels.
* `responsible_group_id` (Nullable<Int64>): ID of the Group responsible for this Partner.
* `responsible_user_id` (Nullable<Int64>): ID of the User responsible for this Partner.
* `show_partner_channel_home_page` (bool): Show Partner users a simplified home page built from this Partner's Channels.
* `tags` (string): Comma-separated list of Tags for this Partner. Tags are used for other features, such as UserLifecycleRules, which can target specific tags.  Tags must only contain lowercase letters, numbers, and hyphens.
* `name` (string): The name of the Partner.
* `partnership_role` (string): This site's role for this Partner in Connected Sites relationships. `host` is a Partner this site configured. `guest` is a Partner created by approving another site's connection request; it has no root folder and cannot hold users, permissions, or Partner Channels, or host a connection. `host_and_guest` is a configured Partner that is also the guest side of a connection. Promote a `guest` Partner by setting this to `host_and_guest` together with a `root_folder`.
* `root_folder` (string): The root folder path for this Partner.


---

## Delete Partner

```
Task Partner.Delete(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task client.Partners.DeleteAsync(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `id` (Nullable<Int64>): Required - Partner ID.


---

## Update Partner

```
var partner = await Partner.Find(1L);

var parameters = new Dictionary<string, object>();

parameters.Add("ai_assistant_personality_id", 1L);
parameters.Add("allowed_ips", "10.0.0.0/8\n127.0.0.1");
parameters.Add("allow_bypassing_2fa_policies", false);
parameters.Add("allow_credential_changes", false);
parameters.Add("allow_providing_gpg_keys", false);
parameters.Add("allow_user_creation", false);
parameters.Add("cc_emails_to_responsible_party", false);
parameters.Add("notes", "This is a note about the partner.");
parameters.Add("partner_channel_template_id", 1L);
parameters.Add("partner_channel_template_ids", new Nullable<Int64>[] { 1, 2 });
parameters.Add("responsible_group_id", 1L);
parameters.Add("responsible_user_id", 1L);
parameters.Add("show_partner_channel_home_page", false);
parameters.Add("tags", "example");
parameters.Add("name", "Acme Corp");
parameters.Add("partnership_role", "host");
parameters.Add("root_folder", "/AcmeCorp");

await partner.Update(parameters);
```

`UpdateAsync(parameters, cancellationToken)` does the same and can be cancelled. The object sends it with the client it came from.
When it succeeds, the object takes the attributes Files.com returns. The `Partner` it returns is a separate object with those attributes.

### Parameters

* `id` (Nullable<Int64>): Required - Partner ID.
* `ai_assistant_personality_id` (Nullable<Int64>): AI Assistant Personality ID assigned to this Partner, if any. Users in the Partner inherit it unless a direct per-user assignment overrides it.
* `allowed_ips` (string): A list of allowed IPs for this Partner. Newline delimited. Partner User IP access is allowed when the IP matches the Partner, User, or Site allowed IP lists.
* `allow_bypassing_2fa_policies` (bool): Allow Partner Admins to change Two-Factor Authentication requirements for Partner Users.
* `allow_credential_changes` (bool): Allow Partner Admins to change usernames and email addresses, and change or reset credentials, for users belonging to this Partner.
* `allow_providing_gpg_keys` (bool): Allow Partner Admins to provide GPG keys.
* `allow_user_creation` (bool): Allow Partner Admins to create users.
* `cc_emails_to_responsible_party` (bool): When `true`, the responsible User or Group receives eligible email copies for Partner Users without their own Responsible Party. Welcome emails trigger a separate onboarding notice. Password recovery links, email verification codes, and signed export links go only to the primary email address.
* `notes` (string): Notes about this Partner.
* `partner_channel_template_id` (Nullable<Int64>): First assigned Partner Channel Template ID, for compatibility. Use partner_channel_template_ids for all assignments. Writing this field replaces all assignments with this one Template; null removes all assignments. The list takes precedence when both fields are provided.
* `partner_channel_template_ids` (Nullable<Int64>[]): IDs of Partner Channel Templates assigned to this Partner, in the same Site and Workspace. Providing this replaces all assignments; an empty array removes all assignments. Each Template maintains its own Channel. Unassigned Channels remain in place as manually managed Channels.
* `responsible_group_id` (Nullable<Int64>): ID of the Group responsible for this Partner.
* `responsible_user_id` (Nullable<Int64>): ID of the User responsible for this Partner.
* `show_partner_channel_home_page` (bool): Show Partner users a simplified home page built from this Partner's Channels.
* `tags` (string): Comma-separated list of Tags for this Partner. Tags are used for other features, such as UserLifecycleRules, which can target specific tags.  Tags must only contain lowercase letters, numbers, and hyphens.
* `name` (string): The name of the Partner.
* `partnership_role` (string): This site's role for this Partner in Connected Sites relationships. `host` is a Partner this site configured. `guest` is a Partner created by approving another site's connection request; it has no root folder and cannot hold users, permissions, or Partner Channels, or host a connection. `host_and_guest` is a configured Partner that is also the guest side of a connection. Promote a `guest` Partner by setting this to `host_and_guest` together with a `root_folder`.
* `root_folder` (string): The root folder path for this Partner.


---

## Delete Partner

```
var partner = await Partner.Find(1L);

var parameters = new Dictionary<string, object>();

await partner.Delete(parameters);
```

`DeleteAsync(parameters, cancellationToken)` does the same and can be cancelled. The object sends it with the client it came from.

### Parameters

* `id` (Nullable<Int64>): Required - Partner ID.


---

## Save

```
await partner.SaveAsync(cancellationToken);
```

Creates the object on Files.com, or updates it if it has an ID. It sends the attributes set on the object, in its constructor or with its properties, or changed in place, such as an element of an array, since it was made or last came from Files.com, and only those the operation takes, each in the form its parameter takes. When it succeeds, the object takes the attributes Files.com returns. `Save()` does the same without a cancellation token.
