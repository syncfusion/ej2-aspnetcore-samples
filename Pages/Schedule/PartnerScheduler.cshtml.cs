using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EJ2CoreSampleBrowser.Pages.Schedule;

public class PartnerScheduler : PageModel
{
    public DateTime BaseDate;
    public List<PartnerResource> Schedule1Resources = new List<PartnerResource>();
    public List<PartnerResource> Schedule2Resources = new List<PartnerResource>();
    public List<PartnerEvent> Events = new List<PartnerEvent>();
    public DateTime SelectedDate;

    public void OnGet()
    {
        BaseDate = DateTime.Today;
        SelectedDate = DateTime.Today;

        Schedule1Resources.Add(new PartnerResource { Id = 1, Text = "Arcady", Role = "Core developer", Color = "#8e24aa" });
        Schedule1Resources.Add(new PartnerResource { Id = 2, Text = "Dave", Role = "Tech Sales", Color = "#3949ab" });
        Schedule1Resources.Add(new PartnerResource { Id = 3, Text = "Henrik", Role = "Sales", Color = "#1e88e5" });
        Schedule1Resources.Add(new PartnerResource { Id = 4, Text = "Linda", Role = "Core developer", Color = "#00acc1" });
        Schedule1Resources.Add(new PartnerResource { Id = 5, Text = "Benjamin", Role = "Core developer", Color = "#00acc1" });
        Schedule1Resources.Add(new PartnerResource { Id = 6, Text = "Chloe", Role = "Core developer", Color = "#00acc1" });

        Schedule2Resources.Add(new PartnerResource { Id = 1, Text = "Maxim", Role = "Developer & UX", Color = "#43a047" });
        Schedule2Resources.Add(new PartnerResource { Id = 2, Text = "Mike", Role = "CEO", Color = "#c0ca33" });
        Schedule2Resources.Add(new PartnerResource { Id = 3, Text = "Lee", Role = "CTO", Color = "#fb8c00" });
        Schedule2Resources.Add(new PartnerResource { Id = 4, Text = "Linda", Role = "Core developer", Color = "#00acc1" });
        Schedule2Resources.Add(new PartnerResource { Id = 5, Text = "robson", Role = "Core developer", Color = "#00acc1" });
        Schedule2Resources.Add(new PartnerResource { Id = 6, Text = "Olivia", Role = "Core developer", Color = "#00acc1" });

        Events.Add(NewEvent(1, "First Task", 10, 12, 1, "#8e24aa"));
        Events.Add(NewEvent(2, "Second Task", 12, 13, 2, "#3949ab"));
        Events.Add(NewEvent(3, "Third Task", 14, 16, 3, "#1e88e5"));
        Events.Add(NewEvent(4, "Fourth Task", 8, 11, 4, "#00acc1"));
        Events.Add(NewEvent(5, "Fifth Task", 15, 17, 1, "#43a047"));
        Events.Add(NewEvent(6, "Sixth Task", 16, 18, 2, "#c0ca33"));
    }

    private PartnerEvent NewEvent(int id, string subject, int startHour, int endHour, int resourceId, string color)
    {
        return new PartnerEvent
        {
            Id = id,
            Subject = subject,
            StartTime = BaseDate.AddHours(startHour),
            EndTime = BaseDate.AddHours(endHour),
            ResourceId = resourceId,
            CategoryColor = color
        };
    }
}

public class PartnerResource
{
    public int Id { get; set; }
    public string Text { get; set; }
    public string Role { get; set; }
    public string Color { get; set; }
}

public class PartnerEvent
{
    public int Id { get; set; }
    public string Subject { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public int ResourceId { get; set; }
    public string CategoryColor { get; set; }
}
