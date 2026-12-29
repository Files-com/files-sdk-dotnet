using FilesCom.Util;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

namespace FilesCom.Models
{
    /// <summary>
    /// SsoStrategyEntity model
    /// </summary>
    public class SsoStrategy : IModel
    {
        private Dictionary<string, object> attributes;
        private Dictionary<string, object> options;
        private FilesClient client;
        // Where this object's operations send their requests when not to its client's BaseUrl: the address of its
        // site's region, where an operation moved. Null for BaseUrl.
        private string origin;
        /// <summary>
        /// Makes a SsoStrategy with no attributes set and no options.
        /// </summary>
        public SsoStrategy() : this(null, null) { }

        /// <summary>
        /// Makes a SsoStrategy with copies of <paramref name="attributes"/>, keyed by their API names, and of
        /// <paramref name="options"/>. Later changes to the dictionaries do not change the object.
        /// </summary>
        /// <param name="attributes">The object's attributes, keyed by their API names. Null for none.</param>
        /// <param name="options">Request options, such as api_key, session_id or workspace_id.</param>
        public SsoStrategy(Dictionary<string, object> attributes, Dictionary<string, object> options)
        {
            this.attributes = attributes != null ? new Dictionary<string, object>(attributes) : new Dictionary<string, object>();
            this.options = options != null ? new Dictionary<string, object>(options) : new Dictionary<string, object>();

            if (!this.attributes.ContainsKey("protocol"))
            {
                this.attributes.Add("protocol", null);
            }
            if (!this.attributes.ContainsKey("provider"))
            {
                this.attributes.Add("provider", null);
            }
            if (!this.attributes.ContainsKey("label"))
            {
                this.attributes.Add("label", null);
            }
            if (!this.attributes.ContainsKey("logo_url"))
            {
                this.attributes.Add("logo_url", null);
            }
            if (!this.attributes.ContainsKey("id"))
            {
                this.attributes.Add("id", null);
            }
            if (!this.attributes.ContainsKey("enabled"))
            {
                this.attributes.Add("enabled", false);
            }
            if (!this.attributes.ContainsKey("user_count"))
            {
                this.attributes.Add("user_count", null);
            }
            if (!this.attributes.ContainsKey("saml_provider_cert_fingerprint"))
            {
                this.attributes.Add("saml_provider_cert_fingerprint", null);
            }
            if (!this.attributes.ContainsKey("saml_provider_issuer_url"))
            {
                this.attributes.Add("saml_provider_issuer_url", null);
            }
            if (!this.attributes.ContainsKey("saml_provider_metadata_content"))
            {
                this.attributes.Add("saml_provider_metadata_content", null);
            }
            if (!this.attributes.ContainsKey("saml_provider_metadata_url"))
            {
                this.attributes.Add("saml_provider_metadata_url", null);
            }
            if (!this.attributes.ContainsKey("saml_provider_slo_target_url"))
            {
                this.attributes.Add("saml_provider_slo_target_url", null);
            }
            if (!this.attributes.ContainsKey("saml_provider_sso_target_url"))
            {
                this.attributes.Add("saml_provider_sso_target_url", null);
            }
            if (!this.attributes.ContainsKey("scim_authentication_method"))
            {
                this.attributes.Add("scim_authentication_method", null);
            }
            if (!this.attributes.ContainsKey("scim_username"))
            {
                this.attributes.Add("scim_username", null);
            }
            if (!this.attributes.ContainsKey("scim_oauth_access_token"))
            {
                this.attributes.Add("scim_oauth_access_token", null);
            }
            if (!this.attributes.ContainsKey("scim_oauth_access_token_expires_at"))
            {
                this.attributes.Add("scim_oauth_access_token_expires_at", null);
            }
            if (!this.attributes.ContainsKey("subdomain"))
            {
                this.attributes.Add("subdomain", null);
            }
            if (!this.attributes.ContainsKey("provision_users"))
            {
                this.attributes.Add("provision_users", false);
            }
            if (!this.attributes.ContainsKey("provision_groups"))
            {
                this.attributes.Add("provision_groups", false);
            }
            if (!this.attributes.ContainsKey("deprovision_users"))
            {
                this.attributes.Add("deprovision_users", false);
            }
            if (!this.attributes.ContainsKey("deprovision_groups"))
            {
                this.attributes.Add("deprovision_groups", false);
            }
            if (!this.attributes.ContainsKey("deprovision_behavior"))
            {
                this.attributes.Add("deprovision_behavior", null);
            }
            if (!this.attributes.ContainsKey("provision_group_default"))
            {
                this.attributes.Add("provision_group_default", null);
            }
            if (!this.attributes.ContainsKey("provision_group_exclusion"))
            {
                this.attributes.Add("provision_group_exclusion", null);
            }
            if (!this.attributes.ContainsKey("provision_group_inclusion"))
            {
                this.attributes.Add("provision_group_inclusion", null);
            }
            if (!this.attributes.ContainsKey("provision_group_required"))
            {
                this.attributes.Add("provision_group_required", null);
            }
            if (!this.attributes.ContainsKey("provision_email_signup_groups"))
            {
                this.attributes.Add("provision_email_signup_groups", null);
            }
            if (!this.attributes.ContainsKey("provision_readonly_site_admin_groups"))
            {
                this.attributes.Add("provision_readonly_site_admin_groups", null);
            }
            if (!this.attributes.ContainsKey("provision_site_admin_groups"))
            {
                this.attributes.Add("provision_site_admin_groups", null);
            }
            if (!this.attributes.ContainsKey("provision_group_admin_groups"))
            {
                this.attributes.Add("provision_group_admin_groups", null);
            }
            if (!this.attributes.ContainsKey("provision_attachments_permission"))
            {
                this.attributes.Add("provision_attachments_permission", false);
            }
            if (!this.attributes.ContainsKey("provision_dav_permission"))
            {
                this.attributes.Add("provision_dav_permission", false);
            }
            if (!this.attributes.ContainsKey("provision_ftp_permission"))
            {
                this.attributes.Add("provision_ftp_permission", false);
            }
            if (!this.attributes.ContainsKey("provision_sftp_permission"))
            {
                this.attributes.Add("provision_sftp_permission", false);
            }
            if (!this.attributes.ContainsKey("provision_time_zone"))
            {
                this.attributes.Add("provision_time_zone", null);
            }
            if (!this.attributes.ContainsKey("provision_company"))
            {
                this.attributes.Add("provision_company", null);
            }
            if (!this.attributes.ContainsKey("provision_require_2fa"))
            {
                this.attributes.Add("provision_require_2fa", null);
            }
            if (!this.attributes.ContainsKey("provision_filesystem_layout"))
            {
                this.attributes.Add("provision_filesystem_layout", null);
            }
            if (!this.attributes.ContainsKey("provider_identifier"))
            {
                this.attributes.Add("provider_identifier", null);
            }
            if (!this.attributes.ContainsKey("ldap_base_dn"))
            {
                this.attributes.Add("ldap_base_dn", null);
            }
            if (!this.attributes.ContainsKey("ldap_domain"))
            {
                this.attributes.Add("ldap_domain", null);
            }
            if (!this.attributes.ContainsKey("display_on_login_page"))
            {
                this.attributes.Add("display_on_login_page", false);
            }
            if (!this.attributes.ContainsKey("public_sso_domain"))
            {
                this.attributes.Add("public_sso_domain", null);
            }
            if (!this.attributes.ContainsKey("ldap_host"))
            {
                this.attributes.Add("ldap_host", null);
            }
            if (!this.attributes.ContainsKey("ldap_host_2"))
            {
                this.attributes.Add("ldap_host_2", null);
            }
            if (!this.attributes.ContainsKey("ldap_host_3"))
            {
                this.attributes.Add("ldap_host_3", null);
            }
            if (!this.attributes.ContainsKey("ldap_port"))
            {
                this.attributes.Add("ldap_port", null);
            }
            if (!this.attributes.ContainsKey("ldap_provisioning_enabled"))
            {
                this.attributes.Add("ldap_provisioning_enabled", false);
            }
            if (!this.attributes.ContainsKey("ldap_secure"))
            {
                this.attributes.Add("ldap_secure", false);
            }
            if (!this.attributes.ContainsKey("ldap_server_certificate"))
            {
                this.attributes.Add("ldap_server_certificate", null);
            }
            if (!this.attributes.ContainsKey("ldap_type"))
            {
                this.attributes.Add("ldap_type", null);
            }
            if (!this.attributes.ContainsKey("ldap_username"))
            {
                this.attributes.Add("ldap_username", null);
            }
            if (!this.attributes.ContainsKey("ldap_username_field"))
            {
                this.attributes.Add("ldap_username_field", null);
            }
        }

