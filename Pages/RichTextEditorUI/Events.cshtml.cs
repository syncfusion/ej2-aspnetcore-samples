
using Microsoft.AspNetCore.Mvc.RazorPages;
using Syncfusion.EJ2.RichTextEditorUI;

namespace EJ2CoreSampleBrowser.Pages.RichTextEditorUI
{
    public class EventsModel : PageModel
    {
        public string[] ToolbarItems { get; set; }
        public EditorExtension[] Extensions { get; set; }

        public void OnGet()
        {
            ToolbarItems = new string[] {
                "Undo", "Redo", "|", "Bold", "Italic", "Underline", "Strikethrough", "InlineCode", "|",
                "Link", "Image", "Video", "Audio", "Table", "CodeBlock", "HorizontalLine", "Quote", "|",
                "Formats", "Alignment", "LineHeight", "Callout", "|",
                "BulletFormatList", "NumberFormatList", "Checklist", "|", "Outdent", "Indent", "|",
                "FontColor", "BackgroundColor", "FontName", "FontSize", "|", "LowerCase", "UpperCase", "|",
                "Superscript", "Subscript", "|", "ClearFormat"
            };
            Extensions = new EditorExtension[] { EditorExtension.Standard };
        }
    }
}
