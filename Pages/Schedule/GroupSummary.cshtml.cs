using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EJ2CoreSampleBrowser.Pages.Schedule;

public class GroupSummary : PageModel
{
    public DateTime SelectedDate { get; private set; }
    public List<DepartmentData> Departments { get; private set; } = new();
    public List<DoctorData> Doctors { get; private set; } = new();
    public List<AppointmentDatas> Appointments { get; private set; } = new();

    public void OnGet()
    {
        SelectedDate = DateTime.Today;
        Departments = GetDepartments();
        Doctors = GetDoctors();
        Appointments = GenerateAppointments(Doctors, SelectedDate);
    }

    private static List<DepartmentData> GetDepartments() => new()
    {
        new() { Id = 1, Text = "Cardiology", Color = "#357cd2", Expanded = true },
        new() { Id = 2, Text = "Neurology", Color = "#df5286", Expanded = false },
        new() { Id = 3, Text = "Orthopedics", Color = "#1aaa55", Expanded = true }
    };

    private static List<DoctorData> GetDoctors() => new()
    {
        new() { Id = 1, Text = "Doctor John", Role = "Cardiologist", DepartmentId = 1, Color = "#357cd2" },
        new() { Id = 2, Text = "Doctor David", Role = "Cardiologist", DepartmentId = 1, Color = "#5978ee" },
        new() { Id = 3, Text = "Doctor Emma", Role = "Cardiologist", DepartmentId = 1, Color = "#00bdae" },
        new() { Id = 4, Text = "Doctor Sarah", Role = "Neurologist", DepartmentId = 2, Color = "#df5286" },
        new() { Id = 5, Text = "Doctor James", Role = "Neurologist", DepartmentId = 2, Color = "#865fcf" },
        new() { Id = 6, Text = "Doctor Alex", Role = "Neurologist", DepartmentId = 2, Color = "#e56590" },
        new() { Id = 7, Text = "Doctor Wilson", Role = "Orthopedic Surgeon", DepartmentId = 3, Color = "#1aaa55" },
        new() { Id = 8, Text = "Doctor Sophia", Role = "Orthopedic Surgeon", DepartmentId = 3, Color = "#e8a317" },
        new() { Id = 9, Text = "Doctor Noah", Role = "Orthopedic Surgeon", DepartmentId = 3, Color = "#6f42c1" }
    };

    private static List<AppointmentDatas> GenerateAppointments(IReadOnlyCollection<DoctorData> doctors, DateTime selectedDate)
    {
        var data = new List<AppointmentDatas>();
        int mondayOffset = ((int)selectedDate.DayOfWeek + 6) % 7;
        DateTime weekStart = selectedDate.Date.AddDays(-mondayOffset);
        int daySeed = weekStart.Year * 400 + weekStart.Month * 31 + weekStart.Day;
        int id = 1;

        foreach (DoctorData doctor in doctors)
        {
            for (int day = 0; day < 7; day++)
            {
                bool weekend = day > 4;
                int count = weekend
                    ? (Seeded(daySeed + doctor.Id * 7 + day) > 0.6 ? 1 : 0)
                    : 1 + (int)Math.Floor(Seeded(daySeed + doctor.Id * 11 + day * 3) * 3);
                int cursor = 9;

                for (int index = 0; index < count; index++)
                {
                    int duration = 1 + (int)Math.Floor(Seeded(daySeed + doctor.Id * 5 + day * 13 + index) * 3);
                    if (cursor + duration > 17) { break; }
                    DateTime start = weekStart.AddDays(day).AddHours(cursor);
                    string type = Seeded(daySeed + doctor.Id * 3 + day * 5 + index) > 0.75
                        ? "Procedure"
                        : "Patient Consultation";
                    data.Add(new AppointmentDatas
                    {
                        Id = id++, Subject = type, Type = type, StartTime = start,
                        EndTime = start.AddHours(duration), DoctorId = doctor.Id,
                        DepartmentId = doctor.DepartmentId
                    });
                    cursor += duration + (int)Math.Floor(Seeded(daySeed + index + day + doctor.Id) * 2);
                }
            }
        }
        return data;
    }

    private static double Seeded(int seed)
    {
        double value = Math.Sin(seed) * 10000;
        return value - Math.Floor(value);
    }
}

public class DepartmentData
{
    public int Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public bool Expanded { get; set; }
}

public class DoctorData
{
    public int Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public int DepartmentId { get; set; }
    public string Color { get; set; } = string.Empty;
}

public class AppointmentDatas
{
    public int Id { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public int DoctorId { get; set; }
    public int DepartmentId { get; set; }
}
