using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EJ2CoreSampleBrowser.Pages.Schedule
{
    public class UndoRedoHistoryManager : PageModel
    {
        public DateTime BaseDate { get; set; }
        public List<object> TeamTaskData { get; set; } = new List<object>();

        public void OnGet()
        {
            DateTime today = DateTime.Today;
            int diff = today.DayOfWeek == DayOfWeek.Sunday ? -6 : 1 - (int)today.DayOfWeek;
            BaseDate = today.AddDays(diff);

            AddTask(1, "Sprint Planning Meeting", 0, 9, 0, 0, 10, 30, "#1aaa55", "Plan sprint backlog and assign sprint goals to the dev team.");
            AddTask(2, "Architecture & Code Review", 0, 11, 30, 0, 13, 0, "#357cd2", "Review pull requests and discuss module decoupling strategy.");
            AddTask(3, "Customer Discussion - Enterprise Sync", 1, 10, 0, 1, 11, 30, "#7fa900", "Present upcoming calendar synchronization milestones.");
            AddTask(4, "Release Validation & Testing", 1, 13, 30, 1, 15, 0, "#ea7a57", "Validate release candidate build against regression suites.");
            AddTask(5, "UI/UX Design Alignment", 2, 9, 30, 2, 11, 0, "#00bdae", "Align on toolbar styling and history manager feedback.");
            AddTask(6, "Tech Stack Synchronization", 2, 11, 30, 2, 13, 0, "#f57f17", "Review dependency updates and pipeline optimizations.");
            AddTask(7, "Database Migration Strategy", 4, 10, 0, 4, 12, 0, "#8e24aa", "Review schema migration scripts for customer deployment.");
            AddTask(8, "Product Roadmap Discussion", 5, 11, 0, 5, 12, 30, "#357cd2", "Review upcoming quarterly goals and deliverables.");
        }

        private void AddTask(int id, string subject, int startDay, int sh, int sm, int endDay, int eh, int em, string color, string description)
        {
            TeamTaskData.Add(new
            {
                Id = id,
                Subject = subject,
                StartTime = BaseDate.AddDays(startDay).AddHours(sh).AddMinutes(sm),
                EndTime = BaseDate.AddDays(endDay).AddHours(eh).AddMinutes(em),
                CategoryColor = color,
                Description = description
            });
        }
    }
}
