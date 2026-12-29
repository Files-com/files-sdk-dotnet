# FilesCom.Models.SsoStrategy

## Example SsoStrategy Object

```
{
  "protocol": "oauth2",
  "provider": "okta",
  "label": "My Corporate SSO Provider",
  "logo_url": "https://mysite.files.com/.../logo.png",
  "id": 1,
  "enabled": true,
  "user_count": 1,
  "saml_provider_cert_fingerprint": "example",
  "saml_provider_issuer_url": "example",
  "saml_provider_metadata_content": "example",
  "saml_provider_metadata_url": "example",
  "saml_provider_slo_target_url": "example",
  "saml_provider_sso_target_url": "example",
  "scim_authentication_method": "example",
  "scim_username": "example",
  "scim_oauth_access_token": "example",
  "scim_oauth_access_token_expires_at": "example",
  "subdomain": "",
  "provision_users": false,
  "provision_groups": false,
  "deprovision_users": false,
  "deprovision_groups": false,
  "deprovision_behavior": "disable",
  "provision_group_default": "Employees",
  "provision_group_exclusion": "Employees",
  "provision_group_inclusion": "Employees",
  "provision_group_required": "example",
  "provision_email_signup_groups": "Employees",
  "provision_readonly_site_admin_groups": "Employees",
  "provision_site_admin_groups": "Employees",
  "provision_group_admin_groups": "Employees",
  "provision_attachments_permission": true,
  "provision_dav_permission": true,
  "provision_ftp_permission": true,
  "provision_sftp_permission": true,
  "provision_time_zone": "Eastern Time (US & Canada)",
  "provision_company": "ACME Corp.",
  "provision_require_2fa": "always_require",
  "provision_filesystem_layout": "integration_centric",
  "provider_identifier": "",
  "ldap_base_dn": "example",
  "ldap_domain": "mysite.com",
  "display_on_login_page": true,
  "public_sso_domain": "partner.example.com",
  "ldap_host": "ldap.site.com",
  "ldap_host_2": "ldap2.site.com",
  "ldap_host_3": "ldap3.site.com",
  "ldap_port": 1,
  "ldap_provisioning_enabled": true,
  "ldap_secure": true,
  "ldap_server_certificate": "require_match",
  "ldap_type": "active_directory",
  "ldap_username": "[ldap username]",
  "ldap_username_field": "sAMAccountName"
}
```

