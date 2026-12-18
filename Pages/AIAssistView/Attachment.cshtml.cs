using EJ2CoreSampleBrowser.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EJ2CoreSampleBrowser_NET8.Pages.AIAssistView
{
    public class AttachmentModel : PageModel
    {
        public List<PromptResponseData> PromptResponseData { get; set; }
        public string[] PromptSuggestionData { get; set; }

        public void OnGet()
        {
            PromptResponseData = new PromptResponseData().GetAllPromptResponseData();
            PromptSuggestionData = new PromptResponseData().GetAllSuggestionData();
        }
    }

    public class AttachmentSettingsModel
    {
        public string saveUrl = string.Empty;

        public string removeUrl = string.Empty;

        public string allowedExtensions = string.Empty;

        public int maxFileSize = 200000;
    }

    public class ToolbarItemModel
    {
        public string align { get; set; }

        public string iconCss { get; set; }
        public string tooltip { get; set; }
    }
}
