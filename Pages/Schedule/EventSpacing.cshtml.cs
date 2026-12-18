using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EJ2CoreSampleBrowser.Pages.Schedule;

public class EventSpacing : PageModel
{
    public List<EventSpacingData> eventData { get; set; } = new List<EventSpacingData>();
    public List<EventSpacingResource> resourceData { get; set; } = new List<EventSpacingResource>();

    // Approved Scheduler sample colors
    private readonly string[] resourceColors = { "#1aaa55", "#357cd2", "#7fa900", "#ea7a57", "#00bdae", "#f57f17" };
    private readonly string[] resourceNames = { "Nancy", "Steven", "Janet", "Andrew", "Michael", "Robert" };

    // Intentionally overlapping appointment time slots to demonstrate spacing.
    // All three slots overlap one another - no slot is isolated.
    private readonly (int startH, int startM, int endH, int endM)[] overlappingSlots =
    {
        (9, 0, 12, 0),
        (10, 0, 13, 0),
        (11, 30, 15, 0)
    };

    // Realistic business-use-case subjects (reused from Scheduler samples)
    private readonly string[] appointmentSubjects =
    {
        "Planning Meeting", "Design Review", "Sprint Standup", "Project Kickoff",
        "Code Review", "Team Sync", "Client Meeting", "QA Testing",
        "Documentation Sprint", "Lunch & Learn", "Architecture Discussion", "Retrospective"
    };

    public void OnGet()
    {
        for (int index = 0; index < resourceNames.Length; index++)
        {
            resourceData.Add(new EventSpacingResource
            {
                Id = index + 1,
                Text = resourceNames[index],
                Color = resourceColors[index]
            });
        }

        // Calculate the start of the current week (Monday)
        DateTime today = DateTime.Today;
        int mondayOffset = (int)today.DayOfWeek == 0 ? -6 : 1 - (int)today.DayOfWeek;
        DateTime weekStart = today.AddDays(mondayOffset);

        // Generate overlapping appointments for all 7 days of the current week
        int id = 1;
        for (int day = 0; day < 7; day++)
        {
            DateTime currentDate = weekStart.AddDays(day);

            for (int resourceIndex = 0; resourceIndex < resourceNames.Length; resourceIndex++)
            {
                for (int slotIndex = 0; slotIndex < overlappingSlots.Length; slotIndex++)
                {
                    var slot = overlappingSlots[slotIndex];

                    eventData.Add(new EventSpacingData
                    {
                        Id = id,
                        Subject = appointmentSubjects[(resourceIndex * overlappingSlots.Length + slotIndex) % appointmentSubjects.Length],
                        StartTime = currentDate.AddHours(slot.startH).AddMinutes(slot.startM),
                        EndTime = currentDate.AddHours(slot.endH).AddMinutes(slot.endM),
                        AttendeeId = resourceIndex + 1
                    });
                    id++;
                }
            }
        }
    }
}

public class EventSpacingData
{
    public int Id { get; set; }
    public string? Subject { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public int AttendeeId { get; set; }
}

public class EventSpacingResource
{
    public int Id { get; set; }
    public string? Text { get; set; }
    public string? Color { get; set; }
}
