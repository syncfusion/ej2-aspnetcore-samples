using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EJ2CoreSampleBrowser.Pages.AIAssistView
{
    public class SkillsConnectorsModel : PageModel
    {
        public object[] Connectors { get; set; }
        public object[] Skills { get; set; }
        public object[] McpServers { get; set; }
        public object[] Tools { get; set; }

        public void OnGet()
        {
            Connectors = new object[]
            {
                new {
                    id = "clock",
                    name = "World clock",
                    glyph = "WC",
                    color = "#0369a1",
                    description = "Local time in any IANA time zone",
                    status = "connected",
                    enabled = true,
                    transport = "In browser",
                    tools = new object[]
                    {
                        new { id = "get_local_time", description = "Current date and time in an IANA time zone, for example Asia/Tokyo.", permission = "allow" }
                    }
                }
            };
            Skills = new object[]
            {
                new { id = "explain", name = "Explain simply", description = "Explains a topic for a newcomer.", instructions = "Explain for a beginner: short sentences, no jargon, one everyday analogy and one concrete example.", sample = "Explain what an MCP connector is" },
                new { id = "code-review", name = "Code reviewer", description = "Reviews code for bugs, security and readability.", instructions = "Review the code: list issues by severity (bug, security, readability) with a fixed snippet for each.", sample = "Review this function for bugs" },
                new { id = "diagram", name = "Diagrammer", description = "Turns processes into Mermaid diagrams.", instructions = "Answer with a Mermaid diagram in a mermaid code block and a two-sentence explanation.", sample = "Diagram how a prompt reaches an MCP server" }
            };
            McpServers = new object[]
            {
                new { id = "deepwiki", name = "DeepWiki", url = "https://mcp.deepwiki.com/mcp", glyph = "DW", color = "#2563eb", description = "Documentation of public GitHub repositories" }
            };
            Tools = new object[]
            {
                new {
                    name = "get_local_time",
                    connector = "clock",
                    description = "Current date and time in an IANA time zone, for example Asia/Tokyo.",
                    permission = "allow"
                }
            };
        }
    }
}
