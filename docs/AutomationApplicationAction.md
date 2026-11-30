# FilesCom.Models.AutomationApplicationAction

## Example AutomationApplicationAction Object

```
{
  "application": {
    "key": "example",
    "name": "example",
    "brand": "example",
    "logo_url": "example"
  },
  "key": "example",
  "name": "example",
  "description": "example",
  "fingerprint": "example",
  "fields": [
    "example"
  ],
  "output": "example",
  "origins": [
    "example"
  ],
  "authentication": [
    "example"
  ]
}
```

* `application` / `Application`  (AutomationApplication): Application that provides the action.
* `key` / `Key`  (string): Stable action key within the application.
* `name` / `Name`  (string): Action display name.
* `description` / `Description`  (string): What the action does.
* `fingerprint` / `Fingerprint`  (string): Fingerprint of the action contract shown to the author.
* `fields` / `Fields`  (object[]): Normalized input fields.
* `output` / `Output`  (object): Normalized output schema.
* `origins` / `Origins`  (string[]): HTTPS origins supported by this action.
* `authentication` / `Authentication`  (object[]): Authentication types accepted by this action.
