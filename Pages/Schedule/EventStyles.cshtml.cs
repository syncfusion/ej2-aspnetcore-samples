using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EJ2CoreSampleBrowser.Pages;

public class EventStylesModel : PageModel
{
    public List<EventStylesResource> Resources { get; set; }
    public List<EventStylesEvent> Events { get; set; }
    public List<object> StyleOptions { get; set; }
    public string[] GroupResources { get; set; } = new[] { "Resources" };

    public void OnGet()
    {
        Resources = new List<EventStylesResource>
        {
            new EventStylesResource { Id = 1, Name = "Angelo", EventColor = "#f44336", StyleColor = "red" },
            new EventStylesResource { Id = 2, Name = "Celia", EventColor = "#2196F3", StyleColor = "blue" },
            new EventStylesResource { Id = 3, Name = "Dan", EventColor = "#4CAF50", StyleColor = "green" },
            new EventStylesResource { Id = 4, Name = "Emilia", EventColor = "#FF9800", StyleColor = "orange" },
            new EventStylesResource { Id = 5, Name = "Gloria", EventColor = "#9C27B0", StyleColor = "purple" },
            new EventStylesResource { Id = 6, Name = "Hitesh", EventColor = "#009688", StyleColor = "teal" }
        };

        var today = DateTime.Today;
        Events = new List<EventStylesEvent>
        {
            new EventStylesEvent { Id = 1, Subject = "Kick-off", StartTime = today.AddHours(8), EndTime = today.AddHours(10), ResourceId = 1 },
            new EventStylesEvent { Id = 2, Subject = "Design review", StartTime = today.AddHours(11), EndTime = today.AddHours(13), ResourceId = 1 },
            new EventStylesEvent { Id = 3, Subject = "Sprint planning", StartTime = today.AddHours(9), EndTime = today.AddHours(11).AddMinutes(30), ResourceId = 2 },
            new EventStylesEvent { Id = 4, Subject = "Client call", StartTime = today.AddHours(13), EndTime = today.AddHours(14).AddMinutes(30), ResourceId = 2 },
            new EventStylesEvent { Id = 5, Subject = "Workshop", StartTime = today.AddHours(8).AddMinutes(30), EndTime = today.AddHours(12), ResourceId = 3 },
            new EventStylesEvent { Id = 6, Subject = "Retro", StartTime = today.AddHours(14), EndTime = today.AddHours(16), ResourceId = 3 },
            new EventStylesEvent { Id = 7, Subject = "Onboarding", StartTime = today.AddHours(10), EndTime = today.AddHours(12), ResourceId = 4 },
            new EventStylesEvent { Id = 8, Subject = "QA session", StartTime = today.AddHours(13), EndTime = today.AddHours(15), ResourceId = 4 },
            new EventStylesEvent { Id = 9, Subject = "Support", StartTime = today.AddHours(9), EndTime = today.AddHours(12), ResourceId = 5 },
            new EventStylesEvent { Id = 10, Subject = "Release prep", StartTime = today.AddHours(15), EndTime = today.AddHours(17), ResourceId = 5 },
            new EventStylesEvent { Id = 11, Subject = "Demo", StartTime = today.AddHours(10).AddMinutes(30), EndTime = today.AddHours(12), ResourceId = 6 },
            new EventStylesEvent { Id = 12, Subject = "Planning", StartTime = today.AddHours(14), EndTime = today.AddHours(16).AddMinutes(30), ResourceId = 6 }
        };

        StyleOptions = new List<object>
        {
            new { text = "Filled", value = "filled" },
            new { text = "Bordered", value = "bordered" },
            new { text = "Traced", value = "traced" },
            new { text = "Outlined", value = "outlined" },
            new { text = "Tonal", value = "tonal" },
            new { text = "Indented", value = "indented" },
            new { text = "Rounded", value = "rounded" },
            new { text = "Line", value = "line" },
            new { text = "Dashed", value = "dashed" }
        };
    }
}

public class EventStylesResource
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string EventColor { get; set; }
    public string StyleColor { get; set; }
}

public class EventStylesEvent
{
    public int Id { get; set; }
    public string Subject { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public int ResourceId { get; set; }
}