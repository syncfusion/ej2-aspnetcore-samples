using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;
using Syncfusion.EJ2.Schedule;

namespace EJ2CoreSampleBrowser.Pages.Schedule
{
    public class TimelineZooming : PageModel
    {
        public List<ZoomEvent> ZoomEvents { get; private set; }
        public List<OwnerData> Owners { get; private set; }
        public string[] ResourceNames { get; private set; }
        public string InitialZoomKey { get; private set; }
        public int InitialZoomIndex { get; private set; }
        public int MaxZoomIndex { get; private set; }
        public DateTime SelectedDate { get; private set; }

        public void OnGet()
        {
            int currentYear = DateTime.Today.Year;

            List<ZoomEvent> eventData = new List<ZoomEvent>();

            // January to May
            eventData.Add(CreateZoomEvent(1, "Project Kickoff", currentYear, 1, 5, 8, 1));
            eventData.Add(CreateZoomEvent(2, "Requirements Gathering", currentYear, 2, 15, 18, 2));
            eventData.Add(CreateZoomEvent(3, "Database Design", currentYear, 3, 10, 13, 3));
            eventData.Add(CreateZoomEvent(4, "UI Design", currentYear, 4, 8, 11, 1));
            eventData.Add(CreateZoomEvent(5, "API Development", currentYear, 5, 3, 6, 2));
            eventData.Add(CreateZoomEvent(6, "Database Optimization", currentYear, 6, 8, 11, 3));

            // June
            eventData.Add(CreateZoomEvent(7, "Mid-Year Planning", currentYear, 6, 2, 5, 5));
            eventData.Add(CreateZoomEvent(8, "Performance Tuning", currentYear, 6, 7, 10, 2));
            eventData.Add(CreateZoomEvent(9, "Security Assessment", currentYear, 6, 11, 14, 3));
            eventData.Add(CreateZoomEvent(10, "Design System Review", currentYear, 6, 15, 18, 1));
            eventData.Add(CreateZoomEvent(11, "Release Development", currentYear, 6, 15, 18, 2));
            eventData.Add(CreateZoomEvent(12, "Database Security Audit", currentYear, 6, 15, 18, 3));
            eventData.Add(CreateZoomEvent(13, "Regression Test Cycle", currentYear, 6, 15, 18, 4));
            eventData.Add(CreateZoomEvent(14, "Release Coordination", currentYear, 6, 15, 18, 5));
            eventData.Add(CreateZoomEvent(15, "CI/CD Pipeline Review", currentYear, 6, 15, 18, 6));
            eventData.Add(CreateZoomEvent(16, "Accessibility Review", currentYear, 6, 16, 18, 1));
            eventData.Add(CreateZoomEvent(17, "Integration Testing", currentYear, 6, 16, 19, 4));
            eventData.Add(CreateZoomEvent(18, "Deployment Validation", currentYear, 6, 17, 20, 6));

            // July
            eventData.Add(CreateZoomEvent(20, "User Acceptance Testing", currentYear, 7, 2, 5, 4));
            eventData.Add(CreateZoomEvent(21, "Mobile Design Review", currentYear, 7, 6, 9, 1));
            eventData.Add(CreateZoomEvent(22, "Service Layer Refactoring", currentYear, 7, 10, 13, 2));
            eventData.Add(CreateZoomEvent(23, "Product Design Workshop", currentYear, 7, 15, 18, 1));
            eventData.Add(CreateZoomEvent(24, "Feature Development Sprint", currentYear, 7, 15, 18, 2));
            eventData.Add(CreateZoomEvent(25, "Database Migration", currentYear, 7, 15, 18, 3));
            eventData.Add(CreateZoomEvent(26, "Feature Validation", currentYear, 7, 15, 18, 4));
            eventData.Add(CreateZoomEvent(27, "Sprint Coordination", currentYear, 7, 15, 18, 5));
            eventData.Add(CreateZoomEvent(28, "Production Deployment", currentYear, 7, 15, 18, 6));
            eventData.Add(CreateZoomEvent(29, "UI Polish and Review", currentYear, 7, 16, 19, 1));
            eventData.Add(CreateZoomEvent(30, "Performance Verification", currentYear, 7, 16, 19, 4));
            eventData.Add(CreateZoomEvent(31, "Release Readiness Review", currentYear, 7, 17, 20, 5));
            eventData.Add(CreateZoomEvent(32, "Infrastructure Monitoring", currentYear, 7, 17, 20, 6));

            // August to December
            eventData.Add(CreateZoomEvent(34, "Documentation Sprint", currentYear, 8, 3, 6, 1));
            eventData.Add(CreateZoomEvent(35, "Production Monitoring", currentYear, 9, 8, 11, 6));
            eventData.Add(CreateZoomEvent(36, "Feature Enhancement", currentYear, 10, 5, 8, 2));
            eventData.Add(CreateZoomEvent(37, "Year-End Testing", currentYear, 11, 4, 7, 4));
            eventData.Add(CreateZoomEvent(38, "Year-End Release", currentYear, 12, 15, 18, 5));

            ZoomEvents = eventData;

            List<OwnerData> ownerData = new List<OwnerData>();
            ownerData.Add(new OwnerData { Id = 1, Text = "Alice", Designation = "Designer", Initial = "A", Color = "#ea7a57", ImageSrc = "alice" });
            ownerData.Add(new OwnerData { Id = 2, Text = "James", Designation = "Developer", Initial = "J", Color = "#7fa900", ImageSrc = "EmployeeShiftImage/James" });
            ownerData.Add(new OwnerData { Id = 3, Text = "Grace", Designation = "DB Administrator", Initial = "G", Color = "#5978ee", ImageSrc = "EmployeeShiftImage/Grace" });
            ownerData.Add(new OwnerData { Id = 4, Text = "David", Designation = "Quality Analyst", Initial = "D", Color = "#fec200", ImageSrc = "EmployeeShiftImage/David" });
            ownerData.Add(new OwnerData { Id = 5, Text = "Emma", Designation = "Project Manager", Initial = "E", Color = "#df5286", ImageSrc = "EmployeeShiftImage/Emma" });
            ownerData.Add(new OwnerData { Id = 6, Text = "Olivia", Designation = "DevOps Engineer", Initial = "O", Color = "#00bdae", ImageSrc = "EmployeeShiftImage/Olivia" });
            Owners = ownerData;

            ResourceNames = new string[] { "Owners" };

            // Ten zoom presets are declared in TimelineZooming.cshtml; the initial
            // preset is "year-compact" (index 0), the last is "day-wide" (index 9).
            InitialZoomKey = "year-compact";
            InitialZoomIndex = 0;
            MaxZoomIndex = 9;
            SelectedDate = new DateTime(currentYear, 6, 1);
        }

        private static ZoomEvent CreateZoomEvent(int id, string subject, int year, int month, int startDay, int endDay, int ownerId)
        {
            return new ZoomEvent
            {
                Id = id,
                Subject = subject,
                StartTime = new DateTime(year, month, startDay, 0, 0, 0),
                EndTime = new DateTime(year, month, endDay, 0, 0, 0),
                OwnerId = ownerId
            };
        }

        public class ZoomEvent
        {
            public int Id { get; set; }
            public string Subject { get; set; }
            public DateTime StartTime { get; set; }
            public DateTime EndTime { get; set; }
            public int OwnerId { get; set; }
        }

        public class OwnerData
        {
            public int Id { get; set; }
            public string Text { get; set; }
            public string Designation { get; set; }
            public string Initial { get; set; }
            public string Color { get; set; }
            public string ImageSrc { get; set; }
        }
    }
}
