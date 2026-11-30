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
    /// AutomationApplicationActionEntity model
    /// </summary>
    public class AutomationApplicationAction : IModel
    {
        private Dictionary<string, object> attributes;
        private Dictionary<string, object> options;
        /// <summary>
        /// Makes a AutomationApplicationAction with no attributes set and no options.
        /// </summary>
        public AutomationApplicationAction() : this(null, null) { }

        /// <summary>
        /// Makes a AutomationApplicationAction with copies of <paramref name="attributes"/>, keyed by their API names, and of
        /// <paramref name="options"/>. Later changes to the dictionaries do not change the object.
        /// </summary>
        /// <param name="attributes">The object's attributes, keyed by their API names. Null for none.</param>
        /// <param name="options">Request options, such as api_key, session_id or workspace_id.</param>
        public AutomationApplicationAction(Dictionary<string, object> attributes, Dictionary<string, object> options)
        {
            this.attributes = attributes != null ? new Dictionary<string, object>(attributes) : new Dictionary<string, object>();
            this.options = options != null ? new Dictionary<string, object>(options) : new Dictionary<string, object>();

            if (!this.attributes.ContainsKey("application"))
            {
                this.attributes.Add("application", null);
            }
            if (!this.attributes.ContainsKey("key"))
            {
                this.attributes.Add("key", null);
            }
            if (!this.attributes.ContainsKey("name"))
            {
                this.attributes.Add("name", null);
            }
            if (!this.attributes.ContainsKey("description"))
            {
                this.attributes.Add("description", null);
            }
            if (!this.attributes.ContainsKey("fingerprint"))
            {
                this.attributes.Add("fingerprint", null);
            }
            if (!this.attributes.ContainsKey("fields"))
            {
                this.attributes.Add("fields", new object[0]);
            }
            if (!this.attributes.ContainsKey("output"))
            {
                this.attributes.Add("output", null);
            }
            if (!this.attributes.ContainsKey("origins"))
            {
                this.attributes.Add("origins", new string[0]);
            }
            if (!this.attributes.ContainsKey("authentication"))
            {
                this.attributes.Add("authentication", new object[0]);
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
            this.options = options != null ? new Dictionary<string, object>(options) : new Dictionary<string, object>();
        }

        string IModel.Origin => null;

        IEnumerable<object> IModel.NestedModels
        {
            get { return new object[] { Application }; }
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
        /// Application that provides the action.
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("application")]
        public AutomationApplication Application
        {
            get { return (AutomationApplication)attributes["application"]; }
            private set { attributes["application"] = value; }
        }

        /// <summary>
        /// Stable action key within the application.
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("key")]
        public string Key
        {
            get { return (string)attributes["key"]; }
            private set { attributes["key"] = value; }
        }

        /// <summary>
        /// Action display name.
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("name")]
        public string Name
        {
            get { return (string)attributes["name"]; }
            private set { attributes["name"] = value; }
        }

        /// <summary>
        /// What the action does.
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("description")]
        public string Description
        {
            get { return (string)attributes["description"]; }
            private set { attributes["description"] = value; }
        }

        /// <summary>
        /// Fingerprint of the action contract shown to the author.
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("fingerprint")]
        public string Fingerprint
        {
            get { return (string)attributes["fingerprint"]; }
            private set { attributes["fingerprint"] = value; }
        }

        /// <summary>
        /// Normalized input fields.
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("fields")]
        public object[] Fields
        {
            get { return (object[])attributes["fields"]; }
            private set { attributes["fields"] = value; }
        }

        /// <summary>
        /// Normalized output schema.
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("output")]
        public object Output
        {
            get { return (object)attributes["output"]; }
            private set { attributes["output"] = value; }
        }

        /// <summary>
        /// HTTPS origins supported by this action.
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("origins")]
        public string[] Origins
        {
            get { return (string[])attributes["origins"]; }
            private set { attributes["origins"] = value; }
        }

        /// <summary>
        /// Authentication types accepted by this action.
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("authentication")]
        public object[] Authentication
        {
            get { return (object[])attributes["authentication"]; }
            private set { attributes["authentication"] = value; }
        }



    }
}