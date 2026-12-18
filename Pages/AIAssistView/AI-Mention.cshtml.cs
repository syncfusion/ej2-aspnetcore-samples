using EJ2CoreSampleBrowser.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EJ2CoreSampleBrowser.Pages.AIAssistView
{
    public class Ai_MentionModel : PageModel
    {
        public List<ToolbarItemModel> Items { get; set; } = new List<ToolbarItemModel>();
        public string[] PromptSuggestionData { get; set; } = Array.Empty<string>();
        public List<object> MentionData { get; set; } = new List<object>();
        public string PromptPlaceholder { get; set; } = string.Empty;
        public Dictionary<string, string> AgentPrompts { get; set; } = new Dictionary<string, string>();
        public Dictionary<string, string> CommandPrompts { get; set; } = new Dictionary<string, string>();

        public void OnGet()
        {
            PromptSuggestionData = Models.MentionData.MentionSuggestions.ToArray();
            PromptPlaceholder = "Type a prompt and use '/' for commands or '@' for agents...";

            AgentPrompts = Models.MentionData.GetAgentPrompts();
            CommandPrompts = Models.MentionData.GetCommandPrompts();

                    var agentMentionData = new List<object>
                    {
                        new { id = "TechSupport", name = "TechSupport", description = "Help troubleshoot VPN connectivity issues.", placeholder = "Ask about VPN, network, or device issues", iconCss = "e-icons e-comment-status" },
                        new { id = "HRAssistant", name = "HRAssistant", description = "What is the parental leave policy?", placeholder = "Ask about leave, benefits, and HR policies", iconCss = "e-icons e-people" },
                        new { id = "KnowledgeBase", name = "KnowledgeBase", description = "Find details about the employee onboarding process.", iconCss = "e-icons e-objects" }
                    };

                    var commandMentionData = new List<object>
                    {
                        new { id = "table", name = "/table", description = "Answer as a markdown table", placeholder = "Format the response as a table", iconCss = "e-icons e-table" },
                        new { id = "rewrite", name = "/rewrite", description = "Rewrite content for clarity and professionalism.", placeholder = "Improve clarity and professional tone", iconCss = "e-icons e-rename" },
                        new { id = "checklist", name = "/checklist", description = "Convert a process into a step-by-step checklist.", iconCss = "e-icons e-list-unordered" }
                    };

                    MentionData = new List<object>
                    {
                        new {
                        mentionChar = "@",
                        dataSource = agentMentionData,
                        fields = new { text = "name", value = "id", iconCss = "iconCss" },
                        filterType = "StartsWith",
                        highlight = true
                        },
                        new{
                        mentionChar = "/",
                        dataSource = commandMentionData,
                        showMentionChar = false,
                        fields = new { text = "name", value = "id", iconCss = "iconCss" },
                        itemTemplate = "<div class=\"listItems\"><span class=\"commandIcon ${iconCss}\"></span><span class=\"commandName\">${name}</span><span class=\"commandDesc\">${description}</span></div>",
                        displayTemplate = "<span class=\"e-aiassist-mention-item-chip\">${name}</span>"
                        }
                    };

                    Items.Add(new ToolbarItemModel { align = "Right", iconCss = "e-icons e-refresh", tooltip = "Refresh" });
        }
    }

}