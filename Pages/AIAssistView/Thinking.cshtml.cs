using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EJ2CoreSampleBrowser.Pages.AIAssistView
{
    public class ThinkingModel : PageModel
    {
        public string[] PromptSuggestionData { get; set; }
        public object[] SeedPrompts { get; set; }

        public void OnGet()
        {
            PromptSuggestionData = new string[]
            {
                "Should I refactor this module now or ship the bug fix first?",
                "Walk through how to choose between two implementation options"
            };
            SeedPrompts = new object[]
            {
                new {
                    prompt = "Should I refactor this module now or ship the bug fix first?",
                    response = "Ship the bug fix first. Confirm the corrected behavior, then refactor behind tests so the cleanup does not reopen the issue."
                }
            };
        }
    }
}
