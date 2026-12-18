
using Microsoft.AspNetCore.Mvc.RazorPages;
using Syncfusion.EJ2.RichTextEditorUI;

namespace EJ2CoreSampleBrowser.Pages.RichTextEditorUI
{
    public class ForumDiscussionModel : PageModel
    {
        public string[] ToolbarItems { get; set; }
        public EditorExtension[] Extensions { get; set; }
        public object Comments { get; set; }

        public void OnGet()
        {
            ToolbarItems = new string[] {
                "Bold", "Italic", "Underline", "|",
                "FontColor", "BackgroundColor", "|",
                "Formats", "BulletFormatList", "NumberFormatList", "Checklist", "|",
                "Link", "Image", "Table", "|", "Undo", "Redo"
            };
            Extensions = new EditorExtension[] {
                EditorExtension.Basic, EditorExtension.Image, EditorExtension.Checklist,
                EditorExtension.Table, EditorExtension.BackgroundColor, EditorExtension.FontColor
            };
            Comments = new object[] {
                new {
                    id = 1,
                    author = "Jane Smith",
                    image = "2.png",
                    content = "Has anyone tried the new <b>rich text editor</b>? I love how clean the toolbar looks now.",
                    date = "Sep 3, 2026",
                    time = "02:10 PM"
                },
                new {
                    id = 2,
                    author = "Mark Johnson",
                    image = "3.png",
                    content = "I am also enjoying the updated UI. The <i>inline editing</i> experience feels really smooth!",
                    date = "Sep 3, 2026",
                    time = "10:24 AM"
                }
            };
        }
    }
}
