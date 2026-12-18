using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EJ2CoreSampleBrowser.Pages.Schedule;

public class EventPlacement : PageModel
{
    public List<EventPlacementData> eventData { get; set; } = new List<EventPlacementData>();
    public List<EventPlacementResource> resourceData { get; set; } = new List<EventPlacementResource>();

    private readonly string[] subjects =
    {
        "Client review", "Design workshop", "Sprint planning", "Status call",
        "Demo rehearsal", "Code review", "Hiring interview", "Budget sync",
        "Onboarding", "Release check", "Team sync", "Product walkthrough"
    };

    private readonly int[] dayJumps = { 11, 13, 15 };

    public void OnGet()
    {
        DateTime today = DateTime.Today;
        int year = today.Year;
        int month = today.Month;
        int daysInMonth = DateTime.DaysInMonth(year, month);
        int id = 1;

        resourceData.Add(new EventPlacementResource { text = "Nancy", id = 1, color = "#df5286", designation = "Product manager" });
        resourceData.Add(new EventPlacementResource { text = "Robert", id = 2, color = "#ea7a57", designation = "Software engineer" });
        resourceData.Add(new EventPlacementResource { text = "Laura", id = 3, color = "#865fcf", designation = "Designer" });
        resourceData.Add(new EventPlacementResource { text = "Margaret", id = 4, color = "#1aaa55", designation = "Content analyst" });
        resourceData.Add(new EventPlacementResource { text = "Alice", id = 5, color = "#5978ee", designation = "Support engineer" });

        void AddEvent(int resourceId, int subjectIndex, int startDay, int startHour, int startMinute,
            int endDay, int endHour, int endMinute, bool isAllDay)
        {
            eventData.Add(new EventPlacementData
            {
                Id = id++,
                Subject = subjects[subjectIndex % subjects.Length],
                StartTime = new DateTime(year, month, startDay, isAllDay ? 0 : startHour, isAllDay ? 0 : startMinute, 0),
                EndTime = new DateTime(year, month, endDay, isAllDay ? 0 : endHour, isAllDay ? 0 : endMinute, 0),
                IsAllDay = isAllDay,
                OwnerId = resourceId
            });
        }

        // Event generation starts here.
        // Each template holds: startDay, startHour, daySpan, endHour, isAllDay.
        var eventTemplates = new[]
        {
            new object[] { 2, 0, 1, 0, true },
            new object[] { 5, 10, 1, 11, false },
            new object[] { 8, 9, 2, 13, false },
            new object[] { 13, 7, 1, 19, false },
            new object[] { 18, 9, 2, 17, false }
        };

        for (int resourceIndex = 0; resourceIndex < resourceData.Count; resourceIndex++)
        {
            EventPlacementResource resource = resourceData[resourceIndex];

            for (int index = 0; index < eventTemplates.Length; index++)
            {
                object[] template = eventTemplates[index];
                int startDay = (int)template[0];
                int startHour = (int)template[1];
                int daySpan = (int)template[2];
                int endHour = (int)template[3];
                bool isAllDay = (bool)template[4];

                int day = startDay + (resourceIndex * 2);
                while (day <= daysInMonth)
                {
                    if (day + daySpan <= daysInMonth)
                    {
                        AddEvent(resource.id, day + resourceIndex + index, day, startHour, 0,
                            day + daySpan, endHour, 0, isAllDay);
                    }
                    day += dayJumps[(day + resourceIndex) % 3];
                }
            }

            if (resource.id == 2 || resource.id == 4)
            {
                int specialDay = 7 + (resourceIndex * 4);
                if (specialDay + 1 <= daysInMonth)
                {
                    AddEvent(resource.id, specialDay, specialDay, 14, 0, specialDay + 1, 18, 0, false);
                }
            }

            if (resource.id == 1 || resource.id == 5)
            {
                int shortDay = 10 + (resourceIndex * 3);
                if (shortDay + 2 <= daysInMonth)
                {
                    AddEvent(resource.id, shortDay, shortDay, 8, 30, shortDay + 2, 9, 30, false);
                }
            }
        }

        var earlyEvents = new[]
        {
            new[] { 3, 2, 9, 4, 17 },
            new[] { 4, 5, 7, 6, 19 },
            new[] { 5, 1, 9, 3, 17 },
            new[] { 3, 6, 7, 8, 19 },
            new[] { 5, 4, 9, 6, 13 },
            new[] { 1, 10, 9, 12, 17 },
            new[] { 3, 15, 7, 16, 19 },
            new[] { 4, 9, 9, 11, 13 }
        };

        for (int index = 0; index < earlyEvents.Length; index++)
        {
            int[] appointment = earlyEvents[index];
            AddEvent(appointment[0], index, appointment[1], appointment[2], 0,
                appointment[3], appointment[4], 0, false);
        }
        // Event generation ends here.
    }
}

public class EventPlacementData
{
    public int Id { get; set; }
    public string? Subject { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public bool IsAllDay { get; set; }
    public int OwnerId { get; set; }
}

public class EventPlacementResource
{
    public string? text { get; set; }
    public int id { get; set; }
    public string? color { get; set; }
    public string? designation { get; set; }
}
