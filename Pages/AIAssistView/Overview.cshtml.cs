using Microsoft.AspNetCore.Mvc.RazorPages;
using EJ2CoreSampleBrowser.Models;
namespace EJ2CoreSampleBrowser.Pages.AIAssistView
{
    public class OverviewModel : PageModel
    {
        public List<ResponseToolbarItemModel> ResponseToolbarItems { get; set; } = new List<ResponseToolbarItemModel>();
        public List<PromptResponseData> PromptResponseData { get; set; }
        public string[] PromptSuggestionData { get; set; }
        public object[] Models { get; set; }

        public void OnGet()
        {
            PromptResponseData = new PromptResponseData().GetOverviewPromptResponseData();
            PromptSuggestionData = new string[]
            {
                "How do I plan my day for maximum focus?",
                "Generate content ideas for my website",
                "Derive the quadratic formula",
                "Explain the Fourier transform with its formula",
                "Draw a CI/CD pipeline as a flowchart",
                "Draw the states of an online order"
            };
            Models = new object[]
            {
                new { id = "gpt-4o-mini", name = "gpt-4o-mini" },
                new { id = "gpt-5-mini", name = "gpt-5-mini" },
                new { id = "gpt-5", name = "gpt-5" }
            };
            
            ResponseToolbarItems.Add(new ResponseToolbarItemModel { type = "Button", iconCss = "e-icons e-assist-copy", tooltip = "Copy" });
            ResponseToolbarItems.Add(new ResponseToolbarItemModel { type = "Button", iconCss = "e-icons e-assist-like", tooltip = "Like" });
            ResponseToolbarItems.Add(new ResponseToolbarItemModel { type = "Button", iconCss = "e-icons e-assist-dislike", tooltip = "Need Improvement" });
            ResponseToolbarItems.Add(new ResponseToolbarItemModel { type = "Button", iconCss = "e-icons e-assist-audio", tooltip = "Read Aloud" });
            ResponseToolbarItems.Add(new ResponseToolbarItemModel { type = "Button", iconCss = "e-icons e-assist-regenerate", tooltip = "Regenerate" });
        }
    }

    public class ResponseToolbarItemModel
    {
        public string type { get; set; }
        public string iconCss { get; set; }
        public string tooltip { get; set; }
    }
}
