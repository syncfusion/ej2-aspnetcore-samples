using System.Collections.Generic;

namespace EJ2CoreSampleBrowser.Models;

public class ProjectData
{
    public string ProjectId { get; set; } = string.Empty;
    public string Project { get; set; } = string.Empty;
    public string Team { get; set; } = string.Empty;
    public string Stage { get; set; } = string.Empty;
    public string LatestUpdate { get; set; } = string.Empty;
    public string Owner { get; set; } = string.Empty;

    public static List<ProjectData> GetAllRecords()
    {
        return new List<ProjectData>
        {
            new() { ProjectId = "PRJ-1001", Project = "Cloud Migration", Team = "Infrastructure", Stage = "Planning", LatestUpdate = "Data assessment completed", Owner = "Maya Patel" },
            new() { ProjectId = "PRJ-1002", Project = "Design System", Team = "Product Design", Stage = "Design Review", LatestUpdate = "Component library updated", Owner = "Ethan Cole" },
            new() { ProjectId = "PRJ-1003", Project = "Analytics Workspace", Team = "Data Engineering", Stage = "Testing", LatestUpdate = "Data validation completed", Owner = "Sofia Chen" },
            new() { ProjectId = "PRJ-1004", Project = "Customer Portal", Team = "Cloud Services", Stage = "In Progress", LatestUpdate = "Design workshop booked", Owner = "Arjun Rao" },
            new() { ProjectId = "PRJ-1005", Project = "Learning Hub", Team = "Content Design", Stage = "Planning", LatestUpdate = "Data insights reviewed", Owner = "Nina Costa" },
            new() { ProjectId = "PRJ-1006", Project = "Security Dashboard", Team = "Platform Team", Stage = "Testing", LatestUpdate = "Cloud readiness verified", Owner = "Lucas Meyer" },
            new() { ProjectId = "PRJ-1007", Project = "Data Studio", Team = "Business Intelligence", Stage = "In Progress", LatestUpdate = "Dashboard design approved", Owner = "Clara Bennett" },
            new() { ProjectId = "PRJ-1008", Project = "Partner Connect", Team = "Platform Design", Stage = "Design Review", LatestUpdate = "Partner onboarding streamlined", Owner = "Owen Blake" },
            new() { ProjectId = "PRJ-1009", Project = "Cloud Security Center", Team = "Security", Stage = "Testing", LatestUpdate = "Cloud policy checks completed", Owner = "Jonas Berg" },
            new() { ProjectId = "PRJ-1010", Project = "Revenue Analytics", Team = "Data Science", Stage = "Planning", LatestUpdate = "Forecast model created", Owner = "Emma Wilson" },
            new() { ProjectId = "PRJ-1011", Project = "Design Studio", Team = "Creative Design", Stage = "Discovery", LatestUpdate = "Brand assets approved", Owner = "William Scott" },
            new() { ProjectId = "PRJ-1012", Project = "Cloud Operations", Team = "Infrastructure", Stage = "Development", LatestUpdate = "Cloud monitoring enhanced", Owner = "Ava Cooper" },
            new() { ProjectId = "PRJ-1013", Project = "Data Quality Hub", Team = "Data Governance", Stage = "Testing", LatestUpdate = "Data anomalies resolved", Owner = "Noah Adams" },
            new() { ProjectId = "PRJ-1014", Project = "Mobile Commerce", Team = "Growth", Stage = "Design Review", LatestUpdate = "Checkout design finalized", Owner = "Sophia Turner" },
            new() { ProjectId = "PRJ-1015", Project = "Cloud Insights", Team = "Cloud Services", Stage = "Planning", LatestUpdate = "Usage metrics collected", Owner = "Liam Walker" },
            new() { ProjectId = "PRJ-1016", Project = "Employee Connect", Team = "People Operations", Stage = "In Progress", LatestUpdate = "Design recommendations submitted", Owner = "James Allen" },
            new() { ProjectId = "PRJ-1017", Project = "Data Pipeline Manager", Team = "Data Engineering", Stage = "Development", LatestUpdate = "Pipeline stability improved", Owner = "Grace Hall" },
            new() { ProjectId = "PRJ-1018", Project = "Customer Insights", Team = "Research Design", Stage = "Testing", LatestUpdate = "Survey data analyzed", Owner = "Oliver Reed" },
            new() { ProjectId = "PRJ-1019", Project = "Cloud Resource Tracker", Team = "Infrastructure", Stage = "Planning", LatestUpdate = "Cloud optimization proposed", Owner = "Ella Morris" },
            new() { ProjectId = "PRJ-1020", Project = "Data Warehouse Upgrade", Team = "Data Platform", Stage = "In Progress", LatestUpdate = "Migration design approved", Owner = "Daniel Brooks" },
            new() { ProjectId = "PRJ-1021", Project = "Design Excellence Hub", Team = "Experience Design", Stage = "Planning", LatestUpdate = "Accessibility review completed", Owner = "Chloe Evans" },
            new() { ProjectId = "PRJ-1022", Project = "Cloud Admin Portal", Team = "Cloud Engineering", Stage = "Testing", LatestUpdate = "Portal performance verified", Owner = "Jack Foster" },
            new() { ProjectId = "PRJ-1023", Project = "Analytics Dashboard", Team = "Data Science", Stage = "Design Review", LatestUpdate = "Cloud usage charts added", Owner = "Mia Thompson" },
            new() { ProjectId = "PRJ-1024", Project = "Digital Workspace", Team = "Product Design", Stage = "Development", LatestUpdate = "Design assets published", Owner = "Henry White" },
            new() { ProjectId = "PRJ-1025", Project = "Data Governance Suite", Team = "Compliance", Stage = "Planning", LatestUpdate = "Data retention policy updated", Owner = "Amelia Green" },
            new() { ProjectId = "PRJ-1026", Project = "Multi Cloud Platform", Team = "Cloud Architecture", Stage = "Testing", LatestUpdate = "Regional failover validated", Owner = "Benjamin Ross" },
            new() { ProjectId = "PRJ-1027", Project = "Design Workflow Manager", Team = "Creative Operations", Stage = "In Progress", LatestUpdate = "Approval process automated", Owner = "Harper King" },
            new() { ProjectId = "PRJ-1028", Project = "Customer Data Hub", Team = "Data Services", Stage = "Planning", LatestUpdate = "Data mapping completed", Owner = "Logan Perry" },
            new() { ProjectId = "PRJ-1029", Project = "Cloud Cost Optimizer", Team = "Infrastructure", Stage = "Development", LatestUpdate = "Cloud spending reduced", Owner = "Victoria Lee" },
            new() { ProjectId = "PRJ-1030", Project = "Marketing Analytics", Team = "Business Analytics", Stage = "Design Review", LatestUpdate = "Data visualization approved", Owner = "Nathan Hill" }
        };
    }
}
