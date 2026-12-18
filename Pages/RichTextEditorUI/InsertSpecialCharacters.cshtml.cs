using Microsoft.AspNetCore.Mvc.RazorPages;
using Syncfusion.EJ2.RichTextEditorUI;

namespace EJ2CoreSampleBrowser.Pages.RichTextEditorUI
{
    public class InsertSpecialCharactersModel : PageModel
    {
        public string Content { get; set; }
        public object[] ToolbarItems { get; set; }
        public EditorExtension[] Extensions { get; set; }

        public void OnGet()
        {
            Content = """
                <p style="margin-right:10px">The "Insert Special Characters" command is configured as the last item of the toolbar. Click on the command to show the special characters list, and then choose the character to be inserted in the editor through the public insertContent command.</p>
                """;
            ToolbarItems = new object[] {
                "Bold", "Italic", "Underline", "|",
                "Formats", "Alignment", "|",
                "FontColor", "BackgroundColor", "|",
                "NumberFormatList", "BulletFormatList", "Checklist", "|",
                "Link", "Image", "Table", "|",
                new {
                    id = "custom_tbar",
                    tooltipText = "Insert Special Characters",
                    actionId = "insertSpecialCharacters",
                    template = "<button class=\"e-tbar-btn e-btn\" tabindex=\"-1\" id=\"custom_tbar\" style=\"width:100%\"><div class=\"e-tbar-btn-text\" style=\"font-weight:400;\">&#937;</div></button>"
                },
                "|",
                "Undo",
                "Redo"
            };
            Extensions = new EditorExtension[] {
                EditorExtension.Basic, EditorExtension.Alignment, EditorExtension.Image, EditorExtension.Checklist,
                EditorExtension.Table, EditorExtension.BackgroundColor, EditorExtension.FontColor
            };
        }
    }
}
