# FilesCom.Models.AutomationFormFillerPreview

## Example AutomationFormFillerPreview Object

```
{
  "id": 1,
  "workspace_id": 1,
  "mode": "example",
  "status": "example",
  "format": "example",
  "fields": [
    "example"
  ],
  "error": {
    "key": "example value"
  },
  "preview_url": "example",
  "created_at": "2000-01-01T01:00:00Z"
}
```

* `id` / `Id`  (Nullable<Int64>): Form Filler inspection or preview ID.
* `workspace_id` / `WorkspaceId`  (Nullable<Int64>): Workspace ID. `0` means the default workspace.
* `mode` / `Mode`  (string): Operation: inspect or preview.
* `status` / `Status`  (string): Status: pending, processing, completed, or failed.
* `format` / `Format`  (string): Template format: docx, xlsx, or pdf.
* `fields` / `Fields`  (object[]): Placeholders and block tags with their document locations, or named PDF fields with their types, options, and maximum text lengths.
* `error` / `Error`  (object): Failure type and message.
* `preview_url` / `PreviewUrl`  (string): Signed PDF preview URL valid for ten minutes.
* `created_at` / `CreatedAt`  (Nullable<DateTime>): Creation time. Records and generated files expire after 24 hours.
* `template_file` / `TemplateFile`  (string): DOCX, XLSX, or PDF template file path.
* `mapping_script` / `MappingScript`  (string): TransformScript mapping script. Required for PDF templates.
* `flatten_pdf` / `FlattenPdf`  (bool): Flatten filled PDF fields.
* `shrink_pdf_text` / `ShrinkPdfText`  (bool): Automatically size PDF text fields to fit their values.


---

## Show Automation Form Filler Preview

```
Task<AutomationFormFillerPreview> AutomationFormFillerPreview.Find(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task<AutomationFormFillerPreview> client.AutomationFormFillerPreviews.FindAsync(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `id` (Nullable<Int64>): Required - Automation Form Filler Preview ID.


---

## Create Automation Form Filler Preview

```
Task<AutomationFormFillerPreview> AutomationFormFillerPreview.Create(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task<AutomationFormFillerPreview> client.AutomationFormFillerPreviews.CreateAsync(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `mode` (string): Required - Operation: inspect or preview.
* `template_file` (string): Required - DOCX, XLSX, or PDF template file path.
* `mapping_script` (string): TransformScript mapping script. Required for PDF templates.
* `flatten_pdf` (bool): Flatten filled PDF fields.
* `shrink_pdf_text` (bool): Automatically size PDF text fields to fit their values.


---

## Save

```
await automationFormFillerPreview.SaveAsync(cancellationToken);
```

Creates the object on Files.com. It sends the attributes set on the object, in its constructor or with its properties, or changed in place, such as an element of an array, since it was made or last came from Files.com, and only those the operation takes, each in the form its parameter takes. When it succeeds, the object takes the attributes Files.com returns. `Save()` does the same without a cancellation token.
