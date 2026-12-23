# FilesCom.Models.Site

## Example Site Object

```
{
  "id": 1,
  "name": "My Site",
  "additional_text_file_types": [
    "example"
  ],
  "ai_feature_availability": {
    "in_app_ai_assistant": {
      "site_admins": true,
      "workspace_admins": true,
      "folder_admins": true,
      "all_users": false,
      "selected_group_members": false
    }
  },
  "allowed_2fa_method_sms": true,
  "allowed_2fa_method_totp": true,
  "allowed_2fa_method_webauthn": true,
  "allowed_2fa_method_yubi": true,
  "allowed_2fa_method_email": true,
  "allowed_2fa_method_static": true,
  "allowed_2fa_method_bypass_for_ftp_sftp_dav": true,
  "admin_user_id": 1,
  "admins_bypass_locked_subfolders": false,
  "allow_bundle_names": true,
  "allow_user_level_2fa_override": true,
  "allow_user_level_allowed_ip_override": true,
  "allow_user_level_ftp_tls_session_reuse_override": true,
  "allow_user_level_ssl_override": true,
  "allowed_countries": "US,DE",
  "allowed_ips": "example",
  "enforce_parent_site_user_ip_restrictions": true,
  "always_mkdir_parents": false,
  "as2_message_retention_days": 1,
  "ask_about_overwrites": true,
  "bundle_activity_notifications": "never",
  "bundle_expiration": 1,
  "bundle_max_uses": 1,
  "bundle_not_found_message": "example",
  "bundle_password_required": true,
  "bundles_default_owned_by_primary_group": true,
  "bundle_recipient_blacklist_domains": [
    "example"
  ],
  "bundle_recipient_blacklist_free_email_domains": true,
  "bundle_registration_notifications": "never",
  "bundle_require_registration": true,
  "bundle_require_share_recipient": true,
  "bundle_send_one_time_password_to_recipient_at_registration": true,
  "bundle_require_note": true,
  "bundle_send_shared_receipts": true,
  "bundle_upload_receipt_notifications": "never",
  "bundle_watermark_attachment": {
    "name": "My logo",
    "uri": "https://mysite.files.com/.../my_image.png"
  },
  "bundle_watermark_value": {
    "gravity": "SouthWest",
    "max_height_or_width": 20,
    "transparency": 25
  },
  "calculate_file_checksums_crc32": true,
  "calculate_file_checksums_md5": true,
  "calculate_file_checksums_sha1": true,
  "calculate_file_checksums_sha256": true,
  "child_site_folder_admins_can_see_parent_site_directory": true,
  "workspace_folder_admins_can_see_default_workspace_directory": true,
  "uploads_via_email_authentication": true,
  "color2_left": "#0066a7",
  "color2_link": "#d34f5d",
  "color2_text": "#0066a7",
  "color2_top": "#000000",
  "color2_top_text": "#ffffff",
  "contact_name": "John Doe",
  "created_at": "2000-01-01T01:00:00Z",
  "currency": "USD",
  "custom_namespace": true,
  "dav_enabled": true,
  "dav_user_root_enabled": false,
  "days_to_retain_backups": 30,
  "document_edits_in_bundle_allowed": false,
  "default_time_zone": "Pacific Time (US & Canada)",
  "desktop_app": true,
  "desktop_app_session_ip_pinning": true,
  "desktop_app_session_lifetime": 1,
  "legacy_checksums_mode": true,
  "legacy_pairing_enabled": true,
  "last_pairing_at": "2000-01-01T01:00:00Z",
  "migrate_remote_server_sync_to_sync": true,
  "mcp_dcr_enabled": true,
  "mobile_app": true,
  "mobile_app_session_ip_pinning": true,
  "mobile_app_session_lifetime": 1,
  "disallowed_countries": "US,DE",
  "disable_all_ai_features": true,
  "disable_files_certificate_generation": true,
  "disable_notifications": true,
  "file_activity_events_enabled": true,
  "disable_password_reset": true,
  "domain": "my-custom-domain.com",
  "dangerously_use_custom_domain_for_transfer_urls": true,
  "domain_hsts_header": true,
  "domain_letsencrypt_chain": "example",
  "email": "john.doe@files.com",
  "exavault_api_available": true,
  "fedramp": true,
  "files_com_remote_server_enabled": true,
  "ftp_enabled": true,
  "reply_to_email": "jane.doe@files.com",
  "non_sso_groups_allowed": true,
  "non_sso_users_allowed": true,
  "folder_permissions_groups_only": true,
  "group_admins_can_add_users": true,
  "group_admins_can_manage_group_memberships": true,
  "group_admins_can_delete_users": true,
  "group_admins_can_enable_disable_users": true,
  "group_admins_can_modify_users": true,
  "group_admins_can_bypass_user_lifecycle_rules": true,
  "group_admins_can_reset_passwords": true,
  "group_admins_can_set_user_password": true,
  "hipaa": true,
  "icon128": {
    "name": "My logo",
    "uri": "https://mysite.files.com/.../my_image.png"
  },
  "icon16": {
    "name": "My logo",
    "uri": "https://mysite.files.com/.../my_image.png"
  },
  "icon32": {
    "name": "My logo",
    "uri": "https://mysite.files.com/.../my_image.png"
  },
  "icon48": {
    "name": "My logo",
    "uri": "https://mysite.files.com/.../my_image.png"
  },
  "immutable_files_set_at": "2000-01-01T01:00:00Z",
  "integration_centric_remote_server_admin_access": "example",
  "include_password_in_welcome_email": true,
  "language": "en",
  "login_help_text": "Login page help text.",
  "logo": {
    "name": "My logo",
    "uri": "https://mysite.files.com/.../my_image.png"
  },
  "login_page_background_image": {
    "name": "My logo",
    "uri": "https://mysite.files.com/.../my_image.png"
  },
  "max_prior_passwords": 1,
  "managed_site_settings": "example",
  "motd_text": "example",
  "motd_use_for_ftp": true,
  "motd_use_for_sftp": true,
  "next_billing_amount": "1.0",
  "next_billing_date": "Apr 20",
  "office_integration_available": true,
  "office_integration_type": "example",
  "oncehub_link": "https://go.oncehub.com/files",
  "opt_out_global": true,
  "overdue": true,
  "password_min_length": 1,
  "password_require_letter": true,
  "password_require_mixed": true,
  "password_require_number": true,
  "password_require_special": true,
  "password_require_unbreached": true,
  "password_requirements_apply_to_bundles": true,
  "password_validity_days": 1,
  "phone": "555-555-5555",
  "pin_all_remote_servers_to_site_region": true,
  "prevent_root_permissions_for_non_site_admins": true,
  "protocol_access_groups_only": false,
  "require_2fa": true,
  "restrict_root_folder_behaviors_to_site_admins": true,
  "root_folder_behaviors_apply_to_workspaces": true,
  "require_2fa_exempt_all_sso_users": true,
  "require_2fa_stop_time": "2000-01-01T01:00:00Z",
  "revoke_bundle_access_on_disable_or_delete": false,
  "require_2fa_user_type": "`site_admins`",
  "require_logout_from_bundles_and_inboxes": false,
  "session": {
    "id": "60525f92e859c4c3d74cb02fd176b1525901b525",
    "language": "en",
    "aws_signing_key": "example",
    "ai_assistant_personality_id": 1,
    "ai_assistant_personality_system_prompt": "example",
    "login_token": "@tok-randomcode",
    "login_token_domain": "https://mysite.files.com",
    "preferred_workspace_id": 1,
    "max_dir_listing_size": 1,
    "multiple_regions": true,
    "read_only": true,
    "root_path": "example",
    "home_path": "example",
    "sftp_insecure_ciphers": false,
    "site_id": 1,
    "ftp_tls_session_reuse_required": true,
    "ssl_required": true,
    "timeout_at": "2000-01-01T01:00:00Z",
    "cache_authentication": true,
    "trusted": true,
    "two_factor_setup_needed": false,
    "allowed_2fa_method_sms": true,
    "allowed_2fa_method_totp": true,
    "allowed_2fa_method_webauthn": true,
    "allowed_2fa_method_yubi": true,
    "calculate_file_checksums_crc32": true,
    "calculate_file_checksums_md5": true,
    "calculate_file_checksums_sha1": true,
    "calculate_file_checksums_sha256": true,
    "legacy_checksums_mode": true,
    "finalize_partial_uploads": true,
    "use_provided_modified_at": true,
    "windows_mode_ftp": false,
    "user_belongs_to_parent_site": false,
    "impersonator_user_id": 1
  },
  "s3_compatible_endpoint_enabled": true,
  "sftp_enabled": true,
  "sftp_finalize_partial_uploads": true,
  "sftp_host_key_type": "default",
  "active_sftp_host_key_id": 1,
  "active_sftp_host_key_ids": [
    1
  ],
  "sftp_insecure_ciphers": false,
  "sftp_insecure_diffie_hellman": false,
  "sftp_user_root_enabled": false,
  "sharing_enabled": true,
  "show_user_notifications_log_in_link": true,
  "show_request_access_link": true,
  "site_footer": "example",
  "site_header": "example",
  "site_public_footer": "example",
  "site_public_header": "example",
  "smtp_address": "smtp.my-mail-server.com",
  "smtp_authentication": "plain",
  "smtp_from": "me@my-mail-server.com",
  "smtp_port": 25,
  "smtp_ssl": "require",
  "smtp_username": "mail",
  "session_expiry_minutes": 360,
  "snapshot_sharing_enabled": true,
  "ftp_tls_session_reuse_required": true,
  "ssl_required": true,
  "subdomain": "mysite",
  "switch_to_plan_date": "2000-01-01T01:00:00Z",
  "trial_days_left": 1,
  "trial_until": "2000-01-01T01:00:00Z",
  "use_dedicated_ips_for_smtp": true,
  "use_provided_modified_at": true,
  "user": {
    "id": 1,
    "username": "user",
    "admin_group_ids": [
      1
    ],
    "allowed_ips": "10.0.0.0/8\n127.0.0.1",
    "attachments_permission": true,
    "api_keys_count": 1,
    "authenticate_until": "2000-01-01T01:00:00Z",
    "authentication_method": "password",
    "avatar_url": "example",
    "billable": true,
    "billing_permission": false,
    "bypass_site_allowed_ips": false,
    "bypass_user_lifecycle_rules": false,
    "created_at": "2000-01-01T01:00:00Z",
    "dav_permission": true,
    "disabled": true,
    "disabled_expired_or_inactive": true,
    "ai_assistant_personality_id": 1,
    "desktop_configuration_profile_id": 1,
    "integration_centric_profile_id": 1,
    "email": "john.doe@files.com",
    "filesystem_layout": "site_root",
    "first_login_at": "2000-01-01T01:00:00Z",
    "ftp_permission": true,
    "group_ids": "example",
    "header_text": "User-specific message.",
    "language": "en",
    "last_login_at": "2000-01-01T01:00:00Z",
    "last_web_login_at": "2000-01-01T01:00:00Z",
    "last_ftp_login_at": "2000-01-01T01:00:00Z",
    "last_sftp_login_at": "2000-01-01T01:00:00Z",
    "last_dav_login_at": "2000-01-01T01:00:00Z",
    "last_desktop_login_at": "2000-01-01T01:00:00Z",
    "last_restapi_login_at": "2000-01-01T01:00:00Z",
    "last_api_use_at": "2000-01-01T01:00:00Z",
    "last_active_at": "2000-01-01T01:00:00Z",
    "last_protocol_cipher": "example",
    "lockout_expires": "2000-01-01T01:00:00Z",
    "name": "John Doe",
    "company": "ACME Corp.",
    "notes": "Internal notes on this user.",
    "notification_daily_send_time": 18,
    "office_integration_enabled": true,
    "partner_admin": true,
    "partner_id": 1,
    "partner_name": "example",
    "password_set_at": "2000-01-01T01:00:00Z",
    "password_validity_days": 1,
    "primary_group_id": 1,
    "public_keys_count": 1,
    "receive_admin_alerts": true,
    "notify_on_all_site_warnings": true,
    "notify_on_all_sso_failures": true,
    "notify_on_all_user_security_events": true,
    "notify_on_all_pending_work_failures": true,
    "notify_on_all_siem_http_destination_failures": true,
    "notify_on_all_sync_failures": true,
    "notify_on_all_automation_failures": true,
    "notify_on_all_expectation_failures": true,
    "require_2fa": "always_require",
    "require_login_by": "2000-01-01T01:00:00Z",
    "active_2fa": true,
    "require_password_change": true,
    "password_expired": true,
    "responsible_group_id": 1,
    "responsible_user_id": 1,
    "readonly_site_admin": true,
    "restapi_permission": true,
    "s3_compatible_endpoint_permission": true,
    "self_managed": true,
    "sftp_permission": true,
    "site_admin": true,
    "workspace_admin": true,
    "site_id": 1,
    "workspace_id": 1,
    "preferred_workspace_id": 1,
    "skip_welcome_screen": true,
    "ftp_tls_session_reuse_required": "use_system_setting",
    "ssl_required": "always_require",
    "sso_strategy_id": 1,
    "externally_managed": true,
    "tags": "example",
    "time_zone": "Pacific Time (US & Canada)",
    "type_of_2fa": "yubi",
    "type_of_2fa_for_display": "yubi",
    "updated_at": "2000-01-01T01:00:00Z",
    "user_root": "example",
    "user_home": "example",
    "days_remaining_until_password_expire": 1,
    "password_expire_at": "2000-01-01T01:00:00Z",
    "has_reassignable_associations": true
  },
  "user_lockout": true,
  "user_lockout_lock_period": 1,
  "user_lockout_tries": 1,
  "user_lockout_within": 6,
  "user_requests_enabled": true,
  "user_requests_notify_admins": true,
  "users_can_create_api_keys": true,
  "users_can_create_ssh_keys": true,
  "username_display": "username_only",
  "welcome_custom_text": "Welcome to my site!",
  "email_footer_custom_text": "Copyright © %Y MyCompany Inc.",
  "welcome_email_cc": "example",
  "welcome_email_subject": "example",
  "welcome_email_enabled": true,
  "welcome_screen": "user_controlled",
  "windows_mode_ftp": true
}
```

