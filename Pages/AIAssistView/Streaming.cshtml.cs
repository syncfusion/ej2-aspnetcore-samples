using Microsoft.AspNetCore.Mvc.RazorPages;
using EJ2CoreSampleBrowser.Models;
namespace EJ2CoreSampleBrowser.Pages.AIAssistView
{
    public class StreamingModel : PageModel
    {
        public List<PromptResponseData> PromptResponseData { get; set; }
        public string[] PromptSuggestionData { get; set; }

        public void OnGet()
        {
            PromptResponseData = new PromptResponseData().GetStreamingPromptResponseData();
            PromptSuggestionData = new PromptResponseData().GetStreamingSuggestionData();
        }
    }
}
