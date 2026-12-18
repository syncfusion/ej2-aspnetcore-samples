using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EJ2CoreSampleBrowser.Pages.AIAssistView
{
    public class AgentModesModel : PageModel
    {
        public object AgentMode { get; set; }

        public void OnGet()
        {
            AgentMode = new
            {
                enable = true,
                selectedMode = "Agent",
                customAgents = new object[]
                {
                    new { id = "researcher", name = "Researcher", description = "Looks up facts before answering.", iconCss = "e-icons e-search", instructions = "Answer with cited facts and short sources." },
                    new { id = "writer", name = "Writer", description = "Drafts clear prose.", iconCss = "e-icons e-edit", instructions = "Write in plain sentences and keep the answer short." }
                }
            };
        }
    }
}
