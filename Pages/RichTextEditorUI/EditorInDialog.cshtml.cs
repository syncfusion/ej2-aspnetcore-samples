using Microsoft.AspNetCore.Mvc.RazorPages;
using Syncfusion.EJ2.RichTextEditorUI;

namespace EJ2CoreSampleBrowser.Pages.RichTextEditorUI
{
    public class EditorInDialogModel : PageModel
    {
        public string[] ToolbarItems { get; set; }
        public EditorExtension[] Extensions { get; set; }

        public void OnGet()
        {
            ToolbarItems = new string[] {
                "Bold", "Italic", "Underline", "|",
                "FontColor", "BackgroundColor", "|",
                "Formats", "BulletFormatList", "NumberFormatList", "Checklist", "|",
                "Link", "Image", "Table", "|",
                "Undo", "Redo"
            };
            Extensions = new EditorExtension[] {
                EditorExtension.Basic,
                EditorExtension.BackgroundColor,
                EditorExtension.FontColor,
                EditorExtension.Checklist,
                EditorExtension.Image,
                EditorExtension.Table
            };
        }
    }
}
