 
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace EJ2CoreSampleBrowser.Models
{
    public class MultiPageWizardModel : PageModel
    {
        public Schema FormSchema { get; set; }

        public void OnGet()
        {
            FormSchema = GetMultiPageWizard();
        }

        public Schema GetMultiPageWizard()
        {
            return new Schema
            {
                Version = "0.1.0",
                Properties = new SchemaProperties
                {
                    EquipmentSetup = new MatrixProperty
                    {
                        Id = "equipmentSetup",
                        Name = "equipmentSetup",
                        Type = "matrix",
                        Label = "Equipment Setup",
                        Required = true,
                        Widget = "matrix",
                        InputType = "radio",
                        Tooltip = "Select the status that best describes each equipment item.",
                        MatrixRows = new List<MatrixRow>
                        {
                            new MatrixRow { Name = "laptop", Label = "Laptop" },
                            new MatrixRow { Name = "monitor", Label = "External monitor" },
                            new MatrixRow { Name = "headset", Label = "Headset" },
                            new MatrixRow { Name = "ergonomicEquipment", Label = "Ergonomic equipment" }
                        },
                        MatrixOptions = new List<string> { "Not needed", "Requested", "Received" },
                        Size = "Bigger"
                    },
                    Html = new HtmlProperty
                    {
                        Id = "staticHtml_1795522433826_859",
                        Name = "staticHtml_466",
                        Type = "string",
                        Label = "HTML",
                        DefaultValue = "<p><br><br></p>",
                        Widget = "staticHtml",
                        Size = "Bigger"
                    },
                    AccountAndBuildingAccess = new MatrixProperty
                    {
                        Id = "accountAccess",
                        Name = "accountAccess",
                        Type = "matrix",
                        Label = "Account and Building Access",
                        Required = true,
                        Widget = "matrix",
                        InputType = "radio",
                        Tooltip = "Select the setup status for each account or access item.",
                        MatrixRows = new List<MatrixRow>
                        {
                            new MatrixRow { Name = "email", Label = "Company email" },
                            new MatrixRow { Name = "hrPortal", Label = "HR portal" },
                            new MatrixRow { Name = "projectTools", Label = "Project tools" },
                            new MatrixRow { Name = "buildingBadge", Label = "Building access badge" }
                        },
                        MatrixOptions = new List<string> { "Not started", "In progress", "Ready" },
                        Size = "Bigger"
                    },
                    Html522 = new HtmlProperty
                    {
                        Id = "staticHtml_1795522490287_522",
                        Name = "staticHtml_366",
                        Type = "string",
                        Label = "HTML",
                        DefaultValue = "<p><br><br></p>",
                        Widget = "staticHtml",
                        Size = "Bigger"
                    },
                    RoleReadiness = new MatrixProperty
                    {
                        Id = "roleConfidence",
                        Name = "roleConfidence",
                        Type = "matrix",
                        Label = "Role Readiness",
                        Required = true,
                        Widget = "matrix",
                        InputType = "radio",
                        Tooltip = "Rate your current familiarity with each role-related area.",
                        MatrixRows = new List<MatrixRow>
                        {
                            new MatrixRow { Name = "roleResponsibilities", Label = "My role and responsibilities" },
                            new MatrixRow { Name = "companyPolicies", Label = "Company policies" },
                            new MatrixRow { Name = "securityPractices", Label = "Security practices" },
                            new MatrixRow { Name = "roleSoftware", Label = "Software used in my role" }
                        },
                        MatrixOptions = new List<string> { "Need an introduction", "Somewhat familiar", "Confident", "Can help others" },
                        Size = "Bigger"
                    },
                    Html274 = new HtmlProperty
                    {
                        Id = "staticHtml_1795522496929_274",
                        Name = "staticHtml_234",
                        Type = "string",
                        Label = "HTML",
                        DefaultValue = "<p><br><br></p>",
                        Widget = "staticHtml",
                        Size = "Bigger"
                    },
                    TrainingProgress = new MatrixProperty
                    {
                        Id = "trainingProgress",
                        Name = "trainingProgress",
                        Type = "matrix",
                        Label = "Training Progress",
                        Required = true,
                        Widget = "matrix",
                        InputType = "radio",
                        Tooltip = "Select the current completion status for each training item.",
                        MatrixRows = new List<MatrixRow>
                        {
                            new MatrixRow { Name = "orientation", Label = "Company orientation" },
                            new MatrixRow { Name = "dataPrivacy", Label = "Data privacy training" },
                            new MatrixRow { Name = "securityTraining", Label = "Security training" },
                            new MatrixRow { Name = "roleTraining", Label = "Role-specific training" }
                        },
                        MatrixOptions = new List<string> { "Not assigned", "Not started", "In progress", "Completed" },
                        Size = "Bigger"
                    },
                    Html66 = new HtmlProperty
                    {
                        Id = "staticHtml_1795522504307_66",
                        Name = "staticHtml_571",
                        Type = "string",
                        Label = "HTML",
                        DefaultValue = "<p><br><br></p>",
                        Widget = "staticHtml",
                        Size = "Bigger"
                    },
                    PreferredSupport = new MatrixProperty
                    {
                        Id = "supportPreferences",
                        Name = "supportPreferences",
                        Type = "matrix",
                        Label = "Preferred Support",
                        Required = true,
                        Widget = "matrix",
                        InputType = "radio",
                        Tooltip = "Choose how helpful each type of support would be to you.",
                        MatrixRows = new List<MatrixRow>
                        {
                            new MatrixRow { Name = "weeklyCheckIns", Label = "Weekly manager check-ins" },
                            new MatrixRow { Name = "teamBuddy", Label = "A teammate or onboarding buddy" },
                            new MatrixRow { Name = "writtenGuides", Label = "Written guides and procedures" },
                            new MatrixRow { Name = "earlyFeedback", Label = "Frequent feedback on early work" }
                        },
                        MatrixOptions = new List<string> { "Not useful", "Somewhat helpful", "Very helpful" },
                        Size = "Bigger"
                    },
                    Html700 = new HtmlProperty
                    {
                        Id = "staticHtml_1795522509769_700",
                        Name = "staticHtml_149",
                        Type = "string",
                        Label = "HTML",
                        DefaultValue = "<p><br><br></p>",
                        Widget = "staticHtml",
                        Size = "Bigger"
                    },
                    FirstmonthMilestones = new MatrixProperty
                    {
                        Id = "firstMonthMilestones",
                        Name = "firstMonthMilestones",
                        Type = "matrix",
                        Label = "First-Month Milestones",
                        Required = true,
                        Widget = "matrix",
                        InputType = "radio",
                        Tooltip = "Select the current progress status for each onboarding milestone.",
                        MatrixRows = new List<MatrixRow>
                        {
                            new MatrixRow { Name = "meetTeam", Label = "Meet key teammates" },
                            new MatrixRow { Name = "learnTools", Label = "Learn the main role-specific tools" },
                            new MatrixRow { Name = "completeFirstTask", Label = "Complete a first work assignment" },
                            new MatrixRow { Name = "reviewGoals", Label = "Review goals with my manager" }
                        },
                        MatrixOptions = new List<string> { "Not started", "In progress", "Completed" },
                        Size = "Bigger"
                    },
                    Html121 = new HtmlProperty
                    {
                        Id = "staticHtml_1795522515470_121",
                        Name = "staticHtml_832",
                        Type = "string",
                        Label = "HTML",
                        DefaultValue = "<p><br><br></p>",
                        Widget = "staticHtml",
                        Size = "Bigger"
                    }
                },
                Layout = new List<LayoutNode>
                {
                    new LayoutNode
                    {
                        Type = "page",
                        Id = "page_workspace",
                        Name = "workspace",
                        Label = "Page",
                        PageTitle = "Workspace Setup",
                        PageSubtitle = "Track your equipment requests and access setup.",
                        Position = "SpaceBetween",
                        Children = new List<LayoutNode>
                        {
                            new LayoutNode { Type = "field", PropertyId = "equipmentSetup" },
                            new LayoutNode { Type = "field", PropertyId = "html" },
                            new LayoutNode { Type = "field", PropertyId = "accountAndBuildingAccess" },
                            new LayoutNode { Type = "field", PropertyId = "html_522" }
                        }
                    },
                    new LayoutNode
                    {
                        Type = "page",
                        Id = "page_training",
                        Name = "training",
                        Label = "Page",
                        PageTitle = "Training and Readiness",
                        PageSubtitle = "Share your confidence and track required training.",
                        Position = "SpaceBetween",
                        Children = new List<LayoutNode>
                        {
                            new LayoutNode { Type = "field", PropertyId = "roleReadiness" },
                            new LayoutNode { Type = "field", PropertyId = "html_274" },
                            new LayoutNode { Type = "field", PropertyId = "trainingProgress" },
                            new LayoutNode { Type = "field", PropertyId = "html_66" }
                        }
                    },
                    new LayoutNode
                    {
                        Type = "page",
                        Id = "page_firstMonth",
                        Name = "firstMonth",
                        Label = "Page",
                        PageTitle = "First-Month Plan",
                        PageSubtitle = "Choose useful support and track your initial milestones.",
                        Position = "SpaceBetween",
                        Children = new List<LayoutNode>
                        {
                            new LayoutNode { Type = "field", PropertyId = "preferredSupport" },
                            new LayoutNode { Type = "field", PropertyId = "html_700" },
                            new LayoutNode { Type = "field", PropertyId = "firstmonthMilestones" },
                            new LayoutNode { Type = "field", PropertyId = "html_121" }
                        }
                    }
                },
                Settings = new SchemaSettings
                {
                    Name = "New Employee Onboarding",
                    ValidationMode = "description",
                    FormType = "wizard",
                    ShowProgressbar = true,
                    ShowThankYouPage = true,
                    ShowRestartButton = true,
                    Width = "100%",
                    Size = "Bigger"
                }
            };
        }
    }

    public class Schema
    {
        [JsonProperty("version")]
        public string Version { get; set; }

        [JsonProperty("properties")]
        public SchemaProperties Properties { get; set; }

        [JsonProperty("layout")]
        public List<LayoutNode> Layout { get; set; }

        [JsonProperty("settings")]
        public SchemaSettings Settings { get; set; }
    }

    public class SchemaProperties
    {
        [JsonProperty("equipmentSetup")]
        public MatrixProperty EquipmentSetup { get; set; }

        [JsonProperty("html")]
        public HtmlProperty Html { get; set; }

        [JsonProperty("accountAndBuildingAccess")]
        public MatrixProperty AccountAndBuildingAccess { get; set; }

        [JsonProperty("html_522")]
        public HtmlProperty Html522 { get; set; }

        [JsonProperty("roleReadiness")]
        public MatrixProperty RoleReadiness { get; set; }

        [JsonProperty("html_274")]
        public HtmlProperty Html274 { get; set; }

        [JsonProperty("trainingProgress")]
        public MatrixProperty TrainingProgress { get; set; }

        [JsonProperty("html_66")]
        public HtmlProperty Html66 { get; set; }

        [JsonProperty("preferredSupport")]
        public MatrixProperty PreferredSupport { get; set; }

        [JsonProperty("html_700")]
        public HtmlProperty Html700 { get; set; }

        [JsonProperty("firstmonthMilestones")]
        public MatrixProperty FirstmonthMilestones { get; set; }

        [JsonProperty("html_121")]
        public HtmlProperty Html121 { get; set; }
    }

    public class SchemaSettings
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("width")]
        public string Width { get; set; }

        [JsonProperty("validationMode")]
        public string ValidationMode { get; set; }

        [JsonProperty("formType")]
        public string FormType { get; set; }

        [JsonProperty("showProgressbar")]
        public bool ShowProgressbar { get; set; }

        [JsonProperty("showThankYouPage")]
        public bool ShowThankYouPage { get; set; }

        [JsonProperty("showRestartButton")]
        public bool ShowRestartButton { get; set; }

        [JsonProperty("size")]
        public string Size { get; set; }
    }

    public class MatrixProperty
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("label")]
        public string Label { get; set; }

        [JsonProperty("required")]
        public bool Required { get; set; }

        [JsonProperty("widget")]
        public string Widget { get; set; }

        [JsonProperty("inputType")]
        public string InputType { get; set; }

        [JsonProperty("tooltip")]
        public string Tooltip { get; set; }

        [JsonProperty("matrixRows")]
        public List<MatrixRow> MatrixRows { get; set; }

        [JsonProperty("matrixOptions")]
        public List<string> MatrixOptions { get; set; }

        [JsonProperty("size")]
        public string Size { get; set; }
    }

    public class MatrixRow
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("label")]
        public string Label { get; set; }
    }

    public class HtmlProperty
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("label")]
        public string Label { get; set; }

        [JsonProperty("defaultValue")]
        public string DefaultValue { get; set; }

        [JsonProperty("widget")]
        public string Widget { get; set; }

        [JsonProperty("size")]
        public string Size { get; set; }
    }

    public class LayoutNode
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("propertyId")]
        public string PropertyId { get; set; }

        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("label")]
        public string Label { get; set; }

        [JsonProperty("pageTitle")]
        public string PageTitle { get; set; }

        [JsonProperty("pageSubtitle")]
        public string PageSubtitle { get; set; }

        [JsonProperty("position")]
        public string Position { get; set; }

        [JsonProperty("children")]
        public List<LayoutNode> Children { get; set; }
    }
}