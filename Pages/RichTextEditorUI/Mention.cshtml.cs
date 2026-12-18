using Microsoft.AspNetCore.Mvc.RazorPages;
using Syncfusion.EJ2.RichTextEditorUI;

namespace EJ2CoreSampleBrowser.Pages.RichTextEditorUI
{
    public class MentionModel : PageModel
    {
        public string Content { get; set; }
        public string[] ToolbarItems { get; set; }
        public EditorExtension[] Extensions { get; set; }
        public object MentionUsers { get; set; }

        public void OnGet()
        {
            Content = "<h3>Mention in Modern Rich Text Editor</h3>" +
                "<p>Hello <span data-mention-id=\"maria\">@Maria Garcia</span>, welcome to the mention demo of the Modern Rich Text Editor.</p>" +
                "<p>Type @ and select a user from the suggestion list to mention them.</p>";
            ToolbarItems = new string[] {
                "Undo", "Redo", "|", "Bold", "Italic", "Underline", "Strikethrough", "|",
                "Formats", "Quote", "|", "BulletList", "NumberedList", "Checklist", "|", "Link", "Image", "Table", "|",
                "InlineCode", "SourceCode"
            };
            Extensions = new EditorExtension[] {
                EditorExtension.Basic, EditorExtension.Mention, EditorExtension.Checklist,
                EditorExtension.Image, EditorExtension.Table, EditorExtension.SourceCode
            };
        }
    }
}
