using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json.Linq;
using Syncfusion.EJ2.RichTextEditorUI;
using System.IO;

namespace EJ2CoreSampleBrowser.Pages.RichTextEditorUI
{
    public class FullFeaturedEditingModel : PageModel
    {
        private readonly IWebHostEnvironment hostingEnv;

        public FullFeaturedEditingModel(IWebHostEnvironment env)
        {
            hostingEnv = env;
        }

        public JObject Content { get; set; }
        public string[] ToolbarItems { get; set; }
        public string[] TableQuickToolbarItems { get; set; }
        public string[] TextQuickToolbarItems { get; set; }
        public object CommentUser { get; set; }
        public object ImportWordSettings { get; set; }
        public object ExportWordSettings { get; set; }
        public EditorExtension[] Extensions { get; set; }

        public void OnGet()
        {
            var path = Path.Combine(hostingEnv.WebRootPath, "RichTextEditorUI", "full-featured-content.json");
            Content = JObject.Parse(System.IO.File.ReadAllText(path));
            ToolbarItems = new string[] {
                "Undo", "Redo", "|",
                "AddComment", "ViewComments", "|",
                "VersionHistory", "TrackChanges", "|",
                "FindReplace", "|",
                "Import", "Export", "|",
                "Bold", "Italic", "Underline", "Strikethrough", "InlineCode", "|",
                "Link", "Image", "Video", "Audio", "Table",
                "CodeBlock", "HorizontalLine", "Quote", "Collapsible", "|",
                "Formats", "Alignment", "LineHeight", "Callout", "|",
                "BulletFormatList", "NumberFormatList", "Checklist", "|",
                "Outdent", "Indent", "|",
                "FontColor", "BackgroundColor",
                "FontName", "FontSize", "|",
                "LowerCase", "UpperCase", "|",
                "Superscript", "Subscript", "|",
                "FormatPainter", "ClearFormat", "|",
                "EmojiPicker", "SourceCode", "FullScreen", "Print"
            };
            TableQuickToolbarItems = new string[] { "Row", "Column", "MergeCells", "|", "TableProperties", "CellProperties", "Styles", "CellBackgroundColor", "Align", "VerticalAlign", "|", "Remove" };
            TextQuickToolbarItems = new string[] { "AddComment", "Bold", "Italic", "Underline", "Strikethrough", "BackgroundColor", "FontColor", "|", "Formats", "|", "Link", "Table", "Image", "|", "FormatPainter", "ClearFormat" };
            CommentUser = new { id = "alex-morgan", name = "Alex Morgan", color = "#6750A4" };
            ImportWordSettings = new { serviceUrl = "https://services.syncfusion.com/aspnet/production/api/RichTextEditor/ImportFromWord" };
            ExportWordSettings = new { serviceUrl = "https://services.syncfusion.com/aspnet/production/api/RichTextEditor/ExportToDocx", fileName = "rich-text-editor-ui.docx" };
            Extensions = new EditorExtension[] { EditorExtension.Standard, EditorExtension.VersionHistory, EditorExtension.TrackChanges, EditorExtension.Comments };
        }
    }
}
