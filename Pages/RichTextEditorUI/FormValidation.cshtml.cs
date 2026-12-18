using Microsoft.AspNetCore.Mvc.RazorPages;
using Syncfusion.EJ2.RichTextEditorUI;

namespace EJ2CoreSampleBrowser.Pages.RichTextEditorUI
{
    public class FormValidationModel : PageModel
    {
        public string[] ToolbarItems { get; set; }
        public EditorExtension[] Extensions { get; set; }

        public void OnGet()
        {
            ToolbarItems = new string[] {
                "Undo", "Redo", "|",
                "Bold", "Italic", "Underline", "Strikethrough", "Subscript", "Superscript", "|",
                "FontColor", "BackgroundColor", "|",
                "Formats", "Alignment", "|",
                "Link", "Image", "Table", "|",
                "NumberedList", "BulletList", "Checklist", "|",
                "Quote", "SourceCode"
            };
            Extensions = new EditorExtension[] {
                EditorExtension.Basic,
                EditorExtension.Counter,
                EditorExtension.Alignment,
                EditorExtension.BackgroundColor,
                EditorExtension.FontColor,
                EditorExtension.Image,
                EditorExtension.Subscript,
                EditorExtension.Superscript,
                EditorExtension.Table,
                EditorExtension.SourceCode,
                EditorExtension.Checklist
            };
        }
    }
}
