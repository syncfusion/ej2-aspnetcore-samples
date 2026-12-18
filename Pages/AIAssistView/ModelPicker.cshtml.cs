using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EJ2CoreSampleBrowser.Pages.AIAssistView
{
    public class ModelPickerModel : PageModel
    {
        public object[] Models { get; set; }

        public void OnGet()
        {
            Models = new object[]
            {
                new { id = "gpt-4o-mini", name = "GPT-4o mini", description = "Fast, low-cost model for everyday questions.", contextWindow = 128000 },
                new { id = "gpt-4o", name = "GPT-4o", description = "Stronger model for longer, detailed answers.", contextWindow = 128000 },
                new { id = "o3-mini", name = "o3-mini", description = "Reasoning model for step-by-step analysis.", contextWindow = 200000, reasoning = true },
                new { id = "gemini-2.5-flash", name = "Gemini 2.5 Flash", description = "Fast model with a large context window.", contextWindow = 1000000 }
            };
        }
    }
}
