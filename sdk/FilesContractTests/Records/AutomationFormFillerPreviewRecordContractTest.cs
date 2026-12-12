using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace FilesContractTests.Records
{
    // Imported inside the namespace so that model names, such as Lock, take precedence over those of the namespaces
    // above, such as System.Threading.Lock.
    using FilesCom.Models;

    // The record contract of AutomationFormFillerPreview, generated from the schema: each case sends one request through the
    // SDK's AutomationFormFillerPreviews operations and checks it against the simulator's journal and the record a raw read finds there.
    [TestClass]
    public class AutomationFormFillerPreviewRecordContractTest : ContractCase
    {
        private const string ListPath = "/automation_form_filler_previews";

        // The parameters that select the records of one scope, where the resource has scopes.
        private static JsonObject Scope()
        {
            return Simulator.Json(new Dictionary<string, object> { });
        }

        // The case's starting records: count of them, made by a raw create as the case's create would make them, or
        // by a reset fixture for a resource without one.
        private static async Task<JsonObject[]> RecordsAsync(int count)
        {
            await Simulator.RecordOperationAsync("AutomationFormFillerPreview", "create");
            await Simulator.ResetAsync();
            List<JsonObject> made = new List<JsonObject>();
            for (int i = 0; i < count; i++)
            {
                made.Add(await Simulator.CreateRawAsync(ListPath, Simulator.Json(new Dictionary<string, object> { ["mode"] = "inspect", ["template_file"] = "contract-template_file" })));
            }
            return Conform(made.ToArray());
        }

        // The records the case starts from, if they hold the types the schema declares.
        private static JsonObject[] Conform(JsonObject[] records)
        {
            foreach (JsonObject record in records)
            {
                Simulator.Conforms(record, "AutomationFormFillerPreview", ("id", "int64"), ("workspace_id", "int64"), ("mode", "string"), ("status", "string"), ("format", "string"), ("preview_url", "string"), ("created_at", "date-time"));
            }
            return records;
        }

        private static string MemberPath(JsonObject record)
        {
            return $"{ListPath}/{(long)record["id"]}";
        }

        // Every property the record holds, as the AutomationFormFillerPreview the SDK returns gives it.
        private static void AssertModel(JsonObject record, AutomationFormFillerPreview model, string what)
        {
            Assert.IsNotNull(model, $"{what}: the SDK returned no AutomationFormFillerPreview");
            Simulator.Same(record, "id", model.Id, what);
            Simulator.Same(record, "workspace_id", model.WorkspaceId, what);
            Simulator.Same(record, "mode", model.Mode, what);
            Simulator.Same(record, "status", model.Status, what);
            Simulator.Same(record, "format", model.Format, what);
            Simulator.Same(record, "preview_url", model.PreviewUrl, what);
            Simulator.Same(record, "created_at", model.CreatedAt, what);
        }

        [TestMethod]
        public async Task Create()
        {
            string operation = await Simulator.RecordOperationAsync("AutomationFormFillerPreview", "create");
            await Simulator.ResetAsync();
            Dictionary<string, object> sent = new Dictionary<string, object> { ["mode"] = "inspect", ["template_file"] = "contract-template_file" };
            AutomationFormFillerPreview created = await Simulator.Sdk(operation).AutomationFormFillerPreviews.CreateAsync(sent);
            await Simulator.SdkRequestAsync(operation, 201, new JsonObject { ["mode"] = "string", ["template_file"] = "string" });
            JsonObject record = await Simulator.ReadRawAsync(ListPath, $"{ListPath}/{created.Id}", null, null);
            Simulator.Kept(sent, record, "AutomationFormFillerPreview.create", "mode");
            AssertModel(record, created, "AutomationFormFillerPreview.create");
        }

        [TestMethod]
        public async Task Find()
        {
            string operation = await Simulator.RecordOperationAsync("AutomationFormFillerPreview", "find");
            JsonObject record = (await RecordsAsync(1))[0];
            Dictionary<string, object> sent = new Dictionary<string, object> { };
            AutomationFormFillerPreview found = await Simulator.Sdk(operation).AutomationFormFillerPreviews.FindAsync((long)record["id"], sent);
            await Simulator.SdkRequestAsync(operation, 200, new JsonObject { ["id"] = "string" });
            AssertModel(record, found, "AutomationFormFillerPreview.find");
        }
    }
}