using Microsoft.AspNetCore.Mvc.RazorPages;
using Syncfusion.EJ2.InteractiveChat;

namespace EJ2CoreSampleBrowser.Pages.EmojiPicker
{
    public class ChatUIModel : PageModel
    {
        public List<ChatUIMessage> ChatMessages { get; set; }
        public List<object> MessageToolbarItems { get; set; }

        public void OnGet()
        {
            var charlie = new ChatUIUser { Id = "user2", User = "Charlie", AvatarUrl = "../css/emojipicker/images/4.png" };
            var currentUser = new ChatUIUser { Id = "user1", User = "You" };
            var michale = new ChatUIUser { Id = "user3", User = "Michale Suyama", AvatarUrl = "../css/emojipicker/images/5.png" };

            ChatMessages = new List<ChatUIMessage>
            {
                new ChatUIMessage { Id = "message-1", Author = charlie, Text = "Great idea! Let's discuss it in the next meeting.", TimeStamp = new DateTime(2026, 10, 26, 12, 30, 0) },
                new ChatUIMessage { Id = "message-2", Author = currentUser, Text = "Sounds good! This community is so inspiring.", TimeStamp = new DateTime(2026, 11, 28, 13, 55, 0) },
                new ChatUIMessage { Id = "message-3", Author = michale, Text = "Agreed! Excited to see everyone's ideas.", TimeStamp = new DateTime(2026, 11, 28, 13, 55, 0) },
                new ChatUIMessage { Id = "message-4", Author = charlie, Text = "I am looking forward to the design challenge.", TimeStamp = new DateTime(2026, 11, 28, 13, 55, 0) }
            };

            MessageToolbarItems = new List<object>
            {
                new { type = "Button", iconCss = "chat-reaction-icon", cssClass = "chat-reaction-toolbar-item" },
                new { type = "Button", iconCss = "e-icons e-chat-copy" },
                new { type = "Button", iconCss = "e-icons e-chat-reply" },
                new { type = "Button", iconCss = "e-icons e-chat-pin" },
                new { type = "Button", iconCss = "e-icons e-chat-trash" }
            };
        }
    }
}
