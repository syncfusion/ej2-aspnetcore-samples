using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using System.Collections.Generic;
using Syncfusion.EJ2.FormBuilder;

namespace EJ2CoreSampleBrowser.Pages.FormBuilder
{
    public class AIAssistantModel : PageModel
    {
        public Schema FormSchema { get; set; }
        public AIAssistantSettings AiAssistantSettings { get; set; }

        public void OnGet()
        {
            FormSchema = new Schema
            {
                Properties = new Dictionary<string, object>(),
                Layout = new List<object>(),
                Settings = new SchemaSettings
                {
                    Name = "Untitled Form",
                    Width = "100%"
                }
            };

            AiAssistantSettings = new AIAssistantSettings
            {
                Enable = true,
                Placeholder = "Ask AI to create or update your form",
                PromptSuggestions = new[]
                {
                    "Create an Employee Registration form",
                    "Create an Event Registration form for a technical conference"
                }
            };
        }

        public class Schema
        {
            [JsonProperty("properties")]
            public Dictionary<string, object> Properties { get; set; }

            [JsonProperty("layout")]
            public List<object> Layout { get; set; }

            [JsonProperty("settings")]
            public SchemaSettings Settings { get; set; }
        }

        public class SchemaSettings
        {
            [JsonProperty("name")]
            public string Name { get; set; }

            [JsonProperty("width")]
            public string Width { get; set; }
        }
    }
}
