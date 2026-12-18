using Microsoft.AspNetCore.Mvc.RazorPages;
using Syncfusion.EJ2.RichTextEditorUI;

namespace EJ2CoreSampleBrowser.Pages.RichTextEditorUI
{
    public class WordImportExportModel : PageModel
    {
        public string Content { get; set; }
        public string[] ToolbarItems { get; set; }
        public object ImportWordSettings { get; set; }
        public object ExportWordSettings { get; set; }
        public EditorExtension[] Extensions { get; set; }

        public void OnGet()
        {
            Content = """
                <h3 style="text-align: center;">Software Development Project Proposal</h3><p><strong>Project:</strong> Customer Management Portal<br><strong>Prepared By:</strong> Development Team<br><strong>Department:</strong> Software Engineering</p><h4>1. Project Overview</h4><p>This proposal outlines the development of a centralized Customer Management Portal designed to simplify customer information management, improve team collaboration, and streamline daily business operations.</p><h4>2. Project Objectives</h4><ul><li>Develop a user-friendly interface for managing customer records.</li><li>Implement secure authentication and role-based access control.</li><li>Provide reporting and analytics capabilities.</li><li>Ensure responsive design across desktop and mobile devices.</li></ul><h4>3. Project Timeline</h4><table style="width: 100%; border-collapse: collapse;" border="1"><tbody><tr><th>Phase</th><th>Activity</th><th>Duration</th></tr><tr><td>Phase 1</td><td>Requirement Analysis</td><td>2 Weeks</td></tr><tr><td>Phase 2</td><td>UI/UX Design</td><td>3 Weeks</td></tr><tr><td>Phase 3</td><td>Development</td><td>6 Weeks</td></tr><tr><td>Phase 4</td><td>Testing and Deployment</td><td>3 Weeks</td></tr></tbody></table><h4>4. Expected Deliverables</h4><ol><li>Fully functional customer management application.</li><li>Technical documentation and user guides.</li><li>Test reports and deployment instructions.</li></ol><h4>5. Conclusion</h4><p>The proposed solution will improve operational efficiency, enhance data accessibility, and provide a scalable foundation for future business requirements.</p><p><strong>Prepared by:</strong><br>Software Development Team<br>Technology Solutions</p>
                """;
            ToolbarItems = new string[] {
                "Undo", "Redo", "ImportWord", "ExportWord", "|", "Bold", "Italic", "Underline", "Strikethrough", "Subscript", "Superscript", "|", "FontColor", "BackgroundColor", "|", "Formats", "Alignment", "|", "Link", "Image", "Table", "|", "NumberedList", "BulletList", "Checklist", "|", "SourceCode"
            };
            ImportWordSettings = new { serviceUrl = "https://services.syncfusion.com/aspnet/production/api/RichTextEditor/ImportFromWord" };
            ExportWordSettings = new { serviceUrl = "https://services.syncfusion.com/aspnet/production/api/RichTextEditor/ExportToDocx", fileName = "rich-text-editor-ui.docx" };
            Extensions = new EditorExtension[] {
                EditorExtension.Basic, EditorExtension.ImportExport, EditorExtension.SourceCode, EditorExtension.Alignment, EditorExtension.BackgroundColor,
                EditorExtension.FontColor, EditorExtension.Image, EditorExtension.Subscript, EditorExtension.Superscript, EditorExtension.Table, EditorExtension.Checklist
            };
        }
    }
}
