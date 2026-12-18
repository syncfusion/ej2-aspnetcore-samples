using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EJ2CoreSampleBrowser.Pages.Schedule;

public class FrozenRows : PageModel
{
    public DateTime SelectedDate { get; set; }

    public List<FrozenRowsResource> ResourceData { get; set; } = new List<FrozenRowsResource>();

    public List<FrozenRowsEvent> EventData { get; set; } = new List<FrozenRowsEvent>();

    private readonly List<FrozenRowsBlock> primaryBlocks = new List<FrozenRowsBlock>
    {
        CreateBlock("Sprint Planning", "Engineering Manager", "Delivery Lead", "Product Manager", "Tech Lead", "Scrum Master"),
        CreateBlock("Architecture Review", "Engineering Manager", "Tech Lead", "Senior Developer"),
        CreateBlock("Feature Development", "Tech Lead", "Senior Developer", "Developer"),
        CreateBlock("Code Review & Refactoring", "Senior Developer", "Developer"),
        CreateBlock("QA Regression Suite", "QA Lead", "QA Engineer"),
        CreateBlock("UX Design Sprint", "UX Designer"),
        CreateBlock("Release Readiness", "Engineering Manager", "Delivery Lead", "QA Lead", "DevOps Engineer"),
        CreateBlock("CI/CD Pipeline Optimization", "DevOps Engineer"),
        CreateBlock("Client Demos & Feedback", "Product Manager", "Business Analyst"),
        CreateBlock("Scrum Ceremonies", "Scrum Master"),
        CreateBlock("Support Queue Triage", "Support Engineer"),
        CreateBlock("Production Deployment", "DevOps Engineer", "Tech Lead", "Engineering Manager"),
        CreateBlock("Performance Tuning", "Senior Developer", "QA Engineer"),
        CreateBlock("Research Spike", "Developer"),
        CreateBlock("Stakeholder Sync", "Engineering Manager", "Product Manager", "Business Analyst"),
        CreateBlock("Mentoring & Onboarding", "Tech Lead", "Senior Developer", "Intern"),
        CreateBlock("Security Audit & Compliance", "DevOps Engineer", "Tech Lead", "Engineering Manager"),
        CreateBlock("Design Review Session", "UX Designer", "Product Manager"),
        CreateBlock("Bug Triage", "QA Lead", "Developer"),
        CreateBlock("Tech Debt Analysis", "Tech Lead", "Senior Developer", "Developer"),
        CreateBlock("User Story Mapping", "Product Manager", "Scrum Master", "Business Analyst"),
        CreateBlock("API Gateway Migration", "Senior Developer", "DevOps Engineer"),
        CreateBlock("Accessibility Audit", "UX Designer", "QA Engineer"),
        CreateBlock("Database Optimization", "Senior Developer", "Developer", "QA Engineer")
    };

    private readonly double[][] dayPatterns =
    {
        new double[] { 4.5, 5 },
        new double[] { 5, 4.5 },
        new double[] { 3, 3.5, 3 },
        new double[] { 6, 3.5 },
        new double[] { 3.5, 6 },
        new double[] { 4, 5.5 },
        new double[] { 5.5, 4 },
        new double[] { 3, 3, 3.5 }
    };

    public void OnGet()
    {
        DateTime today = DateTime.Today;
        int mondayOffset = today.DayOfWeek == DayOfWeek.Sunday ? -6 : 1 - (int)today.DayOfWeek;
        DateTime weekStart = today.AddDays(mondayOffset);

        SelectedDate = weekStart;
        ResourceData = GetResourceData();
        EventData = BuildAppointments(weekStart);
    }

    private static FrozenRowsBlock CreateBlock(string subject, params string[] roles)
    {
        return new FrozenRowsBlock
        {
            Subject = subject,
            Roles = roles.ToList()
        };
    }

