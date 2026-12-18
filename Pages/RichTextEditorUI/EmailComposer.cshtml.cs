
using Microsoft.AspNetCore.Mvc.RazorPages;
using Syncfusion.EJ2.RichTextEditorUI;

namespace EJ2CoreSampleBrowser.Pages.RichTextEditorUI
{
    public class EmailComposerModel : PageModel
    {
        public object EmailData { get; set; }
        public string[] ToolbarItems { get; set; }
        public EditorExtension[] Extensions { get; set; }

        public void OnGet()
        {
            EmailData = new object[] {
                new { Name = "Selma Rose", Eimg = "2", EmailId = "selma@gmail.com" },
                new { Name = "Maria", Eimg = "1", EmailId = "maria@gmail.com" },
                new { Name = "Russo Kay", Eimg = "8", EmailId = "russo@gmail.com" },
                new { Name = "Robert", Eimg = "dp", EmailId = "robert@gmail.com" },
                new { Name = "Camden Kate", Eimg = "9", EmailId = "camden@gmail.com" },
                new { Name = "Garth", Eimg = "7", EmailId = "garth@gmail.com" },
                new { Name = "Andrew James", Eimg = "pic04", EmailId = "james@gmail.com" },
                new { Name = "Olivia", Eimg = "5", EmailId = "olivia@gmail.com" },
                new { Name = "Sophia", Eimg = "6", EmailId = "sophia@gmail.com" },
                new { Name = "Margaret", Eimg = "3", EmailId = "margaret@gmail.com" },
                new { Name = "Ursula Ann", Eimg = "dp", EmailId = "ursula@gmail.com" },
                new { Name = "Laura Grace", Eimg = "4", EmailId = "laura@gmail.com" },
                new { Name = "Albert", Eimg = "pic03", EmailId = "albert@gmail.com" },
                new { Name = "William", Eimg = "10", EmailId = "william@gmail.com" }
            };
            ToolbarItems = new string[] {
                "Undo", "Redo", "|",
                "Bold", "Italic", "Underline", "Strikethrough", "|",
                "FontColor", "BackgroundColor", "|",
                "Formats", "Alignment", "|",
                "FontName", "FontSize", "|",
                "NumberFormatList", "BulletFormatList", "Checklist", "|",
                "Table", "Image", "Link", "|",
                "Subscript", "Superscript"
            };
            Extensions = new EditorExtension[] {
                EditorExtension.Basic, EditorExtension.SlashCommand, EditorExtension.FontFamily, EditorExtension.FontSize,
                EditorExtension.Alignment, EditorExtension.BackgroundColor, EditorExtension.FontColor, EditorExtension.Image,
                EditorExtension.Subscript, EditorExtension.Superscript, EditorExtension.Table, EditorExtension.Callout,
                EditorExtension.Checklist, EditorExtension.Collapsible
            };
        }
    }
}
