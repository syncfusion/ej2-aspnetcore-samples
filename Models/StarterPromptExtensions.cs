using Syncfusion.EJ2.InteractiveChat;

namespace EJ2CoreSampleBrowser.Models
{
    public static class StarterPromptExtensions
    {
        public static List<StarterPrompt> ToStarterPrompts(this IEnumerable<string> suggestions)
        {
            return suggestions.Select(text => new StarterPrompt { Label = text, Prompt = text }).ToList();
        }
    }
}
