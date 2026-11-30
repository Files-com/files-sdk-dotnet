# FilesCom.Models.Automation

## Example Automation Object

```
{
  "id": 1,
  "workspace_id": 1,
  "always_serialize_jobs": true,
  "always_overwrite_size_matching_files": true,
  "automation": "create_folder",
  "converted_automation_id": 1,
  "deleted": true,
  "description": "example",
  "definition": {
    "schema_version": 1,
    "nodes": [
      {
        "id": "trigger",
        "type": "trigger_manual"
      },
      {
        "id": "create_reports",
        "type": "create_folder",
        "config": {
          "destinations": [
            "reports/"
          ]
        }
      }
    ],
    "edges": [
      {
        "from": "trigger",
        "to": "create_reports"
      }
    ]
  },
  "application_actions": "example",
  "destination_replace_from": "example",
  "destination_replace_to": "example",
  "destinations": [
    "destination"
  ],
  "disabled": true,
  "exclude_pattern": "path/to/exclude/*",
  "import_urls": [
    {
      "name": "users.json",
      "url": "https://example.com/users",
      "method": "post",
      "headers": {
        "Content-Type": "application/json"
      },
      "content": {
        "group": "support"
      }
    }
  ],
  "inbound_email_address": "example-automation-abc123@inbox.files.com",
  "flatten_destination_structure": true,
  "group_ids": [
    1,
    2
  ],
  "ignore_locked_folders": true,
  "interval": "week",
  "last_modified_at": "2000-01-01T01:00:00Z",
  "legacy_folder_matching": false,
  "name": "example",
  "original_automation_id": 1,
  "overwrite_files": true,
  "path": "example",
  "path_time_zone": "Eastern Time (US & Canada)",
  "version": 1,
  "recurring_day": 25,
  "recurring_days": [
    1,
    15
  ],
  "schedule_id": 1,
  "retry_on_failure_interval_in_minutes": 60,
  "retry_on_failure_number_of_attempts": 10,
  "schedule": {
    "days_of_week": [
      0,
      2,
      4
    ],
    "times_of_day": [
      "06:30",
      "14:30"
    ],
    "time_zone": "Eastern Time (US & Canada)"
  },
  "human_readable_schedule": "Triggered every Monday, Wednesday at 6:30 AM,\n  2:30 PM Eastern Time (US & Canada) TZ",
  "schedule_days_of_week": [
    0,
    2,
    4
  ],
  "schedule_interval_minutes": 15,
  "schedule_times_of_day": [
    "06:30",
    "14:30"
  ],
  "schedule_time_zone": "Eastern Time (US & Canada)",
  "source": "example",
  "shared_trigger_user_ids": [
    1
  ],
  "shared_trigger_group_ids": [
    1
  ],
  "shared_trigger_partner_ids": [
    1
  ],
  "sync_ids": [
    1,
    2
  ],
  "trigger_actions": [
    "create"
  ],
  "trigger": "daily",
  "user_id": 1,
  "user_ids": [
    1,
    2
  ],
  "value": {
    "limit": "1"
  },
  "webhook_url": "https://app.files.com/api/webhooks/abc123",
  "holiday_region": "us_dc"
}
```

* `id` / `Id`  (Nullable<Int64>): Automation ID
* `workspace_id` / `WorkspaceId`  (Nullable<Int64>): Workspace ID
* `always_serialize_jobs` / `AlwaysSerializeJobs`  (bool): Ordinarily, we will allow automation runs to run in parallel for non-scheduled automations. If this flag is `true` we will force automation runs to be serialized (run one at a time, one after another). This can resolve some issues with race conditions on remote systems at the cost of some performance.
* `always_overwrite_size_matching_files` / `AlwaysOverwriteSizeMatchingFiles`  (bool): Ordinarily, files with identical size in the source and destination will be skipped from copy operations to prevent wasted transfer.  If this flag is `true` we will overwrite the destination file always.  Note that this may cause large amounts of wasted transfer usage.  This setting has no effect unless `overwrite_files` is also set to `true`.
* `automation` / `AutomationType`  (string): Automation type
* `converted_automation_id` / `ConvertedAutomationId`  (Nullable<Int64>): ID of this v1 Automation's converted v2 copy, when present.
* `deleted` / `Deleted`  (bool): Indicates if the automation has been deleted.
* `description` / `Description`  (string): Description for the this Automation.
* `definition` / `Definition`  (object): Automation v2 graph definition.
* `application_actions` / `ApplicationActions`  (object): Normalized application action metadata keyed by pinned action fingerprint.
* `destination_replace_from` / `DestinationReplaceFrom`  (string): If set, this string in the destination path will be replaced with the value in `destination_replace_to`.
* `destination_replace_to` / `DestinationReplaceTo`  (string): If set, this string will replace the value `destination_replace_from` in the destination filename. You can use special patterns here.
* `destinations` / `Destinations`  (string[]): Destination Paths
* `disabled` / `Disabled`  (bool): If true, this automation will not run.
* `exclude_pattern` / `ExcludePattern`  (string): If set, this glob pattern will exclude files from the automation. Supports globs, except on remote mounts.
* `import_urls` / `ImportUrls`  (object[]): List of URLs to be imported and names to be used.
* `inbound_email_address` / `InboundEmailAddress`  (string): If trigger is `email`, this is the address that triggers the Automation.
* `flatten_destination_structure` / `FlattenDestinationStructure`  (bool): Normally copy and move automations that use globs will implicitly preserve the source folder structure in the destination.  If this flag is `true`, the source folder structure will be flattened in the destination.  This is useful for copying or moving files from multiple folders into a single destination folder.
* `group_ids` / `GroupIds`  (Nullable<Int64>[]): IDs of Groups for the Automation (i.e. who to Request File from)
* `ignore_locked_folders` / `IgnoreLockedFolders`  (bool): If true, the Lock Folders behavior will be disregarded for automated actions.
* `interval` / `Interval`  (string): If trigger is `daily`, this specifies how often to run this automation.  One of: `day`, `week`, `week_end`, `month`, `month_end`, `quarter`, `quarter_end`, `year`, `year_end`
* `last_modified_at` / `LastModifiedAt`  (Nullable<DateTime>): Time when automation was last modified. Does not change for name or description updates.
* `legacy_folder_matching` / `LegacyFolderMatching`  (bool): If `true`, use the legacy behavior for this automation, where it can operate on folders in addition to just files.  This behavior no longer works and should not be used.
* `name` / `Name`  (string): Name for this automation.
* `original_automation_id` / `OriginalAutomationId`  (Nullable<Int64>): ID of the retained v1 Automation for a converted Automation. Re-enable that v1 Automation to pause this copy and revert the conversion.
* `overwrite_files` / `OverwriteFiles`  (bool): If true, existing files will be overwritten with new files on Move/Copy automations.  Note: by default files will not be overwritten on Copy automations if they appear to be the same file size as the newly incoming file.  Use the `always_overwrite_size_matching_files` option in conjunction with `overwrite_files` to override this behavior and overwrite files no matter what.
* `path` / `Path`  (string): Path on which this Automation runs.  Supports globs, except on remote mounts. This must be slash-delimited, but it must neither start nor end with a slash. Maximum of 5000 characters.
* `path_time_zone` / `PathTimeZone`  (string): Timezone to use when rendering timestamps in paths.
* `version` / `Version`  (Nullable<Int64>): Current Automation v2 definition version.
* `recurring_day` / `RecurringDay`  (Nullable<Int64>): If trigger type is `daily`, this specifies a day number to run in one of the supported intervals: `week`, `month`, `quarter`, `year`.
* `recurring_days` / `RecurringDays`  (Nullable<Int64>[]): If trigger type is `daily`, this specifies one or more day numbers to run in one of the supported intervals: `week`, `month`, `quarter`, `year`.
* `schedule_id` / `ScheduleId`  (Nullable<Int64>): If trigger is `custom_schedule`, the reusable Schedule used instead of the automation's schedule fields.
* `retry_on_failure_interval_in_minutes` / `RetryOnFailureIntervalInMinutes`  (Nullable<Int64>): If the Automation fails, retry at this interval (in minutes).  Acceptable values are 5 through 1440 (one day).  Set to null to disable.
* `retry_on_failure_number_of_attempts` / `RetryOnFailureNumberOfAttempts`  (Nullable<Int64>): If the Automation fails, retry at most this many times.  Maximum allowed value: 10.  Set to null to disable.
* `schedule` / `Schedule`  (object): If trigger is `custom_schedule`, Custom schedule description for when the automation should be run in json format.
* `human_readable_schedule` / `HumanReadableSchedule`  (string): If trigger is `custom_schedule` or `daily` with times, Human readable schedule description for when the automation should be run.
* `schedule_days_of_week` / `ScheduleDaysOfWeek`  (Nullable<Int64>[]): If trigger is `custom_schedule`, Custom schedule description for when the automation should be run. 0 is Sunday, 1 is Monday, etc.
* `schedule_interval_minutes` / `ScheduleIntervalMinutes`  (Nullable<Int64>): Run every N minutes (1–59, subject to the Site plan minimum). Use by itself with `custom_schedule`. For v2 Automations, set this field in the Scheduled trigger's definition.
* `schedule_times_of_day` / `ScheduleTimesOfDay`  (string[]): Times of day to run in HH:MM format (24-hour). For `custom_schedule`, run at these times on specified days of week. For `daily`, run at these times on the scheduled interval date.
* `schedule_time_zone` / `ScheduleTimeZone`  (string): Time zone for the schedule. If not set, times are interpreted as UTC.
* `source` / `Source`  (string): Source path/glob.  See Automation docs for exact description, but this is used to filter for files in the `path` to find files to operate on. Supports globs, except on remote mounts.
* `shared_trigger_user_ids` / `SharedTriggerUserIds`  (Nullable<Int64>[]): Users who can start this Shared Workflow.
* `shared_trigger_group_ids` / `SharedTriggerGroupIds`  (Nullable<Int64>[]): Groups whose members can start this Shared Workflow.
* `shared_trigger_partner_ids` / `SharedTriggerPartnerIds`  (Nullable<Int64>[]): Partners whose users can start this Shared Workflow.
* `sync_ids` / `SyncIds`  (Nullable<Int64>[]): IDs of Syncs to run by this Automation.
* `trigger_actions` / `TriggerActions`  (string[]): If trigger is `action`, this is the list of action types on which to trigger the automation. Valid actions are create, copy, move, archived_delete, update, read, destroy
* `trigger` / `Trigger`  (string): How this automation is triggered to run.
* `user_id` / `UserId`  (Nullable<Int64>): User ID of the Automation's creator.
* `user_ids` / `UserIds`  (Nullable<Int64>[]): IDs of Users for the Automation (i.e. who to Request File from)
* `value` / `Value`  (object): A Hash of attributes specific to the automation type.
* `webhook_url` / `WebhookUrl`  (string): If trigger is `webhook`, this is the URL to start the Automation. For a v2 webhook configured to upload a file, POST multipart form data with a single `file` part or send a raw body with the `X-Files-Filename` header. A JSON body is saved as `payload.json` when the header is omitted.
* `holiday_region` / `HolidayRegion`  (string): Skip the automation if there is a formal, observed holiday for this region.


