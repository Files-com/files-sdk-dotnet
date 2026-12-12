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
    /// AutomationFormFillerPreviewEntity model
    /// </summary>
    public class AutomationFormFillerPreview : IModel, IJsonOnDeserialized
    {
        private Dictionary<string, object> attributes;
        private Dictionary<string, object> options;
        private FilesClient client;
        // Where this object's operations send their requests when not to its client's BaseUrl: the address of its
        // site's region, where an operation moved. Null for BaseUrl.
        private string origin;
        // The names of the attributes set on this object, by its constructor or its properties, since it was made
        // or last came from Files.com. SaveAsync sends these, never the defaults of attributes nobody set.
        private readonly HashSet<string> unsaved = new HashSet<string>();
        /// <summary>
        /// Makes a AutomationFormFillerPreview with no attributes set and no options.
        /// </summary>
        public AutomationFormFillerPreview() : this(null, null) { }

        /// <summary>
        /// Makes a AutomationFormFillerPreview with copies of <paramref name="attributes"/>, keyed by their API names, and of
        /// <paramref name="options"/>. Later changes to the dictionaries do not change the object.
        /// </summary>
        /// <param name="attributes">The object's attributes, keyed by their API names. Null for none.</param>
        /// <param name="options">Request options, such as api_key, session_id or workspace_id.</param>
        public AutomationFormFillerPreview(Dictionary<string, object> attributes, Dictionary<string, object> options)
        {
            this.attributes = attributes != null ? new Dictionary<string, object>(attributes) : new Dictionary<string, object>();
            this.options = options != null ? new Dictionary<string, object>(options) : new Dictionary<string, object>();
            unsaved.UnionWith(this.attributes.Keys);

            if (!this.attributes.ContainsKey("id"))
            {
                this.attributes.Add("id", null);
            }
            if (!this.attributes.ContainsKey("workspace_id"))
            {
                this.attributes.Add("workspace_id", null);
            }
            if (!this.attributes.ContainsKey("mode"))
            {
                this.attributes.Add("mode", null);
            }
            if (!this.attributes.ContainsKey("status"))
            {
                this.attributes.Add("status", null);
            }
            if (!this.attributes.ContainsKey("format"))
            {
                this.attributes.Add("format", null);
            }
            if (!this.attributes.ContainsKey("fields"))
            {
                this.attributes.Add("fields", new object[0]);
            }
            if (!this.attributes.ContainsKey("error"))
            {
                this.attributes.Add("error", null);
            }
            if (!this.attributes.ContainsKey("preview_url"))
            {
                this.attributes.Add("preview_url", null);
            }
            if (!this.attributes.ContainsKey("created_at"))
            {
                this.attributes.Add("created_at", null);
            }
            if (!this.attributes.ContainsKey("template_file"))
            {
                this.attributes.Add("template_file", null);
            }
            if (!this.attributes.ContainsKey("mapping_script"))
            {
                this.attributes.Add("mapping_script", null);
            }
            if (!this.attributes.ContainsKey("flatten_pdf"))
            {
                this.attributes.Add("flatten_pdf", false);
            }
            if (!this.attributes.ContainsKey("shrink_pdf_text"))
            {
                this.attributes.Add("shrink_pdf_text", false);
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

        // What is read from JSON, such as a response from Files.com, is not waiting to be saved.
        void IJsonOnDeserialized.OnDeserialized()
        {
            unsaved.Clear();
        }


        /// <summary>
        /// Form Filler inspection or preview ID.
        /// </summary>
        [JsonPropertyName("id")]
        public Nullable<Int64> Id
        {
            get { return (Nullable<Int64>)attributes["id"]; }
            set { attributes["id"] = value; unsaved.Add("id"); }
        }

        /// <summary>
        /// Workspace ID. `0` means the default workspace.
        /// </summary>
        [JsonPropertyName("workspace_id")]
        public Nullable<Int64> WorkspaceId
        {
            get { return (Nullable<Int64>)attributes["workspace_id"]; }
            set { attributes["workspace_id"] = value; unsaved.Add("workspace_id"); }
        }

        /// <summary>
        /// Operation: inspect or preview.
        /// </summary>
        [JsonPropertyName("mode")]
        public string Mode
        {
            get { return (string)attributes["mode"]; }
            set { attributes["mode"] = value; unsaved.Add("mode"); }
        }

        /// <summary>
        /// Status: pending, processing, completed, or failed.
        /// </summary>
        [JsonPropertyName("status")]
        public string Status
        {
            get { return (string)attributes["status"]; }
            set { attributes["status"] = value; unsaved.Add("status"); }
        }

        /// <summary>
        /// Template format: docx, xlsx, or pdf.
        /// </summary>
        [JsonPropertyName("format")]
        public string Format
        {
            get { return (string)attributes["format"]; }
            set { attributes["format"] = value; unsaved.Add("format"); }
        }

        /// <summary>
        /// Placeholders and block tags with their document locations, or named PDF fields with their types, options, and maximum text lengths.
        /// </summary>
        [JsonPropertyName("fields")]
        public object[] Fields
        {
            get { return (object[])attributes["fields"]; }
            set { attributes["fields"] = value; unsaved.Add("fields"); }
        }

        /// <summary>
        /// Failure type and message.
        /// </summary>
        [JsonPropertyName("error")]
        public object Error
        {
            get { return (object)attributes["error"]; }
            set { attributes["error"] = value; unsaved.Add("error"); }
        }

        /// <summary>
        /// Signed PDF preview URL valid for ten minutes.
        /// </summary>
        [JsonPropertyName("preview_url")]
        public string PreviewUrl
        {
            get { return (string)attributes["preview_url"]; }
            set { attributes["preview_url"] = value; unsaved.Add("preview_url"); }
        }

        /// <summary>
        /// Creation time. Records and generated files expire after 24 hours.
        /// </summary>
        [JsonInclude]
        [JsonPropertyName("created_at")]
        public Nullable<DateTime> CreatedAt
        {
            get { return (Nullable<DateTime>)attributes["created_at"]; }
            private set { attributes["created_at"] = value; }
        }

        /// <summary>
        /// DOCX, XLSX, or PDF template file path.
        /// </summary>
        [JsonPropertyName("template_file")]
        public string TemplateFile
        {
            get { return (string)attributes["template_file"]; }
            set { attributes["template_file"] = value; unsaved.Add("template_file"); }
        }

        /// <summary>
        /// TransformScript mapping script. Required for PDF templates.
        /// </summary>
        [JsonPropertyName("mapping_script")]
        public string MappingScript
        {
            get { return (string)attributes["mapping_script"]; }
            set { attributes["mapping_script"] = value; unsaved.Add("mapping_script"); }
        }

        /// <summary>
        /// Flatten filled PDF fields.
        /// </summary>
        [JsonConverter(typeof(BooleanJsonConverter))]
        [JsonPropertyName("flatten_pdf")]
        public bool FlattenPdf
        {
            get { return attributes["flatten_pdf"] == null ? false : (bool)attributes["flatten_pdf"]; }
            set { attributes["flatten_pdf"] = value; unsaved.Add("flatten_pdf"); }
        }

        /// <summary>
        /// Automatically size PDF text fields to fit their values.
        /// </summary>
        [JsonConverter(typeof(BooleanJsonConverter))]
        [JsonPropertyName("shrink_pdf_text")]
        public bool ShrinkPdfText
        {
            get { return attributes["shrink_pdf_text"] == null ? false : (bool)attributes["shrink_pdf_text"]; }
            set { attributes["shrink_pdf_text"] = value; unsaved.Add("shrink_pdf_text"); }
        }


        private static readonly string[] CreateParameterNames = { "mode", "template_file", "mapping_script", "flatten_pdf", "shrink_pdf_text" };

        /// <summary>
        /// Same as <see cref="SaveAsync"/>, without a cancellation token.
        /// </summary>
        public Task Save()
        {
            return SaveAsync(CancellationToken.None);
        }

        /// <summary>
        /// Creates this AutomationFormFillerPreview on Files.com.
        /// It sends the attributes set on this object, in its constructor or with its properties, or changed in place,
        /// such as an element of an array, since it was made or last came from Files.com, of those that operation
        /// takes; it sends no other attributes, and no defaults. Each goes in the form its parameter takes, such as a
        /// DateTime as ISO 8601 text. When it succeeds, this object takes the attributes Files.com returns.
        /// </summary>
        /// <param name="cancellationToken">Stops the request.</param>
        public async Task SaveAsync(CancellationToken cancellationToken = default)
        {
            if (this.attributes["id"] != null)
            {
                throw new NotImplementedException("The AutomationFormFillerPreview object doesn't support updates.");
            }
            AutomationFormFillerPreview created = await AutomationFormFillerPreview.CreateCore(new OperationContext(FilesClient.Bind(ref client), origin), AttributesToSave(CreateParameterNames), DictionaryUtil.Copy(this.options), cancellationToken);
            Refresh(created.getAttributes());
            origin = ((IModel)created).Origin;
        }

        // The attributes set or changed on this object since it was made or last came from Files.com, of those named
        // in parameterNames: the parameters of the operation that saves it.
        private Dictionary<string, object> AttributesToSave(string[] parameterNames)
        {
            Dictionary<string, object> toSave = new Dictionary<string, object>();
            foreach (string name in parameterNames)
            {
                if (unsaved.Contains(name))
                {
                    toSave[name] = attributes[name];
                }
            }
            return toSave;
        }

        // Takes the attributes Files.com returned for this object after saving or updating it, which the response's
        // reading has already checked is an object. Its client and options stay as they are.
        private void Refresh(Dictionary<string, object> saved)
        {
            attributes = saved;
            unsaved.Clear();
        }

        /// <summary>
        /// Parameters:
        ///   id (required) - int64 - Automation Form Filler Preview ID.
        /// </summary>
        /// <param name="id">Automation Form Filler Preview ID.</param>
        /// <param name="parameters">The operation takes no parameters besides id.</param>
        /// <param name="options">Request options, such as api_key, session_id or workspace_id.</param>
        public static Task<AutomationFormFillerPreview> Find(
            Nullable<Int64> id,
            Dictionary<string, object> parameters = null,
            Dictionary<string, object> options = null
        )
        {
            return FindCore(OperationContext.OfDefaultClient(), id, parameters, options, CancellationToken.None);
        }

        /// <summary>
        /// Parameters:
        ///   id (required) - int64 - Automation Form Filler Preview ID.
        /// </summary>
        /// <param name="id">Automation Form Filler Preview ID.</param>
        /// <param name="parameters">The operation takes no parameters besides id.</param>
        /// <param name="options">Request options, such as api_key, session_id or workspace_id.</param>
        public static Task<AutomationFormFillerPreview> Get(
            Nullable<Int64> id,
            Dictionary<string, object> parameters = null,
            Dictionary<string, object> options = null
        )
        {
            return Find(id, parameters, options);
        }

        internal static async Task<AutomationFormFillerPreview> FindCore(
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

            string responseJson = await FilesClient.SendStringRequest(context, $"/automation_form_filler_previews/{System.Uri.EscapeDataString(parameters["id"].ToString())}", System.Net.Http.HttpMethod.Get, parameters, options, cancellationToken);

            return JsonUtil.DeserializeModelResponse<AutomationFormFillerPreview>(responseJson, context, options);
        }

        /// <summary>
        /// Parameters:
        ///   mode (required) - string - Operation: inspect or preview.
        ///   template_file (required) - string - DOCX, XLSX, or PDF template file path.
        ///   mapping_script - string - TransformScript mapping script. Required for PDF templates.
        ///   flatten_pdf - boolean - Flatten filled PDF fields.
        ///   shrink_pdf_text - boolean - Automatically size PDF text fields to fit their values.
        /// </summary>
        /// <param name="parameters">The operation's parameters listed in the summary, keyed by their API names.</param>
        /// <param name="options">Request options, such as api_key, session_id or workspace_id.</param>
        public static Task<AutomationFormFillerPreview> Create(

            Dictionary<string, object> parameters = null,
            Dictionary<string, object> options = null
        )
        {
            return CreateCore(OperationContext.OfDefaultClient(), parameters, options, CancellationToken.None);
        }

        internal static async Task<AutomationFormFillerPreview> CreateCore(
            OperationContext context,

            Dictionary<string, object> parameters,
            Dictionary<string, object> options,
            CancellationToken cancellationToken
        )
        {
            parameters = parameters != null ? parameters : new Dictionary<string, object>();
            options = options != null ? options : new Dictionary<string, object>();
            object parameterValue;

            if (!parameters.TryGetValue("mode", out parameterValue) || parameterValue == null)
            {
                throw new MissingParameterException("Parameter missing: mode", "mode");
            }
            if (!parameters.TryGetValue("template_file", out parameterValue) || parameterValue == null)
            {
                throw new MissingParameterException("Parameter missing: template_file", "template_file");
            }
            if (parameters.TryGetValue("mode", out parameterValue) && !(parameterValue is string))
            {
                throw new InvalidParameterException(parameterValue == null ? "Bad parameter: mode is null, which cannot be sent" : "Bad parameter: mode must be of type string", "mode");
            }
            if (parameters.TryGetValue("template_file", out parameterValue) && !(parameterValue is string))
            {
                throw new InvalidParameterException(parameterValue == null ? "Bad parameter: template_file is null, which cannot be sent" : "Bad parameter: template_file must be of type string", "template_file");
            }
            if (parameters.TryGetValue("mapping_script", out parameterValue) && !(parameterValue is string))
            {
                throw new InvalidParameterException(parameterValue == null ? "Bad parameter: mapping_script is null, which cannot be sent" : "Bad parameter: mapping_script must be of type string", "mapping_script");
            }
            if (parameters.TryGetValue("flatten_pdf", out parameterValue) && !(parameterValue is bool))
            {
                throw new InvalidParameterException(parameterValue == null ? "Bad parameter: flatten_pdf is null, which cannot be sent" : "Bad parameter: flatten_pdf must be of type bool", "flatten_pdf");
            }
            if (parameters.TryGetValue("shrink_pdf_text", out parameterValue) && !(parameterValue is bool))
            {
                throw new InvalidParameterException(parameterValue == null ? "Bad parameter: shrink_pdf_text is null, which cannot be sent" : "Bad parameter: shrink_pdf_text must be of type bool", "shrink_pdf_text");
            }

            string responseJson = await FilesClient.SendStringRequest(context, $"/automation_form_filler_previews", System.Net.Http.HttpMethod.Post, parameters, options, cancellationToken);

            return JsonUtil.DeserializeModelResponse<AutomationFormFillerPreview>(responseJson, context, options);
        }

    }
}