
using Microsoft.AspNetCore.Mvc.RazorPages;
using Syncfusion.EJ2.RichTextEditorUI;

namespace EJ2CoreSampleBrowser.Pages.RichTextEditorUI
{
    public class PropertiesModel : PageModel
    {
        public string Value { get; set; }
        public string[] ToolbarItems { get; set; }
        public object ValueFormatData { get; set; }
        public object FullScreenModeData { get; set; }
        public EditorExtension[] Extensions { get; set; }

        public void OnGet()
        {
            Value = "<p>Welcome to Rich Text Editor</p>";
            ToolbarItems = new string[] {
                "Bold", "Italic", "Underline", "Strikethrough", "|", "FontColor", "BackgroundColor", "|",
                "Formats", "BulletList", "NumberedList", "Checklist", "|", "Link", "Image", "Video", "Audio", "Table", "|",
                "Undo", "Redo", "FullScreen"
            };
            ValueFormatData = new object[] {
                new { text = "HTML", value = "html" },
                new { text = "JSON", value = "json" },
                new { text = "MARKDOWN", value = "markdown" }
            };
            FullScreenModeData = new object[] {
                new { text = "Full View", value = "fullView" },
                new { text = "Document", value = "document" }
            };
            Extensions = new EditorExtension[] {
                EditorExtension.Basic, EditorExtension.FullScreen, EditorExtension.Markdown,
                EditorExtension.BackgroundColor, EditorExtension.FontColor, EditorExtension.Image,
                EditorExtension.Video, EditorExtension.Audio, EditorExtension.Table, EditorExtension.Checklist
            };
        }
    }
}
