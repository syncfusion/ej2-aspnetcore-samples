using Microsoft.AspNetCore.Mvc.RazorPages;
using EJ2CoreSampleBrowser.Models;
using System.Text.Json;

namespace EJ2CoreSampleBrowser.Pages.AIAssistView
{
    public class GenerativeUIModel : PageModel
    {
        public List<ToolbarItemModel> ToolbarItems { get; set; } = new List<ToolbarItemModel>();
        public string[] PromptSuggestionData { get; set; }
        public BlockDataContainer BlockData { get; set; }

        public void OnGet()
        {
            PromptSuggestionData = new string[] { "What is the weather in New York?", "What are France's GDP growth trends?" };
            
            var promptResponseData = new PromptResponseData();
            BlockData = promptResponseData.GetGenerativeUIBlockData();

            ToolbarItems.Add(new ToolbarItemModel { align = "Right", iconCss = "e-icons e-refresh" });
        }
    }
}
