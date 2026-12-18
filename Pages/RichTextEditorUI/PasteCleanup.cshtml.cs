using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json.Linq;
using Syncfusion.EJ2.RichTextEditorUI;
using System.IO;

namespace EJ2CoreSampleBrowser.Pages.RichTextEditorUI
{
    public class PasteCleanupModel : PageModel
    {
        private readonly IWebHostEnvironment hostingEnv;

        public PasteCleanupModel(IWebHostEnvironment env)
        {
            hostingEnv = env;
        }

        public JObject Content { get; set; }
        public string[] ToolbarItems { get; set; }
        public object[] FormatOptions { get; set; }
        public EditorExtension[] Extensions { get; set; }

        public void OnGet()
        {
            var path = Path.Combine(hostingEnv.WebRootPath, "RichTextEditorUI", "paste-cleanup-content.json");
            Content = JObject.Parse(System.IO.File.ReadAllText(path));
            ToolbarItems = new string[] {
                "Undo", "Redo", "|", "Bold", "Italic", "Underline", "Strikethrough", "Subscript", "Superscript", "|", "FontColor", "BackgroundColor", "|", "Formats", "Alignment", "|", "Link", "Image", "Table", "|", "NumberedList", "BulletList", "Checklist", "|", "Quote", "SourceCode"
            };
            FormatOptions = new object[] {
                new { text = "Prompt", value = "prompt" },
                new { text = "Plain Text", value = "plainText" },
                new { text = "Keep Format", value = "keepFormat" },
                new { text = "Clean Format", value = "cleanFormat" }
            };
            Extensions = new EditorExtension[] { EditorExtension.Standard };
        }
    }
}