    private List<FrozenRowsResource> GetResourceData()
    {
        return new List<FrozenRowsResource>
        {
            new FrozenRowsResource
            {
                Id = 1,
                Text = "Amelia Watson",
                Designation = "Engineering Manager",
                Color = "#ea7a57",
                Fixed = true
            },
            new FrozenRowsResource
            {
                Id = 2,
                Text = "Daniel Carter",
                Designation = "Delivery Lead",
                Color = "#357cd2",
                Fixed = true
            },
            new FrozenRowsResource
            {
                Id = 3,
                Text = "Sophia Reynolds",
                Designation = "Product Manager",
                Color = "#7fa900",
                Fixed = false
            },
            new FrozenRowsResource
            {
                Id = 4,
                Text = "Liam Foster",
                Designation = "Tech Lead",
                Color = "#df5286",
                Fixed = false
            },
            new FrozenRowsResource
            {
                Id = 5,
                Text = "Olivia Bennett",
                Designation = "Senior Developer",
                Color = "#00bdae",
                Fixed = false
            },
            new FrozenRowsResource
            {
                Id = 6,
                Text = "Noah Mitchell",
                Designation = "Senior Developer",
                Color = "#fec200",
                Fixed = false
            },
            new FrozenRowsResource
            {
                Id = 7,
                Text = "Emma Collins",
                Designation = "Developer",
                Color = "#5978ee",
                Fixed = false
            },
            new FrozenRowsResource
            {
                Id = 8,
                Text = "Ethan Brooks",
                Designation = "Developer",
                Color = "#1aaa55",
                Fixed = false
            },
            new FrozenRowsResource
            {
                Id = 9,
                Text = "Ava Morgan",
                Designation = "Developer",
                Color = "#865fcf",
                Fixed = false
            },
            new FrozenRowsResource
            {
                Id = 10,
                Text = "Lucy Hayes",
                Designation = "QA Lead",
                Color = "#f57f17",
                Fixed = false
            },
            new FrozenRowsResource
            {
                Id = 11,
                Text = "Mason Clark",
                Designation = "QA Engineer",
                Color = "#cb6bb2",
                Fixed = false
            },
            new FrozenRowsResource
            {
                Id = 12,
                Text = "Isla Turner",
                Designation = "UX Designer",
                Color = "#56ca85",
                Fixed = false
            },
            new FrozenRowsResource
            {
                Id = 13,
                Text = "Leo Parker",
                Designation = "UX Designer",
                Color = "#e91e63",
                Fixed = false
            },
            new FrozenRowsResource
            {
                Id = 14,
                Text = "Chloe Diaz",
                Designation = "Scrum Master",
                Color = "#00bcd4",
                Fixed = false
            },
            new FrozenRowsResource
            {
                Id = 15,
                Text = "Henry Walsh",
                Designation = "DevOps Engineer",
                Color = "#ff9800",
                Fixed = false
            },
            new FrozenRowsResource
            {
                Id = 16,
                Text = "Grace Simmons",
                Designation = "Business Analyst",
                Color = "#9c27b0",
                Fixed = false
            },
            new FrozenRowsResource
            {
                Id = 17,
                Text = "Oscar Reed",
                Designation = "Support Engineer",
                Color = "#3f51b5",
                Fixed = false
            },
            new FrozenRowsResource
            {
                Id = 18,
                Text = "Ruby Nash",
                Designation = "Developer",
                Color = "#8bc34a",
                Fixed = false
            },
            new FrozenRowsResource
            {
                Id = 19,
                Text = "Aiden Cole",
                Designation = "Developer",
                Color = "#ff5722",
                Fixed = false
            },
            new FrozenRowsResource
            {
                Id = 20,
                Text = "Zoe Ellis",
                Designation = "Intern",
                Color = "#795548",
                Fixed = false
            }
        };
    }

    private List<FrozenRowsBlock> GetMemberBlocks(string designation)
    {
        return primaryBlocks
            .Where(block => block.Roles.Contains(designation, StringComparer.Ordinal))
            .ToList();
    }

    private List<FrozenRowsEvent> BuildAppointments(DateTime weekStart)
    {
        List<FrozenRowsEvent> appointments = new List<FrozenRowsEvent>();
        int id = 1;

        foreach (FrozenRowsResource member in ResourceData)
        {
            List<FrozenRowsBlock> pool = GetMemberBlocks(member.Designation);

            for (int day = 0; day < 5; day++)
            {
                DateTime dayDate = weekStart.AddDays(day);
                int patternIndex = (member.Id * 7 + day * 13) % dayPatterns.Length;
                double[] pattern = dayPatterns[patternIndex];
                double cursor = 9;

                for (int slot = 0; slot < pattern.Length; slot++)
                {
                    double duration = pattern[slot];

                    FrozenRowsBlock block = pool.Count > 0
                        ? pool[(member.Id * 3 + day * 5 + slot * 7) % pool.Count]
                        : new FrozenRowsBlock
                        {
                            Subject = "Focus Time",
                            Roles = new List<string>()
                        };

                    int startHour = (int)Math.Floor(cursor);
                    int startMinute = (int)((cursor % 1) * 60);
                    DateTime startTime = new DateTime(dayDate.Year, dayDate.Month, dayDate.Day, startHour, startMinute, 0);

                    appointments.Add(
                        new FrozenRowsEvent
                        {
                            Id = id++,
                            Subject = block.Subject,
                            StartTime = startTime,
                            EndTime = startTime.AddHours(duration),
                            MemberId = member.Id
                        }
                    );

                    cursor += duration + 0.5;
                }
            }
        }

        return appointments;
    }
}

public class FrozenRowsResource
{
    public int Id { get; set; }

    public string Text { get; set; } = string.Empty;

    public string Designation { get; set; } = string.Empty;

    public string Color { get; set; } = string.Empty;

    public bool Fixed { get; set; }
}

public class FrozenRowsEvent
{
    public int Id { get; set; }

    public string Subject { get; set; } = string.Empty;

    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    public int MemberId { get; set; }
}

public class FrozenRowsBlock
{
    public string Subject { get; set; } = string.Empty;

    public List<string> Roles { get; set; } = new List<string>();
}