* `protocol` / `Protocol`  (string): SSO Protocol
* `provider` / `Provider`  (string): Provider name
* `label` / `Label`  (string): Custom label for the SSO provider on the login page.
* `logo_url` / `LogoUrl`  (string): URL holding a custom logo for the SSO provider on the login page.
* `id` / `Id`  (Nullable<Int64>): ID
* `enabled` / `Enabled`  (bool): Is strategy enabled?  This may become automatically set to `false` after a high number and duration of failures.
* `user_count` / `UserCount`  (Nullable<Int64>): Count of users with this SSO Strategy
* `saml_provider_cert_fingerprint` / `SamlProviderCertFingerprint`  (string): Identity provider sha256 cert fingerprint if saml_provider_metadata_url is not available.
* `saml_provider_issuer_url` / `SamlProviderIssuerUrl`  (string): Identity provider issuer url
* `saml_provider_metadata_content` / `SamlProviderMetadataContent`  (string): Custom identity provider metadata
* `saml_provider_metadata_url` / `SamlProviderMetadataUrl`  (string): Metadata URL for the SAML identity provider
* `saml_provider_slo_target_url` / `SamlProviderSloTargetUrl`  (string): Identity provider SLO endpoint
* `saml_provider_sso_target_url` / `SamlProviderSsoTargetUrl`  (string): Identity provider SSO endpoint if saml_provider_metadata_url is not available.
* `scim_authentication_method` / `ScimAuthenticationMethod`  (string): SCIM authentication type.
* `scim_username` / `ScimUsername`  (string): SCIM username.
* `scim_oauth_access_token` / `ScimOauthAccessToken`  (string): SCIM OAuth Access Token. Only returned when the token is first issued or reset.
* `scim_oauth_access_token_expires_at` / `ScimOauthAccessTokenExpiresAt`  (string): SCIM OAuth Access Token Expiration Time.
* `subdomain` / `Subdomain`  (string): Subdomain or domain name for your auth provider.   Example: `https://[subdomain].okta.com/`
* `provision_users` / `ProvisionUsers`  (bool): Auto-provision users?
* `provision_groups` / `ProvisionGroups`  (bool): Auto-provision group membership based on group memberships on the SSO side?
* `deprovision_users` / `DeprovisionUsers`  (bool): Auto-deprovision users?
* `deprovision_groups` / `DeprovisionGroups`  (bool): Auto-deprovision group membership based on group memberships on the SSO side?
* `deprovision_behavior` / `DeprovisionBehavior`  (string): Method used for deprovisioning users.
* `provision_group_default` / `ProvisionGroupDefault`  (string): Comma-separated list of group names for groups to automatically add all auto-provisioned users to.
* `provision_group_exclusion` / `ProvisionGroupExclusion`  (string): Comma-separated list of group names for groups (with optional wildcards) that will be excluded from auto-provisioning.
* `provision_group_inclusion` / `ProvisionGroupInclusion`  (string): Comma-separated list of group names for groups (with optional wildcards) that will be auto-provisioned.
* `provision_group_required` / `ProvisionGroupRequired`  (string): Comma or newline separated list of group names (with optional wildcards) to require membership for user provisioning.
* `provision_email_signup_groups` / `ProvisionEmailSignupGroups`  (string): Comma-separated list of group names whose members sign in with email_signup authentication instead of SSO. Applies when a directory sync adds a user to a listed group, or first includes a member who was added another way; adding a member any other way does not itself change how they sign in. A user who is no longer in any listed group returns to SSO.
* `provision_readonly_site_admin_groups` / `ProvisionReadonlySiteAdminGroups`  (string): Comma-separated list of group names used to grant or remove Read-Only Site Admin access for users on this SSO provider. A directory sync that adds a user to a listed group, or first includes a member who was added another way, grants this access. When this list is nonempty, a directory sync that changes a user's groups and leaves them in no listed group removes it, including access granted manually. Directory syncs include SCIM requests from any provider on the site, LDAP syncs, and sign-ins that set the user's groups from the identity provider. Membership changes made any other way, including through the web app, API, SDKs, or CLI, do not affect administrator access.
* `provision_site_admin_groups` / `ProvisionSiteAdminGroups`  (string): Comma-separated list of group names used to grant or remove Site Admin access for users on this SSO provider. A directory sync that adds a user to a listed group, or first includes a member who was added another way, grants this access. When this list is nonempty, a directory sync that changes a user's groups and leaves them in no listed group removes it, including access granted manually. Directory syncs include SCIM requests from any provider on the site, LDAP syncs, and sign-ins that set the user's groups from the identity provider. Membership changes made any other way, including through the web app, API, SDKs, or CLI, do not affect administrator access.
* `provision_group_admin_groups` / `ProvisionGroupAdminGroups`  (string): Comma-separated list of group names whose members become Group Admins of that group when a directory sync adds them, or first includes them after they were added another way.
* `provision_attachments_permission` / `ProvisionAttachmentsPermission`  (bool): 
* `provision_dav_permission` / `ProvisionDavPermission`  (bool): Auto-provisioned users get WebDAV permission?
* `provision_ftp_permission` / `ProvisionFtpPermission`  (bool): Auto-provisioned users get FTP permission?
* `provision_sftp_permission` / `ProvisionSftpPermission`  (bool): Auto-provisioned users get SFTP permission?
* `provision_time_zone` / `ProvisionTimeZone`  (string): Default time zone for auto provisioned users.
* `provision_company` / `ProvisionCompany`  (string): Default company for auto provisioned users.
* `provision_require_2fa` / `ProvisionRequire2fa`  (string): 2FA required setting for auto provisioned users. `use_system_setting` uses the site-wide setting, including SSO exemptions. `always_require` and `never_require` override the site-wide setting when user-level overrides are allowed.
* `provision_filesystem_layout` / `ProvisionFilesystemLayout`  (string): File System layout to use for auto provisioned users.
* `provider_identifier` / `ProviderIdentifier`  (string): URL-friendly, unique identifier for Azure SAML configuration
* `ldap_base_dn` / `LdapBaseDn`  (string): Base DN for looking up users in LDAP server
* `ldap_domain` / `LdapDomain`  (string): Domain name that will be appended to LDAP usernames
* `display_on_login_page` / `DisplayOnLoginPage`  (bool): Should this strategy be displayed on the login page?
* `public_sso_domain` / `PublicSsoDomain`  (string): Username domain that can publicly discover this SSO provider on this site. Set to null to turn off discovery.
* `ldap_host` / `LdapHost`  (string): LDAP host. Changing this to a new host clears the saved LDAP password unless ldap_password is provided with the change.
* `ldap_host_2` / `LdapHost2`  (string): LDAP backup host. Changing this to a new host clears the saved LDAP password unless ldap_password is provided with the change.
* `ldap_host_3` / `LdapHost3`  (string): LDAP backup host. Changing this to a new host clears the saved LDAP password unless ldap_password is provided with the change.
* `ldap_port` / `LdapPort`  (Nullable<Int64>): LDAP port. Changing this clears the saved LDAP password unless ldap_password is provided with the change.
* `ldap_provisioning_enabled` / `LdapProvisioningEnabled`  (bool): Use LDAP server settings for scheduled provisioning while using this SSO provider for authentication?
* `ldap_secure` / `LdapSecure`  (bool): Use secure LDAP?
* `ldap_server_certificate` / `LdapServerCertificate`  (string): How to validate the LDAP server certificate. `require_match` validates the certificate chain and hostname; `allow_any` disables certificate validation.
* `ldap_type` / `LdapType`  (string): LDAP server type
* `ldap_username` / `LdapUsername`  (string): Username for signing in to LDAP server.
* `ldap_username_field` / `LdapUsernameField`  (string): LDAP username field


