using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EJ2CoreSampleBrowser.Pages.AIAssistView
{
    public class CitationsModel : PageModel
    {
        public string[] Suggestions { get; set; }
        public object[] SeedPrompts { get; set; }
        public object[] Citations { get; set; }

        public void OnGet()
        {
            Citations = new object[]
            {
                new {
                    prompt = "What is a citation chip?",
                    response = "A citation chip is a numbered source reference shown with the answer [1]. Open the chip to see the source title and link [2].",
                    sources = new object[]
                    {
                        new { id = "1", title = "AI AssistView citations", url = "https://help.syncfusion.com/" },
                        new { id = "2", title = "Source reference", url = "https://help.syncfusion.com/" }
                    }
                }
            };
            Suggestions = new[] { "What is a citation chip?", "How are sources numbered?" };
            SeedPrompts = new object[]
            {
                new {
                    prompt = "What is a citation chip?",
                    response = "A citation chip is a numbered source reference shown with the answer [1]. Open the chip to see the source title and link [2].",
                    sources = new object[]
                    {
                        new { id = "1", title = "AI AssistView citations", url = "https://help.syncfusion.com/" },
                        new { id = "2", title = "Source reference", url = "https://help.syncfusion.com/" }
                    }
                }
            };
        }
    }
}
