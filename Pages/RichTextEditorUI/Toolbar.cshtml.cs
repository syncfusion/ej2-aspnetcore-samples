
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json.Linq;
using Syncfusion.EJ2.RichTextEditorUI;
using System.IO;

namespace EJ2CoreSampleBrowser.Pages.RichTextEditorUI
{
    public class ToolbarModel : PageModel
    {
        private readonly IWebHostEnvironment hostingEnv;

        public ToolbarModel(IWebHostEnvironment env)
        {
            hostingEnv = env;
        }

        public JObject Content { get; set; }
        public string[] ToolbarItems { get; set; }
        public object ToolbarTypeData { get; set; }
        public object ToolbarPositionData { get; set; }
        public EditorExtension[] Extensions { get; set; }

        public void OnGet()
        {
            var path = Path.Combine(hostingEnv.WebRootPath, "RichTextEditorUI", "toolbar-content.json");
            Content = JObject.Parse(System.IO.File.ReadAllText(path));
            ToolbarItems = new string[] {
                "Undo", "Redo", "|",
                "Bold", "Italic", "Underline", "Strikethrough", "|",
                "FontColor", "BackgroundColor", "|",
                "Formats", "Alignment", "|",
                "Table", "Image", "Link", "|",
                "FontName", "FontSize", "|",
                "NumberFormatList", "BulletFormatList", "Checklist", "|",
                "Subscript", "Superscript", "|",
                "ClearFormat"
            };
            ToolbarTypeData = new object[] {
                new { text = "Expanded", value = "Expanded" },
                new { text = "MultiRow", value = "MultiRow" },
                new { text = "Scrollable", value = "Scrollable" }
            };
            ToolbarPositionData = new object[] {
                new { text = "Top", value = "Top" },
                new { text = "Bottom", value = "Bottom" }
            };
            Extensions = new EditorExtension[] {
                EditorExtension.Basic, EditorExtension.FontFamily, EditorExtension.FontSize, EditorExtension.Alignment,
                EditorExtension.BackgroundColor, EditorExtension.ClearFormat, EditorExtension.FontColor, EditorExtension.Image,
                EditorExtension.Subscript, EditorExtension.Superscript, EditorExtension.Table, EditorExtension.Checklist
            };
        }
    }
}
