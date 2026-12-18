using Microsoft.AspNetCore.Mvc.RazorPages;
using Syncfusion.EJ2.RichTextEditorUI;

namespace EJ2CoreSampleBrowser.Pages.RichTextEditorUI
{
    public class MarkdownEditorModel : PageModel
    {
        public string MarkdownValue { get; set; }
        public string[] ToolbarItems { get; set; }
        public object ExportMarkdownSettings { get; set; }
        public EditorExtension[] Extensions { get; set; }

        public void OnGet()
        {
            MarkdownValue = "### Markdown Editor\n\n" +
                "Create and format content using the Rich Text Editor and view the corresponding Markdown source in real time.\n\n" +
                "#### Editing features\n\n" +
                "- Format text using **bold**, *italic*, and ~~strikethrough~~.\n" +
                "- Insert lists, links, images, and tables.\n\n" +
                "Use **Import Markdown** to load a Markdown file and **Export Markdown** to download the editor content.";
            ToolbarItems = new string[] {
                "Undo", "Redo",
                "|", "Bold", "Italic", "Strikethrough",
                "|", "Formats",
                "NumberedList", "BulletList", "Checklist",
                "|", "Link", "Image", "Table", "CodeBlock", "|",
                "ImportMarkdown", "ExportMarkdown"
            };
            ExportMarkdownSettings = new { fileName = "markdown-editor.md" };
            Extensions = new EditorExtension[] {
                EditorExtension.Basic, EditorExtension.Markdown, EditorExtension.ImportExport, EditorExtension.CodeBlock, EditorExtension.Image, EditorExtension.Table, EditorExtension.Checklist
            };
        }
    }
}
