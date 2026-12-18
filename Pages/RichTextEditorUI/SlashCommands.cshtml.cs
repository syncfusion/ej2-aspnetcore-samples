using Microsoft.AspNetCore.Mvc.RazorPages;
using Syncfusion.EJ2.RichTextEditorUI;

namespace EJ2CoreSampleBrowser.Pages.RichTextEditorUI
{
    public class SlashCommandsModel : PageModel
    {
        public string[] ToolbarItems { get; set; }
        public object[] SlashCommandItems { get; set; }
        public EditorExtension[] Extensions { get; set; }

        public void OnGet()
        {
            ToolbarItems = new string[] {
                "Undo", "Redo", "|", "Bold", "Italic", "Underline", "Strikethrough", "Subscript", "Superscript", "|", "FontColor", "BackgroundColor", "|", "Formats", "Alignment", "Collapsible", "|", "Link", "Image", "Table", "|", "NumberedList", "BulletList", "Checklist", "|", "Quote", "SourceCode"
            };
            SlashCommandItems = new object[] {
                "Paragraph", "Heading 1", "Heading 2", "Heading 3", "Heading 4",
                "NumberedList", "BulletList", "Checklist", "Blockquote", "Table",
                "Link", "Image", "Collapsible Paragraph", "Collapsible Heading 1",
                "Collapsible Heading 2", "Collapsible Heading 3", "Collapsible Heading 4",
                "Info", "Warning", "Error", "Success", "Note",
                new {
                    text = "Meeting Notes",
                    description = "Insert a meeting note template",
                    type = "Custom",
                    command = "MeetingNotes",
                    iconCss = "e-icons e-description"
                }, new {
                    text = "Signature",
                    description = "Insert a signature template",
                    type = "Custom",
                    command = "Signature",
                    iconCss = "e-icons e-user"
                }
            };
            Extensions = new EditorExtension[] {
                EditorExtension.Basic, EditorExtension.SlashCommand, EditorExtension.Checklist, EditorExtension.Collapsible, EditorExtension.Callout, EditorExtension.Image, EditorExtension.Table, EditorExtension.Alignment, EditorExtension.BackgroundColor, EditorExtension.FontColor, EditorExtension.Subscript, EditorExtension.Superscript, EditorExtension.SourceCode
            };
        }
    }
}