        /// <summary>
        /// A copy of this object's attributes, keyed by their API names. Their values, such as arrays, are this
        /// object's own, not copies.
        /// </summary>
        public Dictionary<string, object> getAttributes()
        {
            return new Dictionary<string, object>(this.attributes);
        }

        /// <summary>
        /// The value of one of this object's request options, or null if it has no option of that name.
        /// </summary>
        /// <param name="name">The option's name, such as api_key.</param>
        public object GetOption(string name)
        {
            return this.options.TryGetValue(name, out object value) ? value : null;
        }

        void IModel.SetContext(FilesClient client, Dictionary<string, object> options, string origin)
        {
            this.client = client;
            this.origin = origin;
            this.options = options != null ? new Dictionary<string, object>(options) : new Dictionary<string, object>();
        }

        string IModel.Origin => origin;

        IEnumerable<object> IModel.NestedModels
        {
            get { return new object[0]; }
        }

        /// <summary>
        /// Sets one of this object's request options.
        /// </summary>
        /// <param name="name">The option's name, such as api_key.</param>
        /// <param name="value">The option's value.</param>
        public void SetOption(string name, object value)
        {
            this.options[name] = value;
        }


        /// <summary>
        /// SSO Protocol
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("protocol")]
        public string Protocol
        {
            get { return (string)attributes["protocol"]; }
            private set { attributes["protocol"] = value; }
        }

