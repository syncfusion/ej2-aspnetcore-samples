using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json.Linq;
using Syncfusion.EJ2.RichTextEditorUI;
using System.IO;

namespace EJ2CoreSampleBrowser.Pages.RichTextEditorUI
{
    public class InlineEditingModel : PageModel
    {
        private readonly IWebHostEnvironment hostingEnv;

        public InlineEditingModel(IWebHostEnvironment env)
        {
            hostingEnv = env;
        }

        public JObject Content { get; set; }
        public string[] QuickToolbarItems { get; set; }
        public object CommentUser { get; set; }
        public EditorExtension[] Extensions { get; set; }

        public void OnGet()
        {
            var path = Path.Combine(hostingEnv.WebRootPath, "RichTextEditorUI", "inline-editing-content.json");
            Content = JObject.Parse(System.IO.File.ReadAllText(path));
            QuickToolbarItems = new string[] {
                "Undo", "Redo", "|",
                "Bold", "Italic", "Underline", "Strikethrough", "|",
                "FontColor", "BackgroundColor", "|",
                "Formats", "Alignment", "|",
                "Table", "Image", "Link", "|",
                "FontName", "FontSize", "|",
                "AddComment", "|", "FindReplace", "|",
                "NumberFormatList", "BulletFormatList", "Checklist", "|",
                "Subscript", "Superscript", "|", "FormatPainter", "ClearFormat"
            };
            CommentUser = new { id = "alex-morgan", name = "Alex Morgan", color = "#6750A4" };
            Extensions = new EditorExtension[] {
                EditorExtension.Basic, EditorExtension.Comments, EditorExtension.Subscript, EditorExtension.Superscript,
                EditorExtension.FontColor, EditorExtension.BackgroundColor, EditorExtension.Alignment, EditorExtension.Image,
                EditorExtension.Table, EditorExtension.FontFamily, EditorExtension.FindReplace, EditorExtension.FontSize,
                EditorExtension.FormatPainter, EditorExtension.ClearFormat
            };
        }
    }
}
