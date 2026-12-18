using Microsoft.AspNetCore.Mvc.RazorPages;
using Syncfusion.EJ2.RichTextEditorUI;

namespace EJ2CoreSampleBrowser.Pages.RichTextEditorUI
{
    public class HtmlImportExportModel : PageModel
    {
        public string Content { get; set; }
        public string[] ToolbarItems { get; set; }
        public object ExportHtmlSettings { get; set; }
        public EditorExtension[] Extensions { get; set; }

        public void OnGet()
        {
            Content = """
                <h3>Modern Web Development Best Practices</h3><p>Building modern web applications requires a combination of clean code, responsive design, and performance optimization. Following established development practices helps teams deliver reliable and maintainable applications.</p><h4>Core Development Principles</h4><p>Developers should focus on writing <strong>semantic HTML</strong>, maintaining consistent styling, and ensuring that applications are accessible across different devices and browsers.</p><ul><li><strong>Semantic Structure:</strong> Use appropriate HTML elements to improve readability and accessibility.</li><li><strong>Responsive Design:</strong> Create layouts that adapt to different screen sizes.</li><li><strong>Performance:</strong> Optimize images, scripts, and stylesheets to reduce loading times.</li><li><strong>Accessibility:</strong> Follow accessibility guidelines to support all users.</li></ul><h4>Recommended Workflow</h4><ol><li>Plan the application structure and requirements.</li><li>Develop reusable components using modern web technologies.</li><li>Test functionality across browsers and devices.</li><li>Review performance and accessibility before deployment.</li></ol><h4>Additional Resources</h4><p>For detailed information about web standards and development techniques, visit the <a href="https://developer.mozilla.org/">MDN Web Docs</a>.</p><p><em>Following these practices helps create scalable, accessible, and user-friendly web applications.</em></p>
                """;
            ToolbarItems = new string[] {
                "Undo", "Redo", "ImportHTML", "ExportHTML", "|", "Bold", "Italic", "Underline", "Strikethrough", "Subscript", "Superscript", "|", "FontColor", "BackgroundColor", "|", "Formats", "Alignment", "|", "Link", "Image", "Table", "|", "NumberedList", "BulletList", "Checklist", "|", "SourceCode"
            };
            ExportHtmlSettings = new { fileName = "rich-text-editor-ui.html" };
            Extensions = new EditorExtension[] {
                EditorExtension.Basic, EditorExtension.ImportExport, EditorExtension.SourceCode, EditorExtension.Alignment, EditorExtension.BackgroundColor,
                EditorExtension.FontColor, EditorExtension.Image, EditorExtension.Subscript, EditorExtension.Superscript, EditorExtension.Table, EditorExtension.Checklist
            };
        }
    }
}
