using Microsoft.AspNetCore.Mvc.RazorPages;
using Syncfusion.EJ2.RichTextEditorUI;

namespace EJ2CoreSampleBrowser.Pages.RichTextEditorUI
{
    public class HtmlPreviewModel : PageModel
    {
        public string HtmlValue { get; set; }
        public string[] ToolbarItems { get; set; }
        public EditorExtension[] Extensions { get; set; }

        public void OnGet()
        {
            HtmlValue =
                "<h3>Welcome to the HTML real-time live editor!</h3>" +
                "<p>Create and edit the valid HTML code simply! You don't worry about the HTML syntax to format your text content. The WYSIWYG editor (left side view) provided the toolbar to make format text and insert images, tables, and more options.</p>" +
                "<h4>Don't worry about syntax</h4>" +
                "<p>The content editing works bi-directional, you can write the HTML code on the right-side view (code view), and changes will reflect in the WYSIWYG editor.</p>";
            ToolbarItems = new string[] {
                "Bold", "Italic", "Underline",
                "FontName", "FontSize",
                "FontColor", "BackgroundColor",
                "Formats",
                "Outdent", "Indent",
                "Link", "Image", "Table",
                "NumberedList", "BulletList", "Checklist",
                "|", "Undo", "Redo"
            };
            Extensions = new EditorExtension[] {
                EditorExtension.Basic,
                EditorExtension.FontFamily,
                EditorExtension.FontSize,
                EditorExtension.IndentOutdent,
                EditorExtension.BackgroundColor,
                EditorExtension.FontColor,
                EditorExtension.Image,
                EditorExtension.Table,
                EditorExtension.Checklist
            };
        }
    }
}
