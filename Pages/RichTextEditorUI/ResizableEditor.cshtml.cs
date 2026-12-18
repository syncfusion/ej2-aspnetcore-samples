
using Microsoft.AspNetCore.Mvc.RazorPages;
using Syncfusion.EJ2.RichTextEditorUI;

namespace EJ2CoreSampleBrowser.Pages.RichTextEditorUI
{
    public class ResizableEditorModel : PageModel
    {
        public string Value { get; set; }
        public string[] ToolbarItems { get; set; }
        public EditorExtension[] Extensions { get; set; }

        public void OnGet()
        {
            ToolbarItems = new string[] {
                "Undo", "Redo", "|",
                "Bold", "Italic", "Underline", "Strikethrough", "InlineCode", "|",
                "FontColor", "BackgroundColor", "|",
                "Formats", "|",
                "NumberedList", "BulletList", "Checklist", "|",
                "Quote", "HorizontalLine", "Link", "Table", "Image"
            };
            Value = "<h3>Resizable Modern Rich Text Editor</h3>" +
                "<p>The Modern Rich Text Editor provides a flexible editing experience with a resizable workspace. " +
                "You can adjust the editor dimensions to accommodate different types of content and improve your editing workflow.</p>" +
                "<h4>How to Resize</h4>" +
                "<p>Drag the resize handle located at the <strong>bottom-right corner</strong> of the editor to adjust its width and height. " +
                "The editor automatically adapts to the new dimensions while preserving your content and formatting.</p>" +
                "<h4>Key Features</h4>" +
                "<ul>" +
                "<li><strong>Flexible dimensions:</strong> Resize the editor horizontally, vertically, or in both directions.</li>" +
                "<li><strong>Minimum size:</strong> Prevent the editor from becoming too small for comfortable editing.</li>" +
                "<li><strong>Maximum size:</strong> Control how large the editor can grow within the layout.</li>" +
                "<li><strong>Content preservation:</strong> Maintain existing text and formatting while resizing.</li>" +
                "</ul>" +
                "<h4>Try It Yourself</h4>" +
                "<p>Resize the editor using the handle at the bottom-right corner. " +
                "Experiment with different dimensions and observe how the content adjusts to the available space. " +
                "You can also edit this text using the formatting options available in the toolbar.</p>";
            Extensions = new EditorExtension[] {
                EditorExtension.Basic, EditorExtension.Resize, EditorExtension.BackgroundColor, EditorExtension.FontColor,
                EditorExtension.Table, EditorExtension.Checklist, EditorExtension.Image
            };
        }
    }
}
