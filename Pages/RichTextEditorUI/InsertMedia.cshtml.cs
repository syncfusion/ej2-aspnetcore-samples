using Microsoft.AspNetCore.Mvc.RazorPages;
using Syncfusion.EJ2.RichTextEditorUI;

namespace EJ2CoreSampleBrowser.Pages.RichTextEditorUI
{
    public class InsertMediaModel : PageModel
    {
        public string Content { get; set; }
        public string[] ToolbarItems { get; set; }
        public EditorExtension[] Extensions { get; set; }

        public void OnGet()
        {
            Content = """
                <p>Rich Text Editor allows inserting video and audio from online sources and the local computers where you want to insert a video and audio into your content.</p><p><b>Get started with Quick Toolbar to click on a video</b></p><p>Using the quick toolbar, users can replace, align, display, dimension, and delete the selected video.</p><p><video controls style="width: 30%;"><source src="https://cdn.syncfusion.com/ej2/richtexteditor-resources/RTE-Ocean-Waves.mp4" type="video/mp4" /></video></p><p><b>Get started with Quick Toolbar to click on an image</b></p><p>Using the quick toolbar, users can replace, align, display, dimension, and delete the selected image.</p><p><img src="https://cdn.syncfusion.com/ej2/richtexteditor-resources/RTE-Portrait.png" alt="Portrait image" style="width: 300px; height: 300px;" /></p><p><b>Get started with Quick Toolbar to click on an audio</b></p><p>Using the quick toolbar, users can replace, display, and delete the selected audio.</p><p><audio controls><source src="https://cdn.syncfusion.com/ej2/richtexteditor-resources/RTE-Audio.wav" type="audio/mp3" /></audio></p>
                """;
            ToolbarItems = new string[] {
                "Bold", "Italic", "Underline", "|",
                "Formats", "Alignment", "Quote", "NumberFormatList", "BulletFormatList", "|",
                "Link", "Image", "Audio", "Video", "|",
                "SourceCode", "Undo", "Redo"
            };
            Extensions = new EditorExtension[] {
                EditorExtension.Basic, EditorExtension.Alignment, EditorExtension.Image,
                EditorExtension.Audio, EditorExtension.Video, EditorExtension.SourceCode
            };
        }
    }
}
