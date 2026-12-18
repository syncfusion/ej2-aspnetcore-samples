using Microsoft.AspNetCore.Mvc.RazorPages;
using Syncfusion.EJ2.RichTextEditorUI;

namespace EJ2CoreSampleBrowser.Pages.RichTextEditorUI
{
    public class MarkdownImportExportModel : PageModel
    {
        public string Content { get; set; }
        public string[] ToolbarItems { get; set; }
        public object ExportMarkdownSettings { get; set; }
        public EditorExtension[] Extensions { get; set; }

        public void OnGet()
        {
            Content = """
                ### Software Development Guidelines

                This document outlines essential guidelines for building reliable, maintainable, and scalable software applications. Following these practices helps development teams maintain code quality and improve collaboration.

                #### 1. Coding Standards

                Writing **clean and consistent code** is essential for long-term maintainability. Developers should follow established coding conventions and use *meaningful names* for variables, functions, and components.

                - Follow consistent naming conventions throughout the project.
                - Write modular and reusable components.
                - Keep functions focused on a single responsibility.
                - Document complex logic with meaningful comments.

                #### 2. Development Workflow

                A structured development workflow helps teams deliver features efficiently while maintaining application stability.

                1. Analyze the requirements and define the implementation approach.
                2. Create a dedicated branch for the feature or bug fix.
                3. Implement the changes following project coding standards.
                4. Write unit tests and verify the functionality.
                5. Submit the changes for code review before merging.

                #### 3. Code Examples

                Use `const` and `let` appropriately when declaring variables in JavaScript.

                ```javascript
                function greetUser(name) {
                    return `Hello, ${name}!`;
                }

                console.log(greetUser("Developer"));
                ```

                #### 4. Testing and Quality Assurance

                Testing is an important part of the development lifecycle. Developers should validate functionality, handle edge cases, and ensure that existing features continue to work as expected.

                - **Unit Testing:** Verify individual functions and components.
                - **Integration Testing:** Ensure different modules work together correctly.
                - **Code Review:** Identify potential issues and improve code quality.

                #### 5. Additional Resources

                For more information about JavaScript development practices, refer to the [MDN JavaScript Documentation](https://developer.mozilla.org/en-US/docs/Web/JavaScript).

                *Consistent development practices contribute to better software quality, improved collaboration, and easier maintenance.*
                """;
            ToolbarItems = new string[] {
                "Undo", "Redo", "ImportMarkdown", "ExportMarkdown", "|", "Bold", "Italic", "Strikethrough", "Link", "Image", "Table", "CodeBlock", "|", "Formats", "|", "NumberedList", "BulletList", "Checklist", "|", "SourceCode"
            };
            ExportMarkdownSettings = new { fileName = "rich-text-editor-ui.md" };
            Extensions = new EditorExtension[] {
                EditorExtension.Basic, EditorExtension.ImportExport, EditorExtension.Markdown, EditorExtension.SourceCode, EditorExtension.CodeBlock,
                EditorExtension.Image, EditorExtension.Table, EditorExtension.Checklist
            };
        }
    }
}