---

## List Automations

```
FilesList<Automation> Automation.List(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials:

```
FilesList<Automation> client.Automations.List(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

### Parameters

* `cursor` (string): Used for pagination.  When a list request has more records available, cursors are provided in the response headers `X-Files-Cursor-Next` and `X-Files-Cursor-Prev`.  Send one of those cursor value here to resume an existing list from the next available record.  Note: many of our SDKs have iterator methods that will automatically handle cursor-based pagination.
* `per_page` (Nullable<Int64>): Number of records to show per page.  (Max: 10000, 1,000 or less is recommended).
* `sort_by` (object): If set, sort records by the specified field in either `asc` or `desc` direction. Valid fields are `workspace_id`, `name`, `automation`, `last_modified_at` or `disabled`.
* `filter` (object): If set, return records where the specified field is equal to the supplied value. Valid fields are `disabled`, `last_modified_at`, `workspace_id` or `automation`. Valid field combinations are `[ disabled, last_modified_at ]`, `[ workspace_id, disabled ]`, `[ disabled, automation ]`, `[ workspace_id, last_modified_at ]`, `[ automation, last_modified_at ]`, `[ workspace_id, automation ]`, `[ workspace_id, disabled, last_modified_at ]`, `[ disabled, automation, last_modified_at ]`, `[ workspace_id, disabled, automation ]`, `[ workspace_id, automation, last_modified_at ]` or `[ workspace_id, disabled, automation, last_modified_at ]`.
* `filter_gt` (object): If set, return records where the specified field is greater than the supplied value. Valid fields are `last_modified_at`.
* `filter_gteq` (object): If set, return records where the specified field is greater than or equal the supplied value. Valid fields are `last_modified_at`.
* `filter_lt` (object): If set, return records where the specified field is less than the supplied value. Valid fields are `last_modified_at`.
* `filter_lteq` (object): If set, return records where the specified field is less than or equal the supplied value. Valid fields are `last_modified_at`.


---

## Show Automation

```
Task<Automation> Automation.Find(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task<Automation> client.Automations.FindAsync(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `id` (Nullable<Int64>): Required - Automation ID.


---

## List actions available for an Automation application

```
FilesList<AutomationApplicationAction> Automation.ListApplicationActions(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials:

```
FilesList<AutomationApplicationAction> client.Automations.ListApplicationActions(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

### Parameters

* `cursor` (string): Used for pagination.  When a list request has more records available, cursors are provided in the response headers `X-Files-Cursor-Next` and `X-Files-Cursor-Prev`.  Send one of those cursor value here to resume an existing list from the next available record.  Note: many of our SDKs have iterator methods that will automatically handle cursor-based pagination.
* `per_page` (Nullable<Int64>): Number of records to show per page.  (Max: 10000, 1,000 or less is recommended).
* `application_key` (string): Required - Application key returned by the Automation applications list.


---

## List applications available in the Automation builder

```
FilesList<AutomationApplication> Automation.ListApplications(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials:

```
FilesList<AutomationApplication> client.Automations.ListApplications(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

### Parameters

* `cursor` (string): Used for pagination.  When a list request has more records available, cursors are provided in the response headers `X-Files-Cursor-Next` and `X-Files-Cursor-Prev`.  Send one of those cursor value here to resume an existing list from the next available record.  Note: many of our SDKs have iterator methods that will automatically handle cursor-based pagination.
* `per_page` (Nullable<Int64>): Number of records to show per page.  (Max: 10000, 1,000 or less is recommended).


---

## Show the Automation v2 authoring schema and active node catalog

```
Task<AutomationAuthoringSchema> Automation.GetAuthoringSchema(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task<AutomationAuthoringSchema> client.Automations.GetAuthoringSchemaAsync(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```


---

## Create Automation

```
Task<Automation> Automation.Create(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task<Automation> client.Automations.CreateAsync(
    
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `source` (string): Source path/glob.  See Automation docs for exact description, but this is used to filter for files in the `path` to find files to operate on. Supports globs, except on remote mounts.
* `destinations` (string[]): A list of destination paths. Use a trailing slash for folder destinations and omit it for file destinations.
* `destination_replace_from` (string): If set, this string in the destination path will be replaced with the value in `destination_replace_to`.
* `destination_replace_to` (string): If set, this string will replace the value `destination_replace_from` in the destination filename. You can use special patterns here.
* `interval` (string): How often to run this automation? One of: `day`, `week`, `week_end`, `month`, `month_end`, `quarter`, `quarter_end`, `year`, `year_end`
* `path` (string): Path on which this Automation runs.  Supports globs, except on remote mounts.
* `sync_ids` (string): A list of sync IDs the automation is associated with. If sent as a string, it should be comma-delimited.
* `user_ids` (string): A list of user IDs the automation is associated with. If sent as a string, it should be comma-delimited.
* `group_ids` (string): A list of group IDs the automation is associated with. If sent as a string, it should be comma-delimited.
* `schedule_id` (Nullable<Int64>): If trigger is `custom_schedule`, the reusable Schedule used instead of the automation's schedule fields.
* `shared_trigger_user_ids` (Nullable<Int64>[]): Users who can start this Shared Workflow.
* `shared_trigger_group_ids` (Nullable<Int64>[]): Groups whose members can start this Shared Workflow.
* `shared_trigger_partner_ids` (Nullable<Int64>[]): Partners whose users can start this Shared Workflow.
* `schedule_days_of_week` (Nullable<Int64>[]): If trigger is `custom_schedule` without `schedule_id`, a list of days of the week to run this automation. 0 is Sunday, 1 is Monday, etc.
* `schedule_interval_minutes` (Nullable<Int64>): Run every N minutes (1–59, subject to the Site plan minimum). Use by itself with `custom_schedule`. For v2 Automations, set this field in the Scheduled trigger's definition.
* `schedule_times_of_day` (string[]): Times of day to run in HH:MM format (24-hour). Required for `custom_schedule` without `schedule_id` or `schedule_interval_minutes`. For `daily` triggers, the default is midnight UTC.
* `schedule_time_zone` (string): Time zone for schedule fields. Optional for `custom_schedule` without `schedule_id` and for `daily`. If not set, times are interpreted as UTC.
* `holiday_region` (string): Skip automation on holidays in this region. Optional for `custom_schedule` without `schedule_id` and for `daily`.
* `always_overwrite_size_matching_files` (bool): Ordinarily, files with identical size in the source and destination will be skipped from copy operations to prevent wasted transfer.  If this flag is `true` we will overwrite the destination file always.  Note that this may cause large amounts of wasted transfer usage.  This setting has no effect unless `overwrite_files` is also set to `true`.
* `always_serialize_jobs` (bool): Ordinarily, we will allow automation runs to run in parallel for non-scheduled automations. If this flag is `true` we will force automation runs to be serialized (run one at a time, one after another). This can resolve some issues with race conditions on remote systems at the cost of some performance.
* `description` (string): Description for the this Automation.
* `definition` (object): Automation v2 graph definition.
* `disabled` (bool): If true, this automation will not run.
* `exclude_pattern` (string): If set, this glob pattern will exclude files from the automation. Supports globs, except on remote mounts.
* `import_urls` (object[]): List of URLs to be imported and names to be used.
* `flatten_destination_structure` (bool): Normally copy and move automations that use globs will implicitly preserve the source folder structure in the destination.  If this flag is `true`, the source folder structure will be flattened in the destination.  This is useful for copying or moving files from multiple folders into a single destination folder.
* `ignore_locked_folders` (bool): If true, the Lock Folders behavior will be disregarded for automated actions.
* `legacy_folder_matching` (bool): DEPRECATED: If `true`, use the legacy behavior for this automation, where it can operate on folders in addition to just files.  This behavior no longer works and should not be used.
* `name` (string): Name for this automation.
* `overwrite_files` (bool): If true, existing files will be overwritten with new files on Move/Copy automations.  Note: by default files will not be overwritten on Copy automations if they appear to be the same file size as the newly incoming file.  Use the `always_overwrite_size_matching_files` option in conjunction with `overwrite_files` to override this behavior and overwrite files no matter what.
* `path_time_zone` (string): Timezone to use when rendering timestamps in paths.
* `retry_on_failure_interval_in_minutes` (Nullable<Int64>): If the Automation fails, retry at this interval (in minutes).  Acceptable values are 5 through 1440 (one day).  Set to null to disable.
* `retry_on_failure_number_of_attempts` (Nullable<Int64>): If the Automation fails, retry at most this many times.  Maximum allowed value: 10.  Set to null to disable.
* `trigger` (string): How this automation is triggered to run.
* `trigger_actions` (string[]): If trigger is `action`, this is the list of action types on which to trigger the automation. Valid actions are create, copy, move, archived_delete, update, read, destroy
* `value` (object): A Hash of attributes specific to the automation type.
* `recurring_day` (Nullable<Int64>): If trigger type is `daily`, this specifies a day number to run in one of the supported intervals: `week`, `month`, `quarter`, `year`.
* `recurring_days` (Nullable<Int64>[]): If trigger type is `daily`, this specifies one or more day numbers to run in one of the supported intervals: `week`, `month`, `quarter`, `year`.
* `automation` (string): Required - Automation type
* `workspace_id` (Nullable<Int64>): Workspace ID


---

## Upgrade a legacy Automation to Automation v2

```
Task<Automation> Automation.Upgrade(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task<Automation> client.Automations.UpgradeAsync(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `id` (Nullable<Int64>): Required - Automation ID.


---

## Manually Run Automation

```
Task Automation.ManualRun(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task client.Automations.ManualRunAsync(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `id` (Nullable<Int64>): Required - Automation ID.
* `items` (object[]): Initial items for a v2 manual trigger. Each item contains exactly one `file` path or `data` object.


---

## Update Automation

```
Task<Automation> Automation.Update(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task<Automation> client.Automations.UpdateAsync(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `id` (Nullable<Int64>): Required - Automation ID.
* `source` (string): Source path/glob.  See Automation docs for exact description, but this is used to filter for files in the `path` to find files to operate on. Supports globs, except on remote mounts.
* `destinations` (string[]): A list of destination paths. Use a trailing slash for folder destinations and omit it for file destinations.
* `destination_replace_from` (string): If set, this string in the destination path will be replaced with the value in `destination_replace_to`.
* `destination_replace_to` (string): If set, this string will replace the value `destination_replace_from` in the destination filename. You can use special patterns here.
* `interval` (string): How often to run this automation? One of: `day`, `week`, `week_end`, `month`, `month_end`, `quarter`, `quarter_end`, `year`, `year_end`
* `path` (string): Path on which this Automation runs.  Supports globs, except on remote mounts.
* `sync_ids` (string): A list of sync IDs the automation is associated with. If sent as a string, it should be comma-delimited.
* `user_ids` (string): A list of user IDs the automation is associated with. If sent as a string, it should be comma-delimited.
* `group_ids` (string): A list of group IDs the automation is associated with. If sent as a string, it should be comma-delimited.
* `schedule_id` (Nullable<Int64>): If trigger is `custom_schedule`, the reusable Schedule used instead of the automation's schedule fields.
* `shared_trigger_user_ids` (Nullable<Int64>[]): Users who can start this Shared Workflow.
* `shared_trigger_group_ids` (Nullable<Int64>[]): Groups whose members can start this Shared Workflow.
* `shared_trigger_partner_ids` (Nullable<Int64>[]): Partners whose users can start this Shared Workflow.
* `schedule_days_of_week` (Nullable<Int64>[]): If trigger is `custom_schedule` without `schedule_id`, a list of days of the week to run this automation. 0 is Sunday, 1 is Monday, etc.
* `schedule_interval_minutes` (Nullable<Int64>): Run every N minutes (1–59, subject to the Site plan minimum). Use by itself with `custom_schedule`. For v2 Automations, set this field in the Scheduled trigger's definition.
* `schedule_times_of_day` (string[]): Times of day to run in HH:MM format (24-hour). Required for `custom_schedule` without `schedule_id` or `schedule_interval_minutes`. For `daily` triggers, the default is midnight UTC.
* `schedule_time_zone` (string): Time zone for schedule fields. Optional for `custom_schedule` without `schedule_id` and for `daily`. If not set, times are interpreted as UTC.
* `holiday_region` (string): Skip automation on holidays in this region. Optional for `custom_schedule` without `schedule_id` and for `daily`.
* `always_overwrite_size_matching_files` (bool): Ordinarily, files with identical size in the source and destination will be skipped from copy operations to prevent wasted transfer.  If this flag is `true` we will overwrite the destination file always.  Note that this may cause large amounts of wasted transfer usage.  This setting has no effect unless `overwrite_files` is also set to `true`.
* `always_serialize_jobs` (bool): Ordinarily, we will allow automation runs to run in parallel for non-scheduled automations. If this flag is `true` we will force automation runs to be serialized (run one at a time, one after another). This can resolve some issues with race conditions on remote systems at the cost of some performance.
* `description` (string): Description for the this Automation.
* `definition` (object): Automation v2 graph definition.
* `disabled` (bool): If true, this automation will not run.
* `exclude_pattern` (string): If set, this glob pattern will exclude files from the automation. Supports globs, except on remote mounts.
* `import_urls` (object[]): List of URLs to be imported and names to be used.
* `flatten_destination_structure` (bool): Normally copy and move automations that use globs will implicitly preserve the source folder structure in the destination.  If this flag is `true`, the source folder structure will be flattened in the destination.  This is useful for copying or moving files from multiple folders into a single destination folder.
* `ignore_locked_folders` (bool): If true, the Lock Folders behavior will be disregarded for automated actions.
* `legacy_folder_matching` (bool): DEPRECATED: If `true`, use the legacy behavior for this automation, where it can operate on folders in addition to just files.  This behavior no longer works and should not be used.
* `name` (string): Name for this automation.
* `overwrite_files` (bool): If true, existing files will be overwritten with new files on Move/Copy automations.  Note: by default files will not be overwritten on Copy automations if they appear to be the same file size as the newly incoming file.  Use the `always_overwrite_size_matching_files` option in conjunction with `overwrite_files` to override this behavior and overwrite files no matter what.
* `path_time_zone` (string): Timezone to use when rendering timestamps in paths.
* `retry_on_failure_interval_in_minutes` (Nullable<Int64>): If the Automation fails, retry at this interval (in minutes).  Acceptable values are 5 through 1440 (one day).  Set to null to disable.
* `retry_on_failure_number_of_attempts` (Nullable<Int64>): If the Automation fails, retry at most this many times.  Maximum allowed value: 10.  Set to null to disable.
* `trigger` (string): How this automation is triggered to run.
* `trigger_actions` (string[]): If trigger is `action`, this is the list of action types on which to trigger the automation. Valid actions are create, copy, move, archived_delete, update, read, destroy
* `value` (object): A Hash of attributes specific to the automation type.
* `recurring_day` (Nullable<Int64>): If trigger type is `daily`, this specifies a day number to run in one of the supported intervals: `week`, `month`, `quarter`, `year`.
* `recurring_days` (Nullable<Int64>[]): If trigger type is `daily`, this specifies one or more day numbers to run in one of the supported intervals: `week`, `month`, `quarter`, `year`.
* `automation` (string): Automation type


---

## Delete Automation

```
Task Automation.Delete(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null
)
```

With a client, which runs it with its own site and credentials and takes a cancellation token:

```
Task client.Automations.DeleteAsync(
    Nullable<Int64> id, 
    Dictionary<string, object> parameters = null,
    Dictionary<string, object> options = null,
    CancellationToken cancellationToken = default
)
```

### Parameters

* `id` (Nullable<Int64>): Required - Automation ID.


---

## Upgrade a legacy Automation to Automation v2

```
var automation = await Automation.Find(1L);

var parameters = new Dictionary<string, object>();

await automation.Upgrade(parameters);
```

`UpgradeAsync(parameters, cancellationToken)` does the same and can be cancelled. The object sends it with the client it came from.

### Parameters

* `id` (Nullable<Int64>): Required - Automation ID.


---

## Manually Run Automation

```
var automation = await Automation.Find(1L);

var parameters = new Dictionary<string, object>();

parameters.Add("items", new object[] { new Dictionary<string, object> { { "file", "incoming/report.csv" } }, new Dictionary<string, object> { { "data", new Dictionary<string, object> { { "customer", "Acme" } } } } });

await automation.ManualRun(parameters);
```

`ManualRunAsync(parameters, cancellationToken)` does the same and can be cancelled. The object sends it with the client it came from.

### Parameters

* `id` (Nullable<Int64>): Required - Automation ID.
* `items` (object[]): Initial items for a v2 manual trigger. Each item contains exactly one `file` path or `data` object.


---

## Update Automation

```
var automation = await Automation.Find(1L);

var parameters = new Dictionary<string, object>();

parameters.Add("source", "example");
parameters.Add("destinations", new string[] { "folder_a/file_a.txt", "folder_b/", "./relative-folder/" });
parameters.Add("destination_replace_from", "example");
parameters.Add("destination_replace_to", "example");
parameters.Add("interval", "year");
parameters.Add("path", "example");
parameters.Add("sync_ids", new object[] { 1, 2 });
parameters.Add("user_ids", new object[] { 1, 2 });
parameters.Add("group_ids", new object[] { 1, 2 });
parameters.Add("schedule_id", 1L);
parameters.Add("shared_trigger_user_ids", new Nullable<Int64>[] { 1 });
parameters.Add("shared_trigger_group_ids", new Nullable<Int64>[] { 1 });
parameters.Add("shared_trigger_partner_ids", new Nullable<Int64>[] { 1 });
parameters.Add("schedule_days_of_week", new Nullable<Int64>[] { 0, 1, 3 });
parameters.Add("schedule_interval_minutes", 15L);
parameters.Add("schedule_times_of_day", new string[] { "7:30", "11:30" });
parameters.Add("schedule_time_zone", "Eastern Time (US & Canada)");
parameters.Add("holiday_region", "us_dc");
parameters.Add("always_overwrite_size_matching_files", true);
parameters.Add("always_serialize_jobs", true);
parameters.Add("description", "example");
parameters.Add("definition", new Dictionary<string, object> { { "schema_version", 1 }, { "nodes", new object[] { new Dictionary<string, object> { { "id", "trigger" }, { "type", "trigger_manual" } }, new Dictionary<string, object> { { "id", "create_reports" }, { "type", "create_folder" }, { "config", new Dictionary<string, object> { { "destinations", new object[] { "reports/" } } } } } } }, { "edges", new object[] { new Dictionary<string, object> { { "from", "trigger" }, { "to", "create_reports" } } } } });
parameters.Add("disabled", true);
parameters.Add("exclude_pattern", "path/to/exclude/*");
parameters.Add("import_urls", new object[] { new Dictionary<string, object> { { "name", "users.json" }, { "url", "https://example.com/users" }, { "method", "post" }, { "headers", new Dictionary<string, object> { { "Content-Type", "application/json" } } }, { "content", new Dictionary<string, object> { { "group", "support" } } } } });
parameters.Add("flatten_destination_structure", true);
parameters.Add("ignore_locked_folders", true);
parameters.Add("legacy_folder_matching", false);
parameters.Add("name", "example");
parameters.Add("overwrite_files", true);
parameters.Add("path_time_zone", "Eastern Time (US & Canada)");
parameters.Add("retry_on_failure_interval_in_minutes", 60L);
parameters.Add("retry_on_failure_number_of_attempts", 10L);
parameters.Add("trigger", "daily");
parameters.Add("trigger_actions", new string[] { "create" });
parameters.Add("value", new Dictionary<string, object> { { "limit", "1" } });
parameters.Add("recurring_day", 25L);
parameters.Add("recurring_days", new Nullable<Int64>[] { 1, 15 });
parameters.Add("automation", "create_folder");

await automation.Update(parameters);
```

`UpdateAsync(parameters, cancellationToken)` does the same and can be cancelled. The object sends it with the client it came from.
When it succeeds, the object takes the attributes Files.com returns. The `Automation` it returns is a separate object with those attributes.

### Parameters

* `id` (Nullable<Int64>): Required - Automation ID.
* `source` (string): Source path/glob.  See Automation docs for exact description, but this is used to filter for files in the `path` to find files to operate on. Supports globs, except on remote mounts.
* `destinations` (string[]): A list of destination paths. Use a trailing slash for folder destinations and omit it for file destinations.
* `destination_replace_from` (string): If set, this string in the destination path will be replaced with the value in `destination_replace_to`.
* `destination_replace_to` (string): If set, this string will replace the value `destination_replace_from` in the destination filename. You can use special patterns here.
* `interval` (string): How often to run this automation? One of: `day`, `week`, `week_end`, `month`, `month_end`, `quarter`, `quarter_end`, `year`, `year_end`
* `path` (string): Path on which this Automation runs.  Supports globs, except on remote mounts.
* `sync_ids` (string): A list of sync IDs the automation is associated with. If sent as a string, it should be comma-delimited.
* `user_ids` (string): A list of user IDs the automation is associated with. If sent as a string, it should be comma-delimited.
* `group_ids` (string): A list of group IDs the automation is associated with. If sent as a string, it should be comma-delimited.
* `schedule_id` (Nullable<Int64>): If trigger is `custom_schedule`, the reusable Schedule used instead of the automation's schedule fields.
* `shared_trigger_user_ids` (Nullable<Int64>[]): Users who can start this Shared Workflow.
* `shared_trigger_group_ids` (Nullable<Int64>[]): Groups whose members can start this Shared Workflow.
* `shared_trigger_partner_ids` (Nullable<Int64>[]): Partners whose users can start this Shared Workflow.
* `schedule_days_of_week` (Nullable<Int64>[]): If trigger is `custom_schedule` without `schedule_id`, a list of days of the week to run this automation. 0 is Sunday, 1 is Monday, etc.
* `schedule_interval_minutes` (Nullable<Int64>): Run every N minutes (1–59, subject to the Site plan minimum). Use by itself with `custom_schedule`. For v2 Automations, set this field in the Scheduled trigger's definition.
* `schedule_times_of_day` (string[]): Times of day to run in HH:MM format (24-hour). Required for `custom_schedule` without `schedule_id` or `schedule_interval_minutes`. For `daily` triggers, the default is midnight UTC.
* `schedule_time_zone` (string): Time zone for schedule fields. Optional for `custom_schedule` without `schedule_id` and for `daily`. If not set, times are interpreted as UTC.
* `holiday_region` (string): Skip automation on holidays in this region. Optional for `custom_schedule` without `schedule_id` and for `daily`.
* `always_overwrite_size_matching_files` (bool): Ordinarily, files with identical size in the source and destination will be skipped from copy operations to prevent wasted transfer.  If this flag is `true` we will overwrite the destination file always.  Note that this may cause large amounts of wasted transfer usage.  This setting has no effect unless `overwrite_files` is also set to `true`.
* `always_serialize_jobs` (bool): Ordinarily, we will allow automation runs to run in parallel for non-scheduled automations. If this flag is `true` we will force automation runs to be serialized (run one at a time, one after another). This can resolve some issues with race conditions on remote systems at the cost of some performance.
* `description` (string): Description for the this Automation.
* `definition` (object): Automation v2 graph definition.
* `disabled` (bool): If true, this automation will not run.
* `exclude_pattern` (string): If set, this glob pattern will exclude files from the automation. Supports globs, except on remote mounts.
* `import_urls` (object[]): List of URLs to be imported and names to be used.
* `flatten_destination_structure` (bool): Normally copy and move automations that use globs will implicitly preserve the source folder structure in the destination.  If this flag is `true`, the source folder structure will be flattened in the destination.  This is useful for copying or moving files from multiple folders into a single destination folder.
* `ignore_locked_folders` (bool): If true, the Lock Folders behavior will be disregarded for automated actions.
* `legacy_folder_matching` (bool): DEPRECATED: If `true`, use the legacy behavior for this automation, where it can operate on folders in addition to just files.  This behavior no longer works and should not be used.
* `name` (string): Name for this automation.
* `overwrite_files` (bool): If true, existing files will be overwritten with new files on Move/Copy automations.  Note: by default files will not be overwritten on Copy automations if they appear to be the same file size as the newly incoming file.  Use the `always_overwrite_size_matching_files` option in conjunction with `overwrite_files` to override this behavior and overwrite files no matter what.
* `path_time_zone` (string): Timezone to use when rendering timestamps in paths.
* `retry_on_failure_interval_in_minutes` (Nullable<Int64>): If the Automation fails, retry at this interval (in minutes).  Acceptable values are 5 through 1440 (one day).  Set to null to disable.
* `retry_on_failure_number_of_attempts` (Nullable<Int64>): If the Automation fails, retry at most this many times.  Maximum allowed value: 10.  Set to null to disable.
* `trigger` (string): How this automation is triggered to run.
* `trigger_actions` (string[]): If trigger is `action`, this is the list of action types on which to trigger the automation. Valid actions are create, copy, move, archived_delete, update, read, destroy
* `value` (object): A Hash of attributes specific to the automation type.
* `recurring_day` (Nullable<Int64>): If trigger type is `daily`, this specifies a day number to run in one of the supported intervals: `week`, `month`, `quarter`, `year`.
* `recurring_days` (Nullable<Int64>[]): If trigger type is `daily`, this specifies one or more day numbers to run in one of the supported intervals: `week`, `month`, `quarter`, `year`.
* `automation` (string): Automation type


---

## Delete Automation

```
var automation = await Automation.Find(1L);

var parameters = new Dictionary<string, object>();

await automation.Delete(parameters);
```

`DeleteAsync(parameters, cancellationToken)` does the same and can be cancelled. The object sends it with the client it came from.

### Parameters

* `id` (Nullable<Int64>): Required - Automation ID.


---

## Save

```
await automation.SaveAsync(cancellationToken);
```

Creates the object on Files.com, or updates it if it has an ID. It sends the attributes set on the object, in its constructor or with its properties, or changed in place, such as an element of an array, since it was made or last came from Files.com, and only those the operation takes, each in the form its parameter takes. When it succeeds, the object takes the attributes Files.com returns. `Save()` does the same without a cancellation token.
