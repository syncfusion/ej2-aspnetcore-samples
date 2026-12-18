using Microsoft.AspNetCore.Mvc.RazorPages;
using Syncfusion.EJ2.RichTextEditorUI;

namespace EJ2CoreSampleBrowser.Pages.RichTextEditorUI
{
    public class AiAssistantModel : PageModel
    {
        public string Content { get; set; }
        public string[] ToolbarItems { get; set; }
        public string[] PromptSuggestions { get; set; }
        public object[] Skills { get; set; }
        public object[] Connectors { get; set; }
        public EditorExtension[] Extensions { get; set; }

        public void OnGet()
        {
            Content = "<h3>AI Assistant in the Modern Rich Text Editor</h3><p>The Modern Rich Text Editor AI Assistant helps users create, improve, and manage content directly within the editor. Users can chat with AI, run commands on selected text or the document, ask questions, and insert or replace content with AI responses.</p><h4>Key Features</h4><ul><li><strong>Chat with AI:</strong> Ask questions and get writing assistance.</li><li><strong>AI Commands:</strong> Rewrite, summarize, expand, or proofread content.</li><li><strong>AI Query:</strong> Ask questions about the document or selected text.</li><li><strong>Insert or Replace:</strong> Add AI responses to the document or replace existing content.</li></ul><h4>Getting Started</h4><p>Select text or place the cursor in the document, choose an AI command or open the AI Assistant, enter a prompt, and review the response. You can then insert the response or use it to replace existing content.</p><blockquote><p>AI supports the writing process while users remain in control of the final content.</p></blockquote>";
            ToolbarItems = new string[] {
                "AIQuickActions", "AIAssist", "|", "Undo", "Redo", "|", "Bold", "Italic", "Underline", "|", "Formats", "Alignment", "|", "BulletFormatList", "NumberFormatList", "|", "Link", "Image", "Table"
            };
            PromptSuggestions = new string[] {
                "Improve this content",
                "Summarize this document",
                "Fix grammar and spelling"
            };
            Skills = new object[] {
                new { id = "proofread", name = "Proofread", description = "Fix spelling and grammar", sample = "Proofread the selection" },
                new { id = "outline", name = "Outline", description = "Turn notes into an outline", sample = "Outline this document" }
            };
            Connectors = new object[] {
                new { id = "web", name = "Web search", description = "Search the public web", tools = new object[] { new { id = "search" } } },
                new {
                    id = "gdrive", name = "Google Drive", serverUrl = "https://mcp.example.com/drive", status = "connected",
                    tools = new object[] { new { id = "search_files" }, new { id = "read_file" }, new { id = "list_folders" } }
                }
            };
            Extensions = new EditorExtension[] { EditorExtension.Standard };
        }
    }
}
