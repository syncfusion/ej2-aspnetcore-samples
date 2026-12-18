
using Microsoft.AspNetCore.Mvc.RazorPages;
using Syncfusion.EJ2.RichTextEditorUI;

namespace EJ2CoreSampleBrowser.Pages.RichTextEditorUI
{
    public class MethodsModel : PageModel
    {
        public string[] ToolbarItems { get; set; }
        public EditorExtension[] Extensions { get; set; }

        public void OnGet()
        {
            ToolbarItems = new string[] {
                "Bold", "Italic", "Underline", "|",
                "FontColor", "BackgroundColor", "|",
                "Formats", "|",
                "Link", "Image", "Video", "Audio", "Table", "|",
                "NumberFormatList", "BulletFormatList", "Checklist", "|",
                "Undo", "Redo"
            };
            Extensions = new EditorExtension[] {
                EditorExtension.Basic, EditorExtension.BackgroundColor, EditorExtension.FontColor,
                EditorExtension.Table, EditorExtension.Checklist, EditorExtension.Image, EditorExtension.Video, EditorExtension.Audio, EditorExtension.Markdown
            };
        }
    }
}