        /// <summary>
        /// Provider name
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("provider")]
        public string Provider
        {
            get { return (string)attributes["provider"]; }
            private set { attributes["provider"] = value; }
        }

        /// <summary>
        /// Custom label for the SSO provider on the login page.
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("label")]
        public string Label
        {
            get { return (string)attributes["label"]; }
            private set { attributes["label"] = value; }
        }

        /// <summary>
        /// URL holding a custom logo for the SSO provider on the login page.
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("logo_url")]
        public string LogoUrl
        {
            get { return (string)attributes["logo_url"]; }
            private set { attributes["logo_url"] = value; }
        }

        /// <summary>
        /// ID
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("id")]
        public Nullable<Int64> Id
        {
            get { return (Nullable<Int64>)attributes["id"]; }
            private set { attributes["id"] = value; }
        }

        /// <summary>
        /// Is strategy enabled?  This may become automatically set to `false` after a high number and duration of failures.
        /// </summary>
        [JsonInclude]
        [JsonConverter(typeof(BooleanJsonConverter))]
        [JsonPropertyName("enabled")]
        public bool Enabled
        {
            get { return attributes["enabled"] == null ? false : (bool)attributes["enabled"]; }
            private set { attributes["enabled"] = value; }
        }

        /// <summary>
        /// Count of users with this SSO Strategy
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("user_count")]
        public Nullable<Int64> UserCount
        {
            get { return (Nullable<Int64>)attributes["user_count"]; }
            private set { attributes["user_count"] = value; }
        }

        /// <summary>
        /// Identity provider sha256 cert fingerprint if saml_provider_metadata_url is not available.
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("saml_provider_cert_fingerprint")]
        public string SamlProviderCertFingerprint
        {
            get { return (string)attributes["saml_provider_cert_fingerprint"]; }
            private set { attributes["saml_provider_cert_fingerprint"] = value; }
        }

        /// <summary>
        /// Identity provider issuer url
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("saml_provider_issuer_url")]
        public string SamlProviderIssuerUrl
        {
            get { return (string)attributes["saml_provider_issuer_url"]; }
            private set { attributes["saml_provider_issuer_url"] = value; }
        }

        /// <summary>
        /// Custom identity provider metadata
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("saml_provider_metadata_content")]
        public string SamlProviderMetadataContent
        {
            get { return (string)attributes["saml_provider_metadata_content"]; }
            private set { attributes["saml_provider_metadata_content"] = value; }
        }

        /// <summary>
        /// Metadata URL for the SAML identity provider
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("saml_provider_metadata_url")]
        public string SamlProviderMetadataUrl
        {
            get { return (string)attributes["saml_provider_metadata_url"]; }
            private set { attributes["saml_provider_metadata_url"] = value; }
        }

        /// <summary>
        /// Identity provider SLO endpoint
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("saml_provider_slo_target_url")]
        public string SamlProviderSloTargetUrl
        {
            get { return (string)attributes["saml_provider_slo_target_url"]; }
            private set { attributes["saml_provider_slo_target_url"] = value; }
        }

        /// <summary>
        /// Identity provider SSO endpoint if saml_provider_metadata_url is not available.
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("saml_provider_sso_target_url")]
        public string SamlProviderSsoTargetUrl
        {
            get { return (string)attributes["saml_provider_sso_target_url"]; }
            private set { attributes["saml_provider_sso_target_url"] = value; }
        }

        /// <summary>
        /// SCIM authentication type.
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("scim_authentication_method")]
        public string ScimAuthenticationMethod
        {
            get { return (string)attributes["scim_authentication_method"]; }
            private set { attributes["scim_authentication_method"] = value; }
        }

        /// <summary>
        /// SCIM username.
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("scim_username")]
        public string ScimUsername
        {
            get { return (string)attributes["scim_username"]; }
            private set { attributes["scim_username"] = value; }
        }

        /// <summary>
        /// SCIM OAuth Access Token. Only returned when the token is first issued or reset.
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("scim_oauth_access_token")]
        public string ScimOauthAccessToken
        {
            get { return (string)attributes["scim_oauth_access_token"]; }
            private set { attributes["scim_oauth_access_token"] = value; }
        }

        /// <summary>
        /// SCIM OAuth Access Token Expiration Time.
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("scim_oauth_access_token_expires_at")]
        public string ScimOauthAccessTokenExpiresAt
        {
            get { return (string)attributes["scim_oauth_access_token_expires_at"]; }
            private set { attributes["scim_oauth_access_token_expires_at"] = value; }
        }

        /// <summary>
        /// Subdomain or domain name for your auth provider.   Example: `https://[subdomain].okta.com/`
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("subdomain")]
        public string Subdomain
        {
            get { return (string)attributes["subdomain"]; }
            private set { attributes["subdomain"] = value; }
        }

        /// <summary>
        /// Auto-provision users?
        /// </summary>
        [JsonInclude]
        [JsonConverter(typeof(BooleanJsonConverter))]
        [JsonPropertyName("provision_users")]
        public bool ProvisionUsers
        {
            get { return attributes["provision_users"] == null ? false : (bool)attributes["provision_users"]; }
            private set { attributes["provision_users"] = value; }
        }

        /// <summary>
        /// Auto-provision group membership based on group memberships on the SSO side?
        /// </summary>
        [JsonInclude]
        [JsonConverter(typeof(BooleanJsonConverter))]
        [JsonPropertyName("provision_groups")]
        public bool ProvisionGroups
        {
            get { return attributes["provision_groups"] == null ? false : (bool)attributes["provision_groups"]; }
            private set { attributes["provision_groups"] = value; }
        }

        /// <summary>
        /// Auto-deprovision users?
        /// </summary>
        [JsonInclude]
        [JsonConverter(typeof(BooleanJsonConverter))]
        [JsonPropertyName("deprovision_users")]
        public bool DeprovisionUsers
        {
            get { return attributes["deprovision_users"] == null ? false : (bool)attributes["deprovision_users"]; }
            private set { attributes["deprovision_users"] = value; }
        }

        /// <summary>
        /// Auto-deprovision group membership based on group memberships on the SSO side?
        /// </summary>
        [JsonInclude]
        [JsonConverter(typeof(BooleanJsonConverter))]
        [JsonPropertyName("deprovision_groups")]
        public bool DeprovisionGroups
        {
            get { return attributes["deprovision_groups"] == null ? false : (bool)attributes["deprovision_groups"]; }
            private set { attributes["deprovision_groups"] = value; }
        }

        /// <summary>
        /// Method used for deprovisioning users.
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("deprovision_behavior")]
        public string DeprovisionBehavior
        {
            get { return (string)attributes["deprovision_behavior"]; }
            private set { attributes["deprovision_behavior"] = value; }
        }

        /// <summary>
        /// Comma-separated list of group names for groups to automatically add all auto-provisioned users to.
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("provision_group_default")]
        public string ProvisionGroupDefault
        {
            get { return (string)attributes["provision_group_default"]; }
            private set { attributes["provision_group_default"] = value; }
        }

        /// <summary>
        /// Comma-separated list of group names for groups (with optional wildcards) that will be excluded from auto-provisioning.
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("provision_group_exclusion")]
        public string ProvisionGroupExclusion
        {
            get { return (string)attributes["provision_group_exclusion"]; }
            private set { attributes["provision_group_exclusion"] = value; }
        }

        /// <summary>
        /// Comma-separated list of group names for groups (with optional wildcards) that will be auto-provisioned.
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("provision_group_inclusion")]
        public string ProvisionGroupInclusion
        {
            get { return (string)attributes["provision_group_inclusion"]; }
            private set { attributes["provision_group_inclusion"] = value; }
        }

        /// <summary>
        /// Comma or newline separated list of group names (with optional wildcards) to require membership for user provisioning.
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("provision_group_required")]
        public string ProvisionGroupRequired
        {
            get { return (string)attributes["provision_group_required"]; }
            private set { attributes["provision_group_required"] = value; }
        }

        /// <summary>
        /// Comma-separated list of group names whose members sign in with email_signup authentication instead of SSO. Applies when a directory sync adds a user to a listed group, or first includes a member who was added another way; adding a member any other way does not itself change how they sign in. A user who is no longer in any listed group returns to SSO.
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("provision_email_signup_groups")]
        public string ProvisionEmailSignupGroups
        {
            get { return (string)attributes["provision_email_signup_groups"]; }
            private set { attributes["provision_email_signup_groups"] = value; }
        }

        /// <summary>
        /// Comma-separated list of group names used to grant or remove Read-Only Site Admin access for users on this SSO provider. A directory sync that adds a user to a listed group, or first includes a member who was added another way, grants this access. When this list is nonempty, a directory sync that changes a user's groups and leaves them in no listed group removes it, including access granted manually. Directory syncs include SCIM requests from any provider on the site, LDAP syncs, and sign-ins that set the user's groups from the identity provider. Membership changes made any other way, including through the web app, API, SDKs, or CLI, do not affect administrator access.
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("provision_readonly_site_admin_groups")]
        public string ProvisionReadonlySiteAdminGroups
        {
            get { return (string)attributes["provision_readonly_site_admin_groups"]; }
            private set { attributes["provision_readonly_site_admin_groups"] = value; }
        }

        /// <summary>
        /// Comma-separated list of group names used to grant or remove Site Admin access for users on this SSO provider. A directory sync that adds a user to a listed group, or first includes a member who was added another way, grants this access. When this list is nonempty, a directory sync that changes a user's groups and leaves them in no listed group removes it, including access granted manually. Directory syncs include SCIM requests from any provider on the site, LDAP syncs, and sign-ins that set the user's groups from the identity provider. Membership changes made any other way, including through the web app, API, SDKs, or CLI, do not affect administrator access.
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("provision_site_admin_groups")]
        public string ProvisionSiteAdminGroups
        {
            get { return (string)attributes["provision_site_admin_groups"]; }
            private set { attributes["provision_site_admin_groups"] = value; }
        }

        /// <summary>
        /// Comma-separated list of group names whose members become Group Admins of that group when a directory sync adds them, or first includes them after they were added another way.
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("provision_group_admin_groups")]
        public string ProvisionGroupAdminGroups
        {
            get { return (string)attributes["provision_group_admin_groups"]; }
            private set { attributes["provision_group_admin_groups"] = value; }
        }

        /// <summary>
        /// The provision_attachments_permission field of a SsoStrategy object in the Files.com API.
        /// </summary>
        [JsonInclude]
        [JsonConverter(typeof(BooleanJsonConverter))]
        [JsonPropertyName("provision_attachments_permission")]
        public bool ProvisionAttachmentsPermission
        {
            get { return attributes["provision_attachments_permission"] == null ? false : (bool)attributes["provision_attachments_permission"]; }
            private set { attributes["provision_attachments_permission"] = value; }
        }

        /// <summary>
        /// Auto-provisioned users get WebDAV permission?
        /// </summary>
        [JsonInclude]
        [JsonConverter(typeof(BooleanJsonConverter))]
        [JsonPropertyName("provision_dav_permission")]
        public bool ProvisionDavPermission
        {
            get { return attributes["provision_dav_permission"] == null ? false : (bool)attributes["provision_dav_permission"]; }
            private set { attributes["provision_dav_permission"] = value; }
        }

        /// <summary>
        /// Auto-provisioned users get FTP permission?
        /// </summary>
        [JsonInclude]
        [JsonConverter(typeof(BooleanJsonConverter))]
        [JsonPropertyName("provision_ftp_permission")]
        public bool ProvisionFtpPermission
        {
            get { return attributes["provision_ftp_permission"] == null ? false : (bool)attributes["provision_ftp_permission"]; }
            private set { attributes["provision_ftp_permission"] = value; }
        }

        /// <summary>
        /// Auto-provisioned users get SFTP permission?
        /// </summary>
        [JsonInclude]
        [JsonConverter(typeof(BooleanJsonConverter))]
        [JsonPropertyName("provision_sftp_permission")]
        public bool ProvisionSftpPermission
        {
            get { return attributes["provision_sftp_permission"] == null ? false : (bool)attributes["provision_sftp_permission"]; }
            private set { attributes["provision_sftp_permission"] = value; }
        }

        /// <summary>
        /// Default time zone for auto provisioned users.
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("provision_time_zone")]
        public string ProvisionTimeZone
        {
            get { return (string)attributes["provision_time_zone"]; }
            private set { attributes["provision_time_zone"] = value; }
        }

        /// <summary>
        /// Default company for auto provisioned users.
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("provision_company")]
        public string ProvisionCompany
        {
            get { return (string)attributes["provision_company"]; }
            private set { attributes["provision_company"] = value; }
        }

        /// <summary>
        /// 2FA required setting for auto provisioned users. `use_system_setting` uses the site-wide setting, including SSO exemptions. `always_require` and `never_require` override the site-wide setting when user-level overrides are allowed.
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("provision_require_2fa")]
        public string ProvisionRequire2fa
        {
            get { return (string)attributes["provision_require_2fa"]; }
            private set { attributes["provision_require_2fa"] = value; }
        }

        /// <summary>
        /// File System layout to use for auto provisioned users.
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("provision_filesystem_layout")]
        public string ProvisionFilesystemLayout
        {
            get { return (string)attributes["provision_filesystem_layout"]; }
            private set { attributes["provision_filesystem_layout"] = value; }
        }

        /// <summary>
        /// URL-friendly, unique identifier for Azure SAML configuration
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("provider_identifier")]
        public string ProviderIdentifier
        {
            get { return (string)attributes["provider_identifier"]; }
            private set { attributes["provider_identifier"] = value; }
        }

        /// <summary>
        /// Base DN for looking up users in LDAP server
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("ldap_base_dn")]
        public string LdapBaseDn
        {
            get { return (string)attributes["ldap_base_dn"]; }
            private set { attributes["ldap_base_dn"] = value; }
        }

        /// <summary>
        /// Domain name that will be appended to LDAP usernames
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("ldap_domain")]
        public string LdapDomain
        {
            get { return (string)attributes["ldap_domain"]; }
            private set { attributes["ldap_domain"] = value; }
        }

        /// <summary>
        /// Should this strategy be displayed on the login page?
        /// </summary>
        [JsonInclude]
        [JsonConverter(typeof(BooleanJsonConverter))]
        [JsonPropertyName("display_on_login_page")]
        public bool DisplayOnLoginPage
        {
            get { return attributes["display_on_login_page"] == null ? false : (bool)attributes["display_on_login_page"]; }
            private set { attributes["display_on_login_page"] = value; }
        }

        /// <summary>
        /// Username domain that can publicly discover this SSO provider on this site. Set to null to turn off discovery.
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("public_sso_domain")]
        public string PublicSsoDomain
        {
            get { return (string)attributes["public_sso_domain"]; }
            private set { attributes["public_sso_domain"] = value; }
        }

        /// <summary>
        /// LDAP host. Changing this to a new host clears the saved LDAP password unless ldap_password is provided with the change.
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("ldap_host")]
        public string LdapHost
        {
            get { return (string)attributes["ldap_host"]; }
            private set { attributes["ldap_host"] = value; }
        }

        /// <summary>
        /// LDAP backup host. Changing this to a new host clears the saved LDAP password unless ldap_password is provided with the change.
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("ldap_host_2")]
        public string LdapHost2
        {
            get { return (string)attributes["ldap_host_2"]; }
            private set { attributes["ldap_host_2"] = value; }
        }

        /// <summary>
        /// LDAP backup host. Changing this to a new host clears the saved LDAP password unless ldap_password is provided with the change.
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("ldap_host_3")]
        public string LdapHost3
        {
            get { return (string)attributes["ldap_host_3"]; }
            private set { attributes["ldap_host_3"] = value; }
        }

        /// <summary>
        /// LDAP port. Changing this clears the saved LDAP password unless ldap_password is provided with the change.
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("ldap_port")]
        public Nullable<Int64> LdapPort
        {
            get { return (Nullable<Int64>)attributes["ldap_port"]; }
            private set { attributes["ldap_port"] = value; }
        }

        /// <summary>
        /// Use LDAP server settings for scheduled provisioning while using this SSO provider for authentication?
        /// </summary>
        [JsonInclude]
        [JsonConverter(typeof(BooleanJsonConverter))]
        [JsonPropertyName("ldap_provisioning_enabled")]
        public bool LdapProvisioningEnabled
        {
            get { return attributes["ldap_provisioning_enabled"] == null ? false : (bool)attributes["ldap_provisioning_enabled"]; }
            private set { attributes["ldap_provisioning_enabled"] = value; }
        }

        /// <summary>
        /// Use secure LDAP?
        /// </summary>
        [JsonInclude]
        [JsonConverter(typeof(BooleanJsonConverter))]
        [JsonPropertyName("ldap_secure")]
        public bool LdapSecure
        {
            get { return attributes["ldap_secure"] == null ? false : (bool)attributes["ldap_secure"]; }
            private set { attributes["ldap_secure"] = value; }
        }

        /// <summary>
        /// How to validate the LDAP server certificate. `require_match` validates the certificate chain and hostname; `allow_any` disables certificate validation.
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("ldap_server_certificate")]
        public string LdapServerCertificate
        {
            get { return (string)attributes["ldap_server_certificate"]; }
            private set { attributes["ldap_server_certificate"] = value; }
        }

        /// <summary>
        /// LDAP server type
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("ldap_type")]
        public string LdapType
        {
            get { return (string)attributes["ldap_type"]; }
            private set { attributes["ldap_type"] = value; }
        }

        /// <summary>
        /// Username for signing in to LDAP server.
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("ldap_username")]
        public string LdapUsername
        {
            get { return (string)attributes["ldap_username"]; }
            private set { attributes["ldap_username"] = value; }
        }

        /// <summary>
        /// LDAP username field
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("ldap_username_field")]
        public string LdapUsernameField
        {
            get { return (string)attributes["ldap_username_field"]; }
            private set { attributes["ldap_username_field"] = value; }
        }

        /// <summary>
        /// Synchronize provisioning data with the SSO remote server
        /// </summary>
        /// <param name="parameters">The operation takes no parameters besides id, which this object supplies.</param>
        public Task Sync(Dictionary<string, object> parameters)
        {
            return SyncCore(parameters, CancellationToken.None);
        }

        /// <summary>
        /// Synchronize provisioning data with the SSO remote server
        /// </summary>
        /// <param name="parameters">The operation takes no parameters besides id, which this object supplies.</param>
        /// <param name="cancellationToken">Stops the request.</param>
        public Task SyncAsync(Dictionary<string, object> parameters = null, CancellationToken cancellationToken = default)
        {
            return SyncCore(DictionaryUtil.Copy(parameters), cancellationToken);
        }


        private async Task SyncCore(Dictionary<string, object> parameters, CancellationToken cancellationToken)
        {
            parameters = parameters != null ? parameters : new Dictionary<string, object>();
            object parameterValue;
            if (!attributes.TryGetValue("id", out parameterValue) || parameterValue == null)
            {
                throw new MissingParameterException("The SsoStrategy has no id, which Sync needs", "id");
            }
            parameters["id"] = parameterValue;
            if (!parameters.TryGetValue("id", out parameterValue) || parameterValue == null)
            {
                throw new MissingParameterException("Parameter missing: id", "id");
            }
            if (parameters.TryGetValue("id", out parameterValue) && !(parameterValue is Nullable<Int64>))
            {
                throw new InvalidParameterException(parameterValue == null ? "Bad parameter: id is null, which cannot be sent" : "Bad parameter: id must be of type Nullable<Int64>", "id");
            }

            OperationContext context = new OperationContext(FilesClient.Bind(ref client), origin);
            // This operation's options, for its request and the objects it returns, unaffected by later SetOption calls.
            Dictionary<string, object> requestOptions = DictionaryUtil.Copy(options);
            await FilesClient.SendRequestAndDiscard(context, $"/sso_strategies/{System.Uri.EscapeDataString(parameters["id"].ToString())}/sync", System.Net.Http.HttpMethod.Post, parameters, requestOptions, cancellationToken);
            // This object's later operations go where this one went.
            origin = context.RelocatedOrigin;
        }



        /// <summary>
        /// Parameters:
        ///   cursor - string - Used for pagination.  When a list request has more records available, cursors are provided in the response headers `X-Files-Cursor-Next` and `X-Files-Cursor-Prev`.  Send one of those cursor value here to resume an existing list from the next available record.  Note: many of our SDKs have iterator methods that will automatically handle cursor-based pagination.
        ///   per_page - int64 - Number of records to show per page.  (Max: 10000, 1,000 or less is recommended).
        ///   sort_by - object - If set, sort records by the specified field in either `asc` or `desc` direction. Valid fields are .
        /// </summary>
        /// <param name="parameters">The operation's parameters listed in the summary, keyed by their API names.</param>
        /// <param name="options">Request options, such as api_key, session_id or workspace_id.</param>
        public static FilesList<SsoStrategy> List(

            Dictionary<string, object> parameters = null,
            Dictionary<string, object> options = null
        )
        {
            return ListCore(FilesClient.Instance, parameters, options);
        }

        /// <summary>
        /// Parameters:
        ///   cursor - string - Used for pagination.  When a list request has more records available, cursors are provided in the response headers `X-Files-Cursor-Next` and `X-Files-Cursor-Prev`.  Send one of those cursor value here to resume an existing list from the next available record.  Note: many of our SDKs have iterator methods that will automatically handle cursor-based pagination.
        ///   per_page - int64 - Number of records to show per page.  (Max: 10000, 1,000 or less is recommended).
        ///   sort_by - object - If set, sort records by the specified field in either `asc` or `desc` direction. Valid fields are .
        /// </summary>
        /// <param name="parameters">The operation's parameters listed in the summary, keyed by their API names.</param>
        /// <param name="options">Request options, such as api_key, session_id or workspace_id.</param>
        public static FilesList<SsoStrategy> All(

            Dictionary<string, object> parameters = null,
            Dictionary<string, object> options = null
        )
        {
            return List(parameters, options);
        }

        internal static FilesList<SsoStrategy> ListCore(
            FilesClient client,

            Dictionary<string, object> parameters,
            Dictionary<string, object> options
        )
        {
            parameters = parameters != null ? parameters : new Dictionary<string, object>();
            options = options != null ? options : new Dictionary<string, object>();
            object parameterValue;

            if (parameters.TryGetValue("cursor", out parameterValue) && !(parameterValue is string))
            {
                throw new InvalidParameterException(parameterValue == null ? "Bad parameter: cursor is null, which cannot be sent" : "Bad parameter: cursor must be of type string", "cursor");
            }
            if (parameters.TryGetValue("per_page", out parameterValue) && !(parameterValue is Nullable<Int64>))
            {
                throw new InvalidParameterException(parameterValue == null ? "Bad parameter: per_page is null, which cannot be sent" : "Bad parameter: per_page must be of type Nullable<Int64>", "per_page");
            }
            if (parameters.TryGetValue("sort_by", out parameterValue) && !(parameterValue is object))
            {
                throw new InvalidParameterException(parameterValue == null ? "Bad parameter: sort_by is null, which cannot be sent" : "Bad parameter: sort_by must be of type object", "sort_by");
            }

            return new FilesList<SsoStrategy>(client, $"/sso_strategies", System.Net.Http.HttpMethod.Get, parameters, options);
        }

        /// <summary>
        /// Parameters:
        ///   id (required) - int64 - Sso Strategy ID.
        /// </summary>
        /// <param name="id">Sso Strategy ID.</param>
        /// <param name="parameters">The operation takes no parameters besides id.</param>
        /// <param name="options">Request options, such as api_key, session_id or workspace_id.</param>
        public static Task<SsoStrategy> Find(
            Nullable<Int64> id,
            Dictionary<string, object> parameters = null,
            Dictionary<string, object> options = null
        )
        {
            return FindCore(OperationContext.OfDefaultClient(), id, parameters, options, CancellationToken.None);
        }

        /// <summary>
        /// Parameters:
        ///   id (required) - int64 - Sso Strategy ID.
        /// </summary>
        /// <param name="id">Sso Strategy ID.</param>
        /// <param name="parameters">The operation takes no parameters besides id.</param>
        /// <param name="options">Request options, such as api_key, session_id or workspace_id.</param>
        public static Task<SsoStrategy> Get(
            Nullable<Int64> id,
            Dictionary<string, object> parameters = null,
            Dictionary<string, object> options = null
        )
        {
            return Find(id, parameters, options);
        }

        internal static async Task<SsoStrategy> FindCore(
            OperationContext context,
            Nullable<Int64> id,
            Dictionary<string, object> parameters,
            Dictionary<string, object> options,
            CancellationToken cancellationToken
        )
        {
            parameters = parameters != null ? parameters : new Dictionary<string, object>();
            options = options != null ? options : new Dictionary<string, object>();
            object parameterValue;

            if (parameters.ContainsKey("id"))
            {
                parameters["id"] = id;
            }
            else
            {
                parameters.Add("id", id);
            }
            if (!parameters.TryGetValue("id", out parameterValue) || parameterValue == null)
            {
                throw new MissingParameterException("Parameter missing: id", "id");
            }
            if (parameters.TryGetValue("id", out parameterValue) && !(parameterValue is Nullable<Int64>))
            {
                throw new InvalidParameterException(parameterValue == null ? "Bad parameter: id is null, which cannot be sent" : "Bad parameter: id must be of type Nullable<Int64>", "id");
            }

            string responseJson = await FilesClient.SendStringRequest(context, $"/sso_strategies/{System.Uri.EscapeDataString(parameters["id"].ToString())}", System.Net.Http.HttpMethod.Get, parameters, options, cancellationToken);

            return JsonUtil.DeserializeModelResponse<SsoStrategy>(responseJson, context, options);
        }

        /// <summary>
        /// Synchronize provisioning data with the SSO remote server
        /// </summary>
        /// <param name="id">Sso Strategy ID.</param>
        /// <param name="parameters">The operation takes no parameters besides id.</param>
        /// <param name="options">Request options, such as api_key, session_id or workspace_id.</param>
        public static Task Sync(
            Nullable<Int64> id,
            Dictionary<string, object> parameters = null,
            Dictionary<string, object> options = null
        )
        {
            return SyncCore(OperationContext.OfDefaultClient(), id, parameters, options, CancellationToken.None);
        }

        internal static async Task SyncCore(
            OperationContext context,
            Nullable<Int64> id,
            Dictionary<string, object> parameters,
            Dictionary<string, object> options,
            CancellationToken cancellationToken
        )
        {
            parameters = parameters != null ? parameters : new Dictionary<string, object>();
            options = options != null ? options : new Dictionary<string, object>();
            object parameterValue;

            if (parameters.ContainsKey("id"))
            {
                parameters["id"] = id;
            }
            else
            {
                parameters.Add("id", id);
            }
            if (!parameters.TryGetValue("id", out parameterValue) || parameterValue == null)
            {
                throw new MissingParameterException("Parameter missing: id", "id");
            }
            if (parameters.TryGetValue("id", out parameterValue) && !(parameterValue is Nullable<Int64>))
            {
                throw new InvalidParameterException(parameterValue == null ? "Bad parameter: id is null, which cannot be sent" : "Bad parameter: id must be of type Nullable<Int64>", "id");
            }

            await FilesClient.SendRequestAndDiscard(context, $"/sso_strategies/{System.Uri.EscapeDataString(parameters["id"].ToString())}/sync", System.Net.Http.HttpMethod.Post, parameters, options, cancellationToken);
        }

    }
}