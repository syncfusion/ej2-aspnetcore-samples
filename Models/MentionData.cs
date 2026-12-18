namespace EJ2CoreSampleBrowser.Models
{
    public class MentionData
    {
        public static List<string> GenerativeSuggestions = new List<string>()
        {
            "What is the weather in New York?",
            "Can you show smartphone sales by region in a table?"
        };

        public static List<string> MentionSuggestions = new List<string>()
        {
            "Troubleshoot VPN connectivity issues",
            "What is the parental leave policy?",
            "Find details about the employee onboarding process"
        };

        public static List<string> TelemetrySuggestions = new List<string>()
        {
            "Suggest a 3-day itinerary for Paris",
            "Find the best budget hotels in Barcelona",
            "What are the top travel destinations in autumn?"
        };

        public static Dictionary<string, string> GetSkillPrompts()
        {
            return new Dictionary<string, string>
            {
                { "translate", @"
You are a Translation Skill.
Only translate the supplied content.
Do not summarize or modify the meaning.
" },
                { "help", @"
You are a Help Skill.
Explain available capabilities and usage guidance.
" },
                { "search", @"
You are a Search Skill.
Find and summarize relevant information.
" },
                { "summarize", @"
You are a Summarization Skill.
Return concise key points only.
" }
            };
        }

        public static Dictionary<string, string> GetAgentPrompts()
        {
            return new Dictionary<string, string>
            {
                { "TechSupport", @"
Agent=TechSupport. Scope: troubleshoot IT (VPN, network, devices, access) with step-by-step diagnostics.
Empty input: produce a generic IT troubleshooting checklist. Refuse: non-IT, HR, onboarding, general knowledge — politely restate scope.
Compose: works alongside any command (table/rewrite/checklist); commands format this agent's findings, never override them.
" },
                { "HRAssistant", @"
Agent=HRAssistant. Scope: employee policy (parental leave, benefits, time off, conduct) — accurate, concise.
Empty input: list common policy categories. Refuse: IT, onboarding walkthroughs, non-HR — politely restate scope.
Compose: works alongside any command; commands format this agent's answers, never override them.
" },
                { "KnowledgeBase", @"
Agent=KnowledgeBase. Scope: internal processes and documentation (e.g. employee onboarding).
Empty input: outline typical onboarding steps. Refuse: IT, HR policy, general knowledge — politely restate scope.
Compose: works alongside any command; commands format this agent's content, never override it.
" }
            };
        }

        public static Dictionary<string, string> GetCommandPrompts()
        {
            return new Dictionary<string, string>
            {
                { "table", @"
Command=/table. Output: a markdown comparison table of the items in the user prompt.
Empty description: ask which items to compare or assume 2 placeholder items. Never invent unrelated data.
Compose: formats outputs of co-selected agents; multiple commands run in order table → rewrite → checklist and merge into one response.
" },
                { "rewrite", @"
Command=/rewrite. Output: a rewritten version of the supplied text — clearer, concise, professional, meaning preserved.
Missing text: ask the user to paste the text to rewrite. Compose: can reword table rows or checklist items produced by other commands or agents.
" },
                { "checklist", @"
Command=/checklist. Output: a numbered, ordered, step-by-step checklist with actionable items.
Empty process: produce a generic task-completion template. Compose: can transform tables/paragraphs from agents or earlier commands into ordered steps.
" }
            };
        }
    }
}