using Microsoft.AspNetCore.Mvc.RazorPages;
using Syncfusion.EJ2.Navigations;
using Syncfusion.EJ2.RichTextEditorUI;

namespace EJ2CoreSampleBrowser.Pages.RichTextEditorUI
{
    public class TabModel : PageModel
    {
        public TabHeader SummaryHeader { get; set; }
        public TabHeader RemediesHeader { get; set; }
        public TabHeader NotesHeader { get; set; }
        public string RemediesContent { get; set; }
        public string NotesContent { get; set; }
        public string[] ToolbarItems { get; set; }
        public EditorExtension[] Extensions { get; set; }

        public void OnGet()
        {
            SummaryHeader = new TabHeader { Text = "Summary", IconCss = "e-icons e-description" };
            RemediesHeader = new TabHeader { Text = "Remedies", IconCss = "e-icons e-description" };
            NotesHeader = new TabHeader { Text = "Notes", IconCss = "e-icons e-description" };
            RemediesContent = "<div style=\"padding:16px\">Remedies Content</div>";
            NotesContent = "<div style=\"padding:16px\">Notes Content</div>";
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