* `id` / `Id`  (Nullable<Int64>): Site Id
* `name` / `Name`  (string): Site name
* `additional_text_file_types` / `AdditionalTextFileTypes`  (string[]): Additional extensions that are considered text files
* `ai_feature_availability` / `AiFeatureAvailability`  (object): Availability settings for AI features. Each feature requires the site_admins, workspace_admins, folder_admins, and all_users keys. Optional selected_group_members defaults to false; when true, members of at least one group in group_ids get access regardless of the other options. All availability options are additive: any enabled option matching the user grants access. Optional group_ids is an array of integer IDs of active groups on this site, from any workspace. Omitted or empty group_ids grants no access through selected_group_members and does not affect other options. Disabling all AI features overrides these settings.
* `allowed_2fa_method_sms` / `Allowed2faMethodSms`  (bool): Is SMS two factor authentication allowed?
* `allowed_2fa_method_totp` / `Allowed2faMethodTotp`  (bool): Is TOTP two factor authentication allowed?
* `allowed_2fa_method_webauthn` / `Allowed2faMethodWebauthn`  (bool): Is WebAuthn two factor authentication allowed?
* `allowed_2fa_method_yubi` / `Allowed2faMethodYubi`  (bool): Is yubikey two factor authentication allowed?
* `allowed_2fa_method_email` / `Allowed2faMethodEmail`  (bool): Is OTP via email two factor authentication allowed?
* `allowed_2fa_method_static` / `Allowed2faMethodStatic`  (bool): Is OTP via static codes for two factor authentication allowed?
* `allowed_2fa_method_bypass_for_ftp_sftp_dav` / `Allowed2faMethodBypassForFtpSftpDav`  (bool): Are users allowed to configure their two factor authentication to be bypassed for FTP/SFTP/WebDAV?
* `admin_user_id` / `AdminUserId`  (Nullable<Int64>): User ID for the main site administrator
* `admins_bypass_locked_subfolders` / `AdminsBypassLockedSubfolders`  (bool): Allow admins to bypass the locked subfolders setting.
* `allow_bundle_names` / `AllowBundleNames`  (bool): Are manual Bundle names allowed?
* `allow_user_level_2fa_override` / `AllowUserLevel2faOverride`  (bool): Allow the site-wide two-factor authentication requirement to be overriden on a per-user-basis?
* `allow_user_level_allowed_ip_override` / `AllowUserLevelAllowedIpOverride`  (bool): Allow the site-wide allowed IP restriction to be overriden on a per-user-basis?
* `allow_user_level_ftp_tls_session_reuse_override` / `AllowUserLevelFtpTlsSessionReuseOverride`  (bool): Allow per-user overrides of the FTP TLS session reuse requirement?
* `allow_user_level_ssl_override` / `AllowUserLevelSslOverride`  (bool): Allow the site-wide FTP SSL requirement to be overriden on a per-user-basis?
* `allowed_countries` / `AllowedCountries`  (string): Comma separated list of allowed Country codes
* `allowed_ips` / `AllowedIps`  (string): List of allowed IP addresses
* `enforce_parent_site_user_ip_restrictions` / `EnforceParentSiteUserIpRestrictions`  (bool): Require Parent Site users entering this Child Site to match its allowed IP addresses in addition to their existing IP restrictions. Applies to all Workspaces. Defaults to false.
* `always_mkdir_parents` / `AlwaysMkdirParents`  (bool): Create parent directories if they do not exist during uploads?  This is primarily used to work around broken upload clients that assume servers will perform this step.
* `as2_message_retention_days` / `As2MessageRetentionDays`  (Nullable<Int64>): Number of days to retain AS2 messages (incoming and outgoing).
* `ask_about_overwrites` / `AskAboutOverwrites`  (bool): If false, rename conflicting files instead of asking for overwrite confirmation.  Only applies to web interface.
* `bundle_activity_notifications` / `BundleActivityNotifications`  (string): Do Bundle owners receive activity notifications?
* `bundle_expiration` / `BundleExpiration`  (Nullable<Int64>): Site-wide Bundle expiration in days
* `bundle_max_uses` / `BundleMaxUses`  (Nullable<Int64>): Maximum visitors per Share Link on this Site. Applies immediately to existing Share Links and across all Workspaces. Null disables the Site-wide cap.
* `bundle_not_found_message` / `BundleNotFoundMessage`  (string): Custom error message to show when bundle is not found.
* `bundle_password_required` / `BundlePasswordRequired`  (bool): Do Bundles require password protection?
* `bundles_default_owned_by_primary_group` / `BundlesDefaultOwnedByPrimaryGroup`  (bool): If true, new Share Links created by a user with a primary group will default to that group as owner.
* `bundle_recipient_blacklist_domains` / `BundleRecipientBlacklistDomains`  (string[]): List of email domains to disallow when entering a Bundle/Inbox recipients
* `bundle_recipient_blacklist_free_email_domains` / `BundleRecipientBlacklistFreeEmailDomains`  (bool): Disallow free email domains for Bundle/Inbox recipients?
* `bundle_registration_notifications` / `BundleRegistrationNotifications`  (string): Do Bundle owners receive registration notification?
* `bundle_require_registration` / `BundleRequireRegistration`  (bool): Do Bundles require registration?
* `bundle_require_share_recipient` / `BundleRequireShareRecipient`  (bool): Do Bundles require recipients for sharing?
* `bundle_send_one_time_password_to_recipient_at_registration` / `BundleSendOneTimePasswordToRecipientAtRegistration`  (bool): If true, new Share Links must send a one-time password to the recipient when they register. Requires bundle_require_share_recipient and cannot be enabled with bundle_password_required.
* `bundle_require_note` / `BundleRequireNote`  (bool): Do Bundles require internal notes?
* `bundle_send_shared_receipts` / `BundleSendSharedReceipts`  (bool): Do Bundle creators receive receipts of invitations?
* `bundle_upload_receipt_notifications` / `BundleUploadReceiptNotifications`  (string): Do Bundle uploaders receive upload confirmation notifications?
* `bundle_watermark_attachment` / `BundleWatermarkAttachment`  (Image): Preview watermark image applied to all bundle items.
* `bundle_watermark_value` / `BundleWatermarkValue`  (object): Preview watermark settings applied to all bundle items. Uses the same keys as Behavior.value
* `calculate_file_checksums_crc32` / `CalculateFileChecksumsCrc32`  (bool): Calculate CRC32 checksums for files?
* `calculate_file_checksums_md5` / `CalculateFileChecksumsMd5`  (bool): Calculate MD5 checksums for files?
* `calculate_file_checksums_sha1` / `CalculateFileChecksumsSha1`  (bool): Calculate SHA1 checksums for files?
* `calculate_file_checksums_sha256` / `CalculateFileChecksumsSha256`  (bool): Calculate SHA256 checksums for files?
* `child_site_folder_admins_can_see_parent_site_directory` / `ChildSiteFolderAdminsCanSeeParentSiteDirectory`  (bool): If true, administrators on this site's Child Sites, including Folder Admins, can list this site's Default Workspace users and groups and grant them folder permissions and notifications on Child Site paths.
* `workspace_folder_admins_can_see_default_workspace_directory` / `WorkspaceFolderAdminsCanSeeDefaultWorkspaceDirectory`  (bool): If true, Workspace Administrators and Folder Admins in a Custom Workspace can list the Default Workspace users and groups that have permissions in that Workspace and choose them as Email Notification recipients.
* `uploads_via_email_authentication` / `UploadsViaEmailAuthentication`  (bool): Require email authentication, virus, and spam checks for incoming emails to Inboxes and Incoming Email Automations in every Workspace on this site?
* `color2_left` / `Color2Left`  (string): Page link and button color
* `color2_link` / `Color2Link`  (string): Top bar link color
* `color2_text` / `Color2Text`  (string): Page link and button color
* `color2_top` / `Color2Top`  (string): Top bar background color
* `color2_top_text` / `Color2TopText`  (string): Top bar text color
* `contact_name` / `ContactName`  (string): Site main contact name
* `created_at` / `CreatedAt`  (Nullable<DateTime>): Time this site was created
* `currency` / `Currency`  (string): Preferred currency
* `custom_namespace` / `CustomNamespace`  (bool): Is this site using a custom namespace for users?
* `dav_enabled` / `DavEnabled`  (bool): Is WebDAV enabled?
* `dav_user_root_enabled` / `DavUserRootEnabled`  (bool): Use user FTP roots also for WebDAV?
* `days_to_retain_backups` / `DaysToRetainBackups`  (Nullable<Int64>): Number of days to keep deleted files
* `document_edits_in_bundle_allowed` / `DocumentEditsInBundleAllowed`  (bool): If true, allow public viewers of Bundles with full permissions to use document editing integrations.
* `default_time_zone` / `DefaultTimeZone`  (string): Site default time zone
* `desktop_app` / `DesktopApp`  (bool): Is the desktop app enabled?
* `desktop_app_session_ip_pinning` / `DesktopAppSessionIpPinning`  (bool): Is desktop app session IP pinning enabled?
* `desktop_app_session_lifetime` / `DesktopAppSessionLifetime`  (Nullable<Int64>): Desktop app session lifetime (in hours)
* `legacy_checksums_mode` / `LegacyChecksumsMode`  (bool): Use legacy checksums mode?
* `legacy_pairing_enabled` / `LegacyPairingEnabled`  (bool): Allow legacy app pairing in all workspaces? Disabled for new sites; existing sites remain enabled until changed. Disabling blocks new pairing exchanges without revoking existing app credentials or affecting OAuth sign-in. Site administrators can re-enable it.
* `last_pairing_at` / `LastPairingAt`  (Nullable<DateTime>): Time of the last completed legacy app pairing across all workspaces. Failed or incomplete attempts do not count. Read-only; empty until a pairing completes after tracking begins.
* `migrate_remote_server_sync_to_sync` / `MigrateRemoteServerSyncToSync`  (bool): If true, we will migrate all remote server syncs to the new Sync model.
* `mcp_dcr_enabled` / `McpDcrEnabled`  (bool): Is OAuth DCR (dynamic client registration) for MCP enabled?
* `mobile_app` / `MobileApp`  (bool): Is the mobile app enabled?
* `mobile_app_session_ip_pinning` / `MobileAppSessionIpPinning`  (bool): Is mobile app session IP pinning enabled?
* `mobile_app_session_lifetime` / `MobileAppSessionLifetime`  (Nullable<Int64>): Mobile app session lifetime (in hours)
* `disallowed_countries` / `DisallowedCountries`  (string): Comma separated list of disallowed Country codes
* `disable_all_ai_features` / `DisableAllAiFeatures`  (bool): If true, all AI features are disabled for this site.
* `disable_files_certificate_generation` / `DisableFilesCertificateGeneration`  (bool): If set, Files.com will not set the CAA records required to generate future SSL certificates for this domain.
* `disable_notifications` / `DisableNotifications`  (bool): Are notifications disabled?
* `file_activity_events_enabled` / `FileActivityEventsEnabled`  (bool): If true, file operations produce file_action.activity.v1 EventChannel events in all workspaces. Defaults to false; subscription filters and workspace access still control delivery.
* `disable_password_reset` / `DisablePasswordReset`  (bool): Is password reset disabled?
* `domain` / `Domain`  (string): Custom domain
* `dangerously_use_custom_domain_for_transfer_urls` / `DangerouslyUseCustomDomainForTransferUrls`  (bool): Allow eligible Remote Server Mount and Files.com Agent transfer URLs to use the Site's custom domain. Enabling can serve file content from the same hostname as the signed-in web app. Disabled by default.
* `domain_hsts_header` / `DomainHstsHeader`  (bool): Send HSTS (HTTP Strict Transport Security) header when visitors access the site via a custom domain?
* `domain_letsencrypt_chain` / `DomainLetsencryptChain`  (string): Letsencrypt chain to use when registering SSL Certificate for domain. No longer used as of 2026.
* `email` / `Email`  (string): Main email for this site
* `exavault_api_available` / `ExavaultApiAvailable`  (bool): Allow the legacy ExaVault v1.2 and v2.0 APIs across all Workspaces. Only Files.com can enable them. Site Administrators can disable them permanently; once disabled, nobody can re-enable them. New sites default to disabled.
* `fedramp` / `Fedramp`  (bool): Are FedRAMP security restrictions enabled for this site?
* `files_com_remote_server_enabled` / `FilesComRemoteServerEnabled`  (bool): Allow other Files.com sites to use this site's API keys for native Files.com Remote Server connections? Defaults to true and applies to all keys and workspaces on this site. When false, new pairings and access through existing connections are rejected without revoking keys or deleting connections. Re-enabling permits access again with usable keys. Does not disable this site's connections to other sites, ordinary API access, or Connected Sites.
* `ftp_enabled` / `FtpEnabled`  (bool): Is FTP enabled?
* `reply_to_email` / `ReplyToEmail`  (string): Reply-to email for this site
* `non_sso_groups_allowed` / `NonSsoGroupsAllowed`  (bool): If true, groups can be manually created / modified / deleted by Site Admins. Otherwise, groups can only be managed via your SSO provider.
* `non_sso_users_allowed` / `NonSsoUsersAllowed`  (bool): If true, users can be manually created / modified / deleted by Site Admins. Otherwise, users can only be managed via your SSO provider.
* `folder_permissions_groups_only` / `FolderPermissionsGroupsOnly`  (bool): If true, permissions for this site must be bound to a group (not a user).
* `group_admins_can_add_users` / `GroupAdminsCanAddUsers`  (bool): Allow group admins to create users in their groups
* `group_admins_can_manage_group_memberships` / `GroupAdminsCanManageGroupMemberships`  (bool): Allow group admins to add or remove existing users in their groups
* `group_admins_can_delete_users` / `GroupAdminsCanDeleteUsers`  (bool): Allow group admins to delete users in their groups
* `group_admins_can_enable_disable_users` / `GroupAdminsCanEnableDisableUsers`  (bool): Allow group admins to enable or disable users in their groups
* `group_admins_can_modify_users` / `GroupAdminsCanModifyUsers`  (bool): Allow group admins to modify users in their groups
* `group_admins_can_bypass_user_lifecycle_rules` / `GroupAdminsCanBypassUserLifecycleRules`  (bool): Allow group admins to exempt users in their groups from lifecycle rules
* `group_admins_can_reset_passwords` / `GroupAdminsCanResetPasswords`  (bool): Allow group admins to reset passwords for users in their groups
* `group_admins_can_set_user_password` / `GroupAdminsCanSetUserPassword`  (bool): Allow group admins to set password authentication method
* `hipaa` / `Hipaa`  (bool): Is there a signed HIPAA BAA between Files.com and this site?
* `icon128` / `Icon128`  (Image): Branded icon 128x128
* `icon16` / `Icon16`  (Image): Branded icon 16x16
* `icon32` / `Icon32`  (Image): Branded icon 32x32
* `icon48` / `Icon48`  (Image): Branded icon 48x48
* `immutable_files_set_at` / `ImmutableFilesSetAt`  (Nullable<DateTime>): Can files be modified?
* `integration_centric_remote_server_admin_access` / `IntegrationCentricRemoteServerAdminAccess`  (string): Administrator access to user-owned Remote Servers in every Workspace: always_visible (default), never_visible, user_choice_default_visible, or user_choice_default_personal. Forced modes override owner preferences; choice modes use the preference or their default.
* `include_password_in_welcome_email` / `IncludePasswordInWelcomeEmail`  (bool): Include password in emails to new users?
* `language` / `Language`  (string): Site default language
* `login_help_text` / `LoginHelpText`  (string): Login help text
* `logo` / `Logo`  (Image): Branded logo
* `login_page_background_image` / `LoginPageBackgroundImage`  (Image): Branded login page background
* `max_prior_passwords` / `MaxPriorPasswords`  (Nullable<Int64>): Number of prior passwords to disallow
* `managed_site_settings` / `ManagedSiteSettings`  (object): Site settings managed by the parent site. Each key identifies a managed setting, with a null value. Non-secret effective values are returned in their own Site settings fields.
* `motd_text` / `MotdText`  (string): A message to show users when they connect via FTP or SFTP.
* `motd_use_for_ftp` / `MotdUseForFtp`  (bool): Show message to users connecting via FTP
* `motd_use_for_sftp` / `MotdUseForSftp`  (bool): Show message to users connecting via SFTP
* `next_billing_amount` / `NextBillingAmount`  (Nullable<decimal>): Next billing amount
* `next_billing_date` / `NextBillingDate`  (string): Next billing date
* `office_integration_available` / `OfficeIntegrationAvailable`  (bool): If true, allows users to use a document editing integration.
* `office_integration_type` / `OfficeIntegrationType`  (string): Which document editing integration to support. Files.com Editor or Microsoft Office for the Web.
* `oncehub_link` / `OncehubLink`  (string): Link to scheduling a meeting with our Sales team
* `opt_out_global` / `OptOutGlobal`  (bool): Use servers in the USA only?
* `overdue` / `Overdue`  (bool): Is this site's billing overdue?
* `password_min_length` / `PasswordMinLength`  (Nullable<Int64>): Shortest password length for users
* `password_require_letter` / `PasswordRequireLetter`  (bool): Require a letter in passwords?
* `password_require_mixed` / `PasswordRequireMixed`  (bool): Require lower and upper case letters in passwords?
* `password_require_number` / `PasswordRequireNumber`  (bool): Require a number in passwords?
* `password_require_special` / `PasswordRequireSpecial`  (bool): Require special characters in password?
* `password_require_unbreached` / `PasswordRequireUnbreached`  (bool): Require passwords that have not been previously breached? (see https://haveibeenpwned.com/)
* `password_requirements_apply_to_bundles` / `PasswordRequirementsApplyToBundles`  (bool): Require bundles' passwords, and passwords for other items (inboxes, public shares, etc.) to conform to the same requirements as users' passwords?
* `password_validity_days` / `PasswordValidityDays`  (Nullable<Int64>): Number of days password is valid
* `phone` / `Phone`  (string): Site phone number
* `pin_all_remote_servers_to_site_region` / `PinAllRemoteServersToSiteRegion`  (bool): If true, we will ensure that all internal communications with any remote server are made through the primary region of the site. This setting overrides individual remote server settings.
* `prevent_root_permissions_for_non_site_admins` / `PreventRootPermissionsForNonSiteAdmins`  (bool): If true, we will prevent non-administrators from receiving any permissions directly on the root folder.  This is commonly used to prevent the accidental application of permissions.
* `protocol_access_groups_only` / `ProtocolAccessGroupsOnly`  (bool): If true, protocol access permissions on users will be ignored, and only protocol access permissions set on Groups will be honored.  Make sure that your current user is a member of a group with API permission when changing this value to avoid locking yourself out of your site.
* `require_2fa` / `Require2fa`  (bool): Require two-factor authentication for all users?
* `restrict_root_folder_behaviors_to_site_admins` / `RestrictRootFolderBehaviorsToSiteAdmins`  (bool): If true, only site admins may create, modify, or delete any behavior at the site root, or a skip that would disable one.
* `root_folder_behaviors_apply_to_workspaces` / `RootFolderBehaviorsApplyToWorkspaces`  (bool): If true, supported protective behaviors at the site root also apply within named workspaces. Requires restrict_root_folder_behaviors_to_site_admins to be enabled.
* `require_2fa_exempt_all_sso_users` / `Require2faExemptAllSsoUsers`  (bool): If true, SSO users using the default user-level two-factor authentication setting are exempt from the site-wide two-factor authentication requirement.
* `require_2fa_stop_time` / `Require2faStopTime`  (Nullable<DateTime>): If set, requirement for two-factor authentication has been scheduled to end on this date-time.
* `revoke_bundle_access_on_disable_or_delete` / `RevokeBundleAccessOnDisableOrDelete`  (bool): Auto-removes bundles for disabled/deleted users and enforces bundle expiry within user access period.
* `require_2fa_user_type` / `Require2faUserType`  (string): What type of user is required to use two-factor authentication (when require_2fa is set to `true` for this site)?
* `require_logout_from_bundles_and_inboxes` / `RequireLogoutFromBundlesAndInboxes`  (bool): If true, we will hide the 'Remember Me' box on Inbox and Bundle registration pages, requiring that the user logout and log back in every time they visit the page.
* `session` / `Session`  (Session): Current session
* `s3_compatible_endpoint_enabled` / `S3CompatibleEndpointEnabled`  (bool): Is the S3-compatible endpoint enabled for all users and workspaces on this site? Defaults to true. When false, user and group S3 permissions do not allow access.
* `sftp_enabled` / `SftpEnabled`  (bool): Is SFTP enabled?
* `sftp_finalize_partial_uploads` / `SftpFinalizePartialUploads`  (bool): Finalize partial SFTP uploads from interrupted connections? Default: true.
* `sftp_host_key_type` / `SftpHostKeyType`  (string): Sftp Host Key Type
* `active_sftp_host_key_id` / `ActiveSftpHostKeyId`  (Nullable<Int64>): Id of the currently selected custom SFTP Host Key
* `active_sftp_host_key_ids` / `ActiveSftpHostKeyIds`  (Nullable<Int64>[]): Ids of the selected custom SFTP Host Keys
* `sftp_insecure_ciphers` / `SftpInsecureCiphers`  (bool): If true, we will allow weak and known insecure ciphers to be used for SFTP connections.  Enabling this setting severely weakens the security of your site and it is not recommend, except as a last resort for compatibility.
* `sftp_insecure_diffie_hellman` / `SftpInsecureDiffieHellman`  (bool): If true, we will allow weak Diffie Hellman parameters to be used within ciphers for SFTP that are otherwise on our secure list.  This has the effect of making the cipher weaker than our normal threshold for security, but is required to support certain legacy or broken SSH and MFT clients.  Enabling this weakens security, but not nearly as much as enabling the full `sftp_insecure_ciphers` option.
* `sftp_user_root_enabled` / `SftpUserRootEnabled`  (bool): Use user FTP roots also for SFTP?
* `sharing_enabled` / `SharingEnabled`  (bool): Allow bundle creation
* `show_user_notifications_log_in_link` / `ShowUserNotificationsLogInLink`  (bool): Show log in link in user notifications?
* `show_request_access_link` / `ShowRequestAccessLink`  (bool): Show request access link for users without access?  Currently unused.
* `site_footer` / `SiteFooter`  (string): Custom site footer text for authenticated pages
* `site_header` / `SiteHeader`  (string): Custom site header text for authenticated pages
* `site_public_footer` / `SitePublicFooter`  (string): Custom site footer text for public pages
* `site_public_header` / `SitePublicHeader`  (string): Custom site header text for public pages
* `smtp_address` / `SmtpAddress`  (string): SMTP server hostname or IP. Changing this clears the saved password unless smtp_password is provided with the change.
* `smtp_authentication` / `SmtpAuthentication`  (string): SMTP server authentication type
* `smtp_from` / `SmtpFrom`  (string): From address to use when mailing through custom SMTP
* `smtp_port` / `SmtpPort`  (Nullable<Int64>): SMTP server port
* `smtp_ssl` / `SmtpSsl`  (string): Custom SMTP encryption mode: if_available (default) uses STARTTLS when offered and otherwise sends credentials and messages unencrypted. A certificate-verified STARTTLS connection automatically changes if_available to require unless smtp_ssl is managed by a parent policy. require requires STARTTLS before authentication; require_implicit uses TLS from connection start; never disables TLS. TLS verifies the server certificate against smtp_address. Encryption is never automatically downgraded.
* `smtp_username` / `SmtpUsername`  (string): SMTP server username
* `session_expiry_minutes` / `SessionExpiryMinutes`  (Nullable<Int64>): Session expiry in minutes, from 15 to 10080. Set to null to use the default.
* `snapshot_sharing_enabled` / `SnapshotSharingEnabled`  (bool): Allow snapshot share links creation
* `ftp_tls_session_reuse_required` / `FtpTlsSessionReuseRequired`  (bool): Require TLS-protected FTP data connections to reuse the control connection TLS session? Applies to all workspaces.
* `ssl_required` / `SslRequired`  (bool): Is SSL required?  Disabling this is insecure.
* `subdomain` / `Subdomain`  (string): Site subdomain
* `switch_to_plan_date` / `SwitchToPlanDate`  (Nullable<DateTime>): If switching plans, when does the new plan take effect?
* `trial_days_left` / `TrialDaysLeft`  (Nullable<Int64>): Number of days left in trial
* `trial_until` / `TrialUntil`  (Nullable<DateTime>): When does this Site trial expire?
* `use_dedicated_ips_for_smtp` / `UseDedicatedIpsForSmtp`  (bool): If using custom SMTP, should we use dedicated IPs to deliver emails?
* `use_provided_modified_at` / `UseProvidedModifiedAt`  (bool): Allow uploaders to set `provided_modified_at` for uploaded files?
* `user` / `User`  (User): User of current session
* `user_lockout` / `UserLockout`  (bool): Will users be locked out after incorrect login attempts?
* `user_lockout_lock_period` / `UserLockoutLockPeriod`  (Nullable<Int64>): How many hours to lock user out for failed password?
* `user_lockout_tries` / `UserLockoutTries`  (Nullable<Int64>): Number of login tries within `user_lockout_within` hours before users are locked out
* `user_lockout_within` / `UserLockoutWithin`  (Nullable<Int64>): Number of hours for user lockout window
* `user_requests_enabled` / `UserRequestsEnabled`  (bool): Enable User Requests feature
* `user_requests_notify_admins` / `UserRequestsNotifyAdmins`  (bool): Send email to site admins when a user request is received?
* `users_can_create_api_keys` / `UsersCanCreateApiKeys`  (bool): Allow users to create their own API keys?
* `users_can_create_ssh_keys` / `UsersCanCreateSshKeys`  (bool): Allow users to create their own SSH keys?
* `username_display` / `UsernameDisplay`  (string): How usernames are displayed in the web UI. Can be `username_only`, `full_name_only`, `full_name_username`, `full_name_company`, or `full_name_username_company`.
* `welcome_custom_text` / `WelcomeCustomText`  (string): Custom text send in user welcome email
* `email_footer_custom_text` / `EmailFooterCustomText`  (string): Custom footer text for system-generated emails (as Markdown). Supports standard strftime date/time patterns like %Y (4-digit year), %m (month), %d (day).
* `welcome_email_cc` / `WelcomeEmailCc`  (string): Copy welcome emails to this address when the email contains neither a create-password link nor a password.
* `welcome_email_subject` / `WelcomeEmailSubject`  (string): Include this email subject in welcome emails if enabled
* `welcome_email_enabled` / `WelcomeEmailEnabled`  (bool): Will the welcome email be sent to new users?
* `welcome_screen` / `WelcomeScreen`  (string): Does the welcome screen appear?
* `windows_mode_ftp` / `WindowsModeFtp`  (bool): Does FTP user Windows emulation mode?


---

## Show Site Settings

```
Task<Site> Site.Get(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task<Site> client.Sites.GetAsync(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```


---

## Get the most recent usage snapshot (usage data for billing purposes) for a Site

```
Task<UsageSnapshot> Site.GetUsage(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task<UsageSnapshot> client.Sites.GetUsageAsync(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```


---

## Extend the Automations conversion window by up to six weeks beyond its originally announced end date

```
Task Site.ExtendAutomationMigrationWindow(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task client.Sites.ExtendAutomationMigrationWindowAsync(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `end_date` (string): Required - New conversion-window end date in YYYY-MM-DD format, in Eastern Time (EST/EDT). Must be a Tuesday, Wednesday, or Thursday. Can only extend the current end date, within six weeks of the originally announced end date.


---

## Update Site Settings

```
Task<Site> Site.Update(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task<Site> client.Sites.UpdateAsync(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `name` (string): Site name
* `subdomain` (string): Site subdomain
* `domain` (string): Custom domain
* `domain_hsts_header` (bool): Send HSTS (HTTP Strict Transport Security) header when visitors access the site via a custom domain?
* `domain_letsencrypt_chain` (string): Letsencrypt chain to use when registering SSL Certificate for domain. No longer used as of 2026.
* `email` (string): Main email for this site
* `reply_to_email` (string): Reply-to email for this site
* `allow_bundle_names` (bool): Are manual Bundle names allowed?
* `bundle_expiration` (Nullable<Int64>): Site-wide Bundle expiration in days
* `bundle_max_uses` (Nullable<Int64>): Maximum visitors per Share Link on this Site. Applies immediately to existing Share Links and across all Workspaces. Null disables the Site-wide cap.
* `dangerously_use_custom_domain_for_transfer_urls` (bool): Allow eligible Remote Server Mount and Files.com Agent transfer URLs to use the Site's custom domain. Enabling can serve file content from the same hostname as the signed-in web app. Disabled by default.
* `welcome_email_enabled` (bool): Will the welcome email be sent to new users?
* `ask_about_overwrites` (bool): If false, rename conflicting files instead of asking for overwrite confirmation.  Only applies to web interface.
* `show_request_access_link` (bool): Show request access link for users without access?  Currently unused.
* `always_mkdir_parents` (bool): Create parent directories if they do not exist during uploads?  This is primarily used to work around broken upload clients that assume servers will perform this step.
* `welcome_email_cc` (string): Copy welcome emails to this address when the email contains neither a create-password link nor a password.
* `welcome_email_subject` (string): Include this email subject in welcome emails if enabled
* `welcome_custom_text` (string): Custom text send in user welcome email
* `language` (string): Site default language
* `windows_mode_ftp` (bool): Does FTP user Windows emulation mode?
* `default_time_zone` (string): Site default time zone
* `desktop_app` (bool): Is the desktop app enabled?
* `desktop_app_session_ip_pinning` (bool): Is desktop app session IP pinning enabled?
* `desktop_app_session_lifetime` (Nullable<Int64>): Desktop app session lifetime (in hours)
* `mobile_app` (bool): Is the mobile app enabled?
* `mobile_app_session_ip_pinning` (bool): Is mobile app session IP pinning enabled?
* `mobile_app_session_lifetime` (Nullable<Int64>): Mobile app session lifetime (in hours)
* `folder_permissions_groups_only` (bool): If true, permissions for this site must be bound to a group (not a user).
* `welcome_screen` (string): Does the welcome screen appear?
* `office_integration_available` (bool): If true, allows users to use a document editing integration.
* `office_integration_type` (string): Which document editing integration to support. Files.com Editor or Microsoft Office for the Web.
* `pin_all_remote_servers_to_site_region` (bool): If true, we will ensure that all internal communications with any remote server are made through the primary region of the site. This setting overrides individual remote server settings.
* `motd_text` (string): A message to show users when they connect via FTP or SFTP.
* `motd_use_for_ftp` (bool): Show message to users connecting via FTP
* `motd_use_for_sftp` (bool): Show message to users connecting via SFTP
* `left_navigation_visibility` (object): Visibility settings for account navigation
* `disable_all_ai_features` (bool): If true, all AI features are disabled for this site.
* `ai_feature_availability` (object): Availability settings for AI features. Each feature requires the site_admins, workspace_admins, folder_admins, and all_users keys. Optional selected_group_members defaults to false; when true, members of at least one group in group_ids get access regardless of the other options. All availability options are additive: any enabled option matching the user grants access. Optional group_ids is an array of integer IDs of active groups on this site, from any workspace. Omitted or empty group_ids grants no access through selected_group_members and does not affect other options. Disabling all AI features overrides these settings.
* `mcp_dcr_enabled` (bool): Is OAuth DCR (dynamic client registration) for MCP enabled?
* `additional_text_file_types` (string[]): Additional extensions that are considered text files
* `bundle_require_note` (bool): Do Bundles require internal notes?
* `bundle_send_shared_receipts` (bool): Do Bundle creators receive receipts of invitations?
* `bundles_default_owned_by_primary_group` (bool): If true, new Share Links created by a user with a primary group will default to that group as owner.
* `calculate_file_checksums_crc32` (bool): Calculate CRC32 checksums for files?
* `calculate_file_checksums_md5` (bool): Calculate MD5 checksums for files?
* `calculate_file_checksums_sha1` (bool): Calculate SHA1 checksums for files?
* `calculate_file_checksums_sha256` (bool): Calculate SHA256 checksums for files?
* `legacy_checksums_mode` (bool): Use legacy checksums mode?
* `migrate_remote_server_sync_to_sync` (bool): If true, we will migrate all remote server syncs to the new Sync model.
* `as2_message_retention_days` (Nullable<Int64>): Number of days to retain AS2 messages (incoming and outgoing).
* `file_activity_events_enabled` (bool): If true, file operations produce file_action.activity.v1 EventChannel events in all workspaces. Defaults to false; subscription filters and workspace access still control delivery.
* `username_display` (string): How usernames are displayed in the web UI. Can be `username_only`, `full_name_only`, `full_name_username`, `full_name_company`, or `full_name_username_company`.
* `integration_centric_remote_server_admin_access` (string): Administrator access to user-owned Remote Servers in every Workspace: always_visible (default), never_visible, user_choice_default_visible, or user_choice_default_personal. Forced modes override owner preferences; choice modes use the preference or their default.
* `session_expiry_minutes` (Nullable<Int64>): Session expiry in minutes, from 15 to 10080. Set to null to use the default.
* `legacy_pairing_enabled` (bool): Allow legacy app pairing in all workspaces? Disabled for new sites; existing sites remain enabled until changed. Disabling blocks new pairing exchanges without revoking existing app credentials or affecting OAuth sign-in. Site administrators can re-enable it.
* `ssl_required` (bool): Is SSL required?  Disabling this is insecure.
* `ftp_tls_session_reuse_required` (bool): Require TLS-protected FTP data connections to reuse the control connection TLS session? Applies to all workspaces.
* `sftp_insecure_ciphers` (bool): If true, we will allow weak and known insecure ciphers to be used for SFTP connections.  Enabling this setting severely weakens the security of your site and it is not recommend, except as a last resort for compatibility.
* `sftp_insecure_diffie_hellman` (bool): If true, we will allow weak Diffie Hellman parameters to be used within ciphers for SFTP that are otherwise on our secure list.  This has the effect of making the cipher weaker than our normal threshold for security, but is required to support certain legacy or broken SSH and MFT clients.  Enabling this weakens security, but not nearly as much as enabling the full `sftp_insecure_ciphers` option.
* `disable_files_certificate_generation` (bool): If set, Files.com will not set the CAA records required to generate future SSL certificates for this domain.
* `fedramp` (bool): Are FedRAMP security restrictions enabled for this site?
* `user_lockout` (bool): Will users be locked out after incorrect login attempts?
* `user_lockout_tries` (Nullable<Int64>): Number of login tries within `user_lockout_within` hours before users are locked out
* `user_lockout_within` (Nullable<Int64>): Number of hours for user lockout window
* `user_lockout_lock_period` (Nullable<Int64>): How many hours to lock user out for failed password?
* `include_password_in_welcome_email` (bool): Include password in emails to new users?
* `allowed_countries` (string): Comma separated list of allowed Country codes
* `allowed_ips` (string): List of allowed IP addresses
* `allow_user_level_2fa_override` (bool): Allow the site-wide two-factor authentication requirement to be overriden on a per-user-basis?
* `allow_user_level_allowed_ip_override` (bool): Allow the site-wide allowed IP restriction to be overriden on a per-user-basis?
* `allow_user_level_ssl_override` (bool): Allow the site-wide FTP SSL requirement to be overriden on a per-user-basis?
* `allow_user_level_ftp_tls_session_reuse_override` (bool): Allow per-user overrides of the FTP TLS session reuse requirement?
* `enforce_parent_site_user_ip_restrictions` (bool): Require Parent Site users entering this Child Site to match its allowed IP addresses in addition to their existing IP restrictions. Applies to all Workspaces. Defaults to false.
* `disallowed_countries` (string): Comma separated list of disallowed Country codes
* `days_to_retain_backups` (Nullable<Int64>): Number of days to keep deleted files
* `max_prior_passwords` (Nullable<Int64>): Number of prior passwords to disallow
* `password_validity_days` (Nullable<Int64>): Number of days password is valid
* `password_min_length` (Nullable<Int64>): Shortest password length for users
* `password_require_letter` (bool): Require a letter in passwords?
* `password_require_mixed` (bool): Require lower and upper case letters in passwords?
* `password_require_special` (bool): Require special characters in password?
* `password_require_number` (bool): Require a number in passwords?
* `password_require_unbreached` (bool): Require passwords that have not been previously breached? (see https://haveibeenpwned.com/)
* `require_logout_from_bundles_and_inboxes` (bool): If true, we will hide the 'Remember Me' box on Inbox and Bundle registration pages, requiring that the user logout and log back in every time they visit the page.
* `dav_user_root_enabled` (bool): Use user FTP roots also for WebDAV?
* `sftp_user_root_enabled` (bool): Use user FTP roots also for SFTP?
* `disable_password_reset` (bool): Is password reset disabled?
* `immutable_files` (bool): Are files protected from modification?
* `bundle_not_found_message` (string): Custom error message to show when bundle is not found.
* `bundle_password_required` (bool): Do Bundles require password protection?
* `bundle_require_registration` (bool): Do Bundles require registration?
* `bundle_require_share_recipient` (bool): Do Bundles require recipients for sharing?
* `bundle_send_one_time_password_to_recipient_at_registration` (bool): If true, new Share Links must send a one-time password to the recipient when they register. Requires bundle_require_share_recipient and cannot be enabled with bundle_password_required.
* `bundle_registration_notifications` (string): Do Bundle owners receive registration notification?
* `bundle_activity_notifications` (string): Do Bundle owners receive activity notifications?
* `bundle_upload_receipt_notifications` (string): Do Bundle uploaders receive upload confirmation notifications?
* `document_edits_in_bundle_allowed` (bool): If true, allow public viewers of Bundles with full permissions to use document editing integrations.
* `password_requirements_apply_to_bundles` (bool): Require bundles' passwords, and passwords for other items (inboxes, public shares, etc.) to conform to the same requirements as users' passwords?
* `prevent_root_permissions_for_non_site_admins` (bool): If true, we will prevent non-administrators from receiving any permissions directly on the root folder.  This is commonly used to prevent the accidental application of permissions.
* `restrict_root_folder_behaviors_to_site_admins` (bool): If true, only site admins may create, modify, or delete any behavior at the site root, or a skip that would disable one.
* `root_folder_behaviors_apply_to_workspaces` (bool): If true, supported protective behaviors at the site root also apply within named workspaces. Requires restrict_root_folder_behaviors_to_site_admins to be enabled.
* `opt_out_global` (bool): Use servers in the USA only?
* `use_provided_modified_at` (bool): Allow uploaders to set `provided_modified_at` for uploaded files?
* `custom_namespace` (bool): Is this site using a custom namespace for users?
* `non_sso_groups_allowed` (bool): If true, groups can be manually created / modified / deleted by Site Admins. Otherwise, groups can only be managed via your SSO provider.
* `non_sso_users_allowed` (bool): If true, users can be manually created / modified / deleted by Site Admins. Otherwise, users can only be managed via your SSO provider.
* `sharing_enabled` (bool): Allow bundle creation
* `snapshot_sharing_enabled` (bool): Allow snapshot share links creation
* `user_requests_enabled` (bool): Enable User Requests feature
* `user_requests_notify_admins` (bool): Send email to site admins when a user request is received?
* `dav_enabled` (bool): Is WebDAV enabled?
* `files_com_remote_server_enabled` (bool): Allow other Files.com sites to use this site's API keys for native Files.com Remote Server connections? Defaults to true and applies to all keys and workspaces on this site. When false, new pairings and access through existing connections are rejected without revoking keys or deleting connections. Re-enabling permits access again with usable keys. Does not disable this site's connections to other sites, ordinary API access, or Connected Sites.
* `ftp_enabled` (bool): Is FTP enabled?
* `s3_compatible_endpoint_enabled` (bool): Is the S3-compatible endpoint enabled for all users and workspaces on this site? Defaults to true. When false, user and group S3 permissions do not allow access.
* `sftp_enabled` (bool): Is SFTP enabled?
* `sftp_finalize_partial_uploads` (bool): Finalize partial SFTP uploads from interrupted connections? Default: true.
* `users_can_create_api_keys` (bool): Allow users to create their own API keys?
* `users_can_create_ssh_keys` (bool): Allow users to create their own SSH keys?
* `show_user_notifications_log_in_link` (bool): Show log in link in user notifications?
* `exavault_api_available` (bool): Allow the legacy ExaVault v1.2 and v2.0 APIs across all Workspaces. Only Files.com can enable them. Site Administrators can disable them permanently; once disabled, nobody can re-enable them. New sites default to disabled.
* `sftp_host_key_type` (string): Sftp Host Key Type
* `active_sftp_host_key_id` (Nullable<Int64>): Id of the currently selected custom SFTP Host Key
* `active_sftp_host_key_ids` (Nullable<Int64>[]): Ids of the selected custom SFTP Host Keys
* `protocol_access_groups_only` (bool): If true, protocol access permissions on users will be ignored, and only protocol access permissions set on Groups will be honored.  Make sure that your current user is a member of a group with API permission when changing this value to avoid locking yourself out of your site.
* `revoke_bundle_access_on_disable_or_delete` (bool): Auto-removes bundles for disabled/deleted users and enforces bundle expiry within user access period.
* `group_admins_can_add_users` (bool): Allow group admins to create users in their groups
* `group_admins_can_manage_group_memberships` (bool): Allow group admins to add or remove existing users in their groups
* `group_admins_can_delete_users` (bool): Allow group admins to delete users in their groups
* `group_admins_can_enable_disable_users` (bool): Allow group admins to enable or disable users in their groups
* `group_admins_can_modify_users` (bool): Allow group admins to modify users in their groups
* `group_admins_can_bypass_user_lifecycle_rules` (bool): Allow group admins to exempt users in their groups from lifecycle rules
* `group_admins_can_reset_passwords` (bool): Allow group admins to reset passwords for users in their groups
* `group_admins_can_set_user_password` (bool): Allow group admins to set password authentication method
* `child_site_folder_admins_can_see_parent_site_directory` (bool): If true, administrators on this site's Child Sites, including Folder Admins, can list this site's Default Workspace users and groups and grant them folder permissions and notifications on Child Site paths.
* `workspace_folder_admins_can_see_default_workspace_directory` (bool): If true, Workspace Administrators and Folder Admins in a Custom Workspace can list the Default Workspace users and groups that have permissions in that Workspace and choose them as Email Notification recipients.
* `bundle_recipient_blacklist_free_email_domains` (bool): Disallow free email domains for Bundle/Inbox recipients?
* `bundle_recipient_blacklist_domains` (string[]): List of email domains to disallow when entering a Bundle/Inbox recipients
* `admins_bypass_locked_subfolders` (bool): Allow admins to bypass the locked subfolders setting.
* `allowed_2fa_method_sms` (bool): Is SMS two factor authentication allowed?
* `allowed_2fa_method_totp` (bool): Is TOTP two factor authentication allowed?
* `allowed_2fa_method_webauthn` (bool): Is WebAuthn two factor authentication allowed?
* `allowed_2fa_method_yubi` (bool): Is yubikey two factor authentication allowed?
* `allowed_2fa_method_email` (bool): Is OTP via email two factor authentication allowed?
* `allowed_2fa_method_static` (bool): Is OTP via static codes for two factor authentication allowed?
* `allowed_2fa_method_bypass_for_ftp_sftp_dav` (bool): Are users allowed to configure their two factor authentication to be bypassed for FTP/SFTP/WebDAV?
* `require_2fa` (bool): Require two-factor authentication for all users?
* `require_2fa_exempt_all_sso_users` (bool): If true, SSO users using the default user-level two-factor authentication setting are exempt from the site-wide two-factor authentication requirement.
* `require_2fa_user_type` (string): What type of user is required to use two-factor authentication (when require_2fa is set to `true` for this site)?
* `color2_top` (string): Top bar background color
* `color2_left` (string): Page link and button color
* `color2_link` (string): Top bar link color
* `color2_text` (string): Page link and button color
* `color2_top_text` (string): Top bar text color
* `site_header` (string): Custom site header text for authenticated pages
* `site_footer` (string): Custom site footer text for authenticated pages
* `site_public_header` (string): Custom site header text for public pages
* `site_public_footer` (string): Custom site footer text for public pages
* `login_help_text` (string): Login help text
* `use_dedicated_ips_for_smtp` (bool): If using custom SMTP, should we use dedicated IPs to deliver emails?
* `email_footer_custom_text` (string): Custom footer text for system-generated emails (as Markdown). Supports standard strftime date/time patterns like %Y (4-digit year), %m (month), %d (day).
* `smtp_address` (string): SMTP server hostname or IP. Changing this clears the saved password unless smtp_password is provided with the change.
* `smtp_authentication` (string): SMTP server authentication type
* `smtp_from` (string): From address to use when mailing through custom SMTP
* `smtp_username` (string): SMTP server username
* `smtp_port` (Nullable<Int64>): SMTP server port
* `smtp_ssl` (string): Custom SMTP encryption mode: if_available (default) uses STARTTLS when offered and otherwise sends credentials and messages unencrypted. A certificate-verified STARTTLS connection automatically changes if_available to require unless smtp_ssl is managed by a parent policy. require requires STARTTLS before authentication; require_implicit uses TLS from connection start; never disables TLS. TLS verifies the server certificate against smtp_address. Encryption is never automatically downgraded.
* `uploads_via_email_authentication` (bool): Require email authentication, virus, and spam checks for incoming emails to Inboxes and Incoming Email Automations in every Workspace on this site?
* `bundle_watermark_value` (object): Preview watermark settings applied to all bundle items. Uses the same keys as Behavior.value
* `icon16_file` (FileAttachment): 
* `icon16_delete` (bool): If true, will delete the file stored in icon16
* `icon32_file` (FileAttachment): 
* `icon32_delete` (bool): If true, will delete the file stored in icon32
* `icon48_file` (FileAttachment): 
* `icon48_delete` (bool): If true, will delete the file stored in icon48
* `icon128_file` (FileAttachment): 
* `icon128_delete` (bool): If true, will delete the file stored in icon128
* `logo_file` (FileAttachment): 
* `logo_delete` (bool): If true, will delete the file stored in logo
* `bundle_watermark_attachment_file` (FileAttachment): 
* `bundle_watermark_attachment_delete` (bool): If true, will delete the file stored in bundle_watermark_attachment
* `login_page_background_image_file` (FileAttachment): 
* `login_page_background_image_delete` (bool): If true, will delete the file stored in login_page_background_image
* `disable_2fa_with_delay` (bool): If set to true, we will begin the process of disabling 2FA on this site.
* `redirect_old_subdomain` (bool): If true, and if changing the site subdomain, then create a redirect from the previous Files.com subdomain to the new Files.com subdomain.
* `smtp_password` (string): Password for SMTP server. Required when changing smtp_address if SMTP authentication is enabled.