---

## List SSO Strategies

```
FilesList<SsoStrategy> SsoStrategy.List(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials:

```
FilesList<SsoStrategy> client.SsoStrategies.List(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

### Parameters

* `cursor` (string): Used for pagination.  When a list request has more records available, cursors are provided in the response headers `X-Files-Cursor-Next` and `X-Files-Cursor-Prev`.  Send one of those cursor value here to resume an existing list from the next available record.  Note: many of our SDKs have iterator methods that will automatically handle cursor-based pagination.
* `per_page` (Nullable<Int64>): Number of records to show per page.  (Max: 10000, 1,000 or less is recommended).
* `sort_by` (object): If set, sort records by the specified field in either `asc` or `desc` direction. Valid fields are .


---

## Show SSO Strategy

```
Task<SsoStrategy> SsoStrategy.Find(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task<SsoStrategy> client.SsoStrategies.FindAsync(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `id` (Nullable<Int64>): Required - Sso Strategy ID.


---

## Synchronize provisioning data with the SSO remote server

```
Task SsoStrategy.Sync(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task client.SsoStrategies.SyncAsync(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `id` (Nullable<Int64>): Required - Sso Strategy ID.


---

## Synchronize provisioning data with the SSO remote server

```
var ssoStrategy = await SsoStrategy.Find(1L);

var parameters = new Dictionary<string, object>();

await ssoStrategy.Sync(parameters);
```

`SyncAsync(parameters, cancellationToken)` does the same and can be cancelled. The object sends it with the client it came from.

### Parameters

* `id` (Nullable<Int64>): Required - Sso Strategy ID.
