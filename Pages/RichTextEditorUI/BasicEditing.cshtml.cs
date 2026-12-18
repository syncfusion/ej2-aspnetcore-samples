using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json.Linq;
using Syncfusion.EJ2.RichTextEditorUI;
using System.IO;

namespace EJ2CoreSampleBrowser.Pages.RichTextEditorUI
{
    public class BasicEditingModel : PageModel
    {
        private readonly IWebHostEnvironment hostingEnv;

        public BasicEditingModel(IWebHostEnvironment env)
        {
            hostingEnv = env;
        }

        public JObject Content { get; set; }
        public string[] ToolbarItems { get; set; }
        public EditorExtension[] Extensions { get; set; }

        public void OnGet()
        {
            var path = Path.Combine(hostingEnv.WebRootPath, "RichTextEditorUI", "basic-editing-content.json");
            Content = JObject.Parse(System.IO.File.ReadAllText(path));
            ToolbarItems = new string[] {
                "Undo", "Redo", "|", "Bold", "Italic", "Underline", "Strikethrough", "Subscript", "Superscript", "|", "FontColor", "BackgroundColor", "|", "Formats", "Alignment", "|", "Link", "Image", "Table", "|", "NumberedList", "BulletList", "Checklist", "|", "Quote", "SourceCode"
            };
            Extensions = new EditorExtension[] {
                EditorExtension.Basic, EditorExtension.Alignment, EditorExtension.BackgroundColor, EditorExtension.FontColor, EditorExtension.Image, EditorExtension.Subscript, EditorExtension.Superscript, EditorExtension.Table, EditorExtension.SourceCode, EditorExtension.Checklist
            };
        }
    }
}
