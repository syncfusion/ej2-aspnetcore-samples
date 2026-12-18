using Microsoft.AspNetCore.Mvc.RazorPages;
using Syncfusion.EJ2.RichTextEditorUI;

namespace EJ2CoreSampleBrowser.Pages.RichTextEditorUI
{
    public class FindReplaceModel : PageModel
    {
        public string Content { get; set; }
        public string[] ToolbarItems { get; set; }
        public EditorExtension[] Extensions { get; set; }

        public void OnGet()
        {
            Content = "<h3>Editor Feature Guide</h3>" +
                "<p>The Editor lets you create and edit rich content. Every editor action can be undone, and the editor keeps the selection after each command.</p>" +
                "<p>Try the following search and replace operations:</p>" +
                "<ul>" +
                    "<li><p>Search for <strong>editor</strong> to find matching occurrences. Enable <strong>Match Case</strong> to find only lowercase occurrences.</p></li>" +
                    "<li><p>Search for <strong>cat</strong> to match cat, catalog, and category. Enable <strong>Match Whole Word</strong> to find only complete word matches.</p></li>" +
                    "<li><p>Replace <strong>color</strong> with colour using <strong>Replace</strong> or <strong>Replace All</strong>, then press Ctrl+Z to undo the changes.</p></li>" +
                    "<li><p>Select the paragraph containing cat, catalog, and category, enable <strong>Find in Selection</strong>, and search for cat to find matches within the selected content.</p></li>" +
                "</ul>" +
                "<p>The cat sat on the catalog next to the category list.</p>" +
                "<p>Pick a text color, a background color, and a border color. The EDITOR applies each color to the selection.</p>";
            ToolbarItems = new string[] {
                "FindReplace", "|",
                "Bold", "Italic", "Underline", "|",
                "FontColor", "BackgroundColor", "|",
                "Formats", "|",
                "BulletList", "NumberedList", "Checklist", "|",
                "Link", "Image", "Table", "|",
                "Undo", "Redo"
            };
            Extensions = new EditorExtension[] {
                EditorExtension.Basic, EditorExtension.FindReplace, EditorExtension.BackgroundColor, EditorExtension.FontColor,
                EditorExtension.Image, EditorExtension.Table, EditorExtension.Checklist
            };
        }
    }
}
