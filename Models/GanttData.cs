using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Syncfusion.EJ2.Gantt;

namespace EJ2CoreSampleBrowser.Models
{
    public class GanttData
    {
        public class GanttDataSource
        {
            public int TaskId { get; set; }
            public string TaskName { get; set; }
            public DateTime? StartDate { get; set; }
            public DateTime? EndDate { get; set; }
            public DateTime? BaselineStartDate { get; set; }
            public DateTime? BaselineEndDate { get; set; }
            public int? BaselineDuration { get; set; }
            public DateTime? DueDate { get; set; }
            public double? TimeLog { get; set; }
            public string Component { get; set; }
            public string Priority { get; set; }
            public string Status { get; set; }
            public double StoryPoints { get; set; }
            public string Manager { get; set; }
            public List<ResourceModel> Resource { get; set; }
            public string Assignee { get; set; }
            public string Department { get; set; }
            public int? Duration { get; set; }
            public int Progress { get; set; }
            public bool IsManual { get; set; }
            public double? Work { get; set; }
            public string Predecessor { get; set; }
            public List<GanttDataSource> SubTasks { get; set; }
            public int[] ResourceId { get; set; }
            public List<ResourceModel> Resources { get; set; }
            public string Notes { get; set; }
            public int? ParentID { get; set; }
            public string TaskType { get; set; }
            public string EmailId { get; set; }
            public string resourcesImage { get; set; }
            public List<GanttIndicators> Indicators { get; set; }
            public List<GanttSegment> Segments { get; set; }

            public int? ConstraintType { get; set; }
            public DateTime? ConstraintDate { get; set; }

            // Custom baselines
            public DateTime? RevisedBaseline { get; set; }
            public int? RevisedBaselineDuration { get; set; }

            public DateTime? FinalBaseline { get; set; }
            public int? FinalBaselineDuration { get; set; }

            public string Calendar { get; set; }
            public string DurationUnit { get; set; }

        }
        public class DropDownData
        {
            public string id { get; set; }
            public string day { get; set; }
        }
        public class ResourceModel
        {
            public int ResourceId { get; set; }
            public Nullable<int> ResourceUnit { get; set; }
        }
        public class GanttResources
        {
            public int ResourceId { get; set; }
            public string ResourceName { get; set; }
            public Nullable<int> Unit { get; set; }
        }

        public class ResourceGroupCollection
        {
            public int ResourceId { get; set; }
            public string ResourceName { get; set; }
            public string ResourceGroup { get; set; }
            public string IsExpand { get; set; }

        }
        public class GanttIndicators
        {
            public DateTime date { get; set; }
            public string name { get; set; }
            public string tooltip { get; set; }
            public string iconClass { get; set; }
        }
        public class TaskbarData : GanttDataSource
        {
            public string Performance { get; set; }
            public string Winner { get; set; }
            public string Movie { get; set; }

        }
        public class GanttSegment
        {
            public int? Duration { get; set; }
            public DateTime? StartDate { get; set; }
            public DateTime? EndDate { get; set; }
        }

        public class DataResource
        {
            public string ResourceId { get; set; }
            public string ResourceName { get; set; }
            public string Role { get; set; }
            public double Unit { get; set; }
        }

        public static string GetWorkWeek()
        {
            return "Monday";
        }
        public static List<DropDownData> GetDays()
        {
            List<DropDownData> dayOfWeek = new List<DropDownData>();
            dayOfWeek.Add(new DropDownData { id = "Monday", day = "Monday" });
            dayOfWeek.Add(new DropDownData { id = "Tuesday", day = "Tuesday" });
            dayOfWeek.Add(new DropDownData { id = "Wednesday", day = "Wednesday" });
            dayOfWeek.Add(new DropDownData { id = "Thursday", day = "Thursday" });
            dayOfWeek.Add(new DropDownData { id = "Friday", day = "Friday" });
            return dayOfWeek;
        }

        public static List<GanttDataSource> ProjectNewData()
        {
            var GanttDataSourceCollection = new List<GanttDataSource>();

            GanttDataSource Record1 = new GanttDataSource()
            {
                TaskId = 1,
                TaskName = "Product concept",
                StartDate = new DateTime(2025, 4, 2),
                EndDate = new DateTime(2025, 4, 8)
            };
            GanttDataSource Record2 = new GanttDataSource()
            {
                TaskId = 2,
                TaskName = "Define the product usage",
                StartDate = new DateTime(2025, 4, 2),
                EndDate = new DateTime(2025, 4, 8),
                Duration = 1,
                Progress = 30,
                ParentID = 1,
                BaselineStartDate = new DateTime(2025, 4, 2),
                BaselineEndDate = new DateTime(2025, 4, 2)
            };
            GanttDataSource Record3 = new GanttDataSource()
            {
                TaskId = 3,
                TaskName = "Define the target audience",
                StartDate = new DateTime(2025, 4, 2),
                EndDate = new DateTime(2025, 4, 4),
                Duration = 2,
                Progress = 40,
                ParentID = 1
            };
            GanttDataSource Record4 = new GanttDataSource()
            {
                TaskId = 4,
                TaskName = "Prepare product sketch and notes",
                StartDate = new DateTime(2025, 4, 5),
                Duration = 2,
                Progress = 30,
                ParentID = 1,
                Predecessor = "2"
            };
            GanttDataSource Record5 = new GanttDataSource()
            {
                TaskId = 5,
                TaskName = "Concept approval",
                StartDate = new DateTime(2025, 4, 8),
                EndDate = new DateTime(2025, 4, 8),
                Duration = 0,
                ParentID = 1,
                Predecessor = "3,4",
                Indicators = new List<GanttIndicators>() {
            new GanttIndicators {
                date = new DateTime(2025, 4, 7),
                name = "Design Phase",
                tooltip = "Design phase completed",
                iconClass = "okIcon e-icons"
            }
        }
            };
            GanttDataSource Record6 = new GanttDataSource()
            {
                TaskId = 6,
                TaskName = "Market research",
                StartDate = new DateTime(2025, 4, 9),
                EndDate = new DateTime(2025, 4, 18),
                Progress = 30,
                BaselineStartDate = new DateTime(2025, 4, 9),
                BaselineEndDate = new DateTime(2025, 4, 9)
            };
            GanttDataSource Record7 = new GanttDataSource()
            {
                TaskId = 7,
                TaskName = "Demand analysis",
                Progress = 40,
                ParentID = 6
            };
            GanttDataSource Record8 = new GanttDataSource()
            {
                TaskId = 8,
                TaskName = "Customer strength",
                StartDate = new DateTime(2025, 4, 9),
                EndDate = new DateTime(2025, 4, 12),
                Duration = 4,
                Progress = 30,
                ParentID = 7,
                Predecessor = "5",
                BaselineStartDate = new DateTime(2025, 4, 12),
                BaselineEndDate = new DateTime(2025, 4, 13)
            };
            GanttDataSource Record9 = new GanttDataSource()
            {
                TaskId = 9,
                TaskName = "Market opportunity analysis",
                StartDate = new DateTime(2025, 4, 9),
                EndDate = new DateTime(2025, 4, 12),
                Duration = 4,
                ParentID = 7,
                Predecessor = "5"
            };
            GanttDataSource Record10 = new GanttDataSource()
            {
                TaskId = 10,
                TaskName = "Competitor analysis",
                StartDate = new DateTime(2025, 4, 15),
                EndDate = new DateTime(2025, 4, 18),
                Duration = 4,
                Progress = 30,
                ParentID = 6,
                Predecessor = "7,8"
            };
            GanttDataSource Record11 = new GanttDataSource()
            {
                TaskId = 11,
                TaskName = "Product strength analysis",
                StartDate = new DateTime(2025, 4, 15),
                EndDate = new DateTime(2025, 4, 18),
                Duration = 4,
                Progress = 40,
                ParentID = 6,
                Predecessor = "9"
            };
            GanttDataSource Record12 = new GanttDataSource()
            {
                TaskId = 12,
                TaskName = "Research completed",
                StartDate = new DateTime(2025, 4, 18),
                EndDate = new DateTime(2025, 4, 18),
                Duration = 0,
                Progress = 30,
                ParentID = 6,
                Predecessor = "10",
                Indicators = new List<GanttIndicators>() {
            new GanttIndicators {
                date = new DateTime(2025, 4, 20),
                name = "Research completed",
                tooltip = "Research completed",
                iconClass = "description e-icons"
            }
        }
            };
            GanttDataSource Record13 = new GanttDataSource()
            {
                TaskId = 13,
                TaskName = "Product design and development",
                StartDate = new DateTime(2025, 4, 19),
                EndDate = new DateTime(2025, 5, 16)
            };
            GanttDataSource Record14 = new GanttDataSource()
            {
                TaskId = 14,
                TaskName = "Functionality design",
                StartDate = new DateTime(2025, 4, 19),
                EndDate = new DateTime(2025, 4, 23),
                Duration = 4,
                Progress = 30,
                ParentID = 13,
                Predecessor = "12"
            };
            GanttDataSource Record15 = new GanttDataSource()
            {
                TaskId = 15,
                TaskName = "Quality design",
                StartDate = new DateTime(2025, 4, 19),
                EndDate = new DateTime(2025, 4, 23),
                Duration = 3,
                Progress = 40,
                ParentID = 13,
                Predecessor = "12"
            };
            GanttDataSource Record16 = new GanttDataSource()
            {
                TaskId = 16,
                TaskName = "Define reliability",
                StartDate = new DateTime(2025, 4, 24),
                EndDate = new DateTime(2025, 4, 25),
                Duration = 4,
                Progress = 30,
                ParentID = 13,
                Predecessor = "15"
            };
            GanttDataSource Record17 = new GanttDataSource()
            {
                TaskId = 17,
                TaskName = "Identifying raw materials",
                StartDate = new DateTime(2025, 4, 24),
                EndDate = new DateTime(2025, 4, 25),
                Duration = 2,
                ParentID = 13,
                Predecessor = "15"
            };
            GanttDataSource Record18 = new GanttDataSource()
            {
                TaskId = 18,
                TaskName = "Define cost plan",
                StartDate = new DateTime(2025, 4, 26),
                EndDate = new DateTime(2025, 4, 29),
                Progress = 30,
                ParentID = 13,
                Predecessor = "17"
            };
            GanttDataSource Record19 = new GanttDataSource()
            {
                TaskId = 19,
                TaskName = "Estimate manufacturing cost",
                StartDate = new DateTime(2025, 4, 26),
                EndDate = new DateTime(2025, 4, 29),
                Duration = 3,
                Progress = 40,
                ParentID = 18,
                Predecessor = "17"
            };
            GanttDataSource Record20 = new GanttDataSource()
            {
                TaskId = 20,
                TaskName = "Estimate selling cost",
                StartDate = new DateTime(2025, 4, 26),
                EndDate = new DateTime(2025, 4, 29),
                Duration = 3,
                Progress = 30,
                ParentID = 18,
                Predecessor = "17"
            };
            GanttDataSource Record21 = new GanttDataSource()
            {
                TaskId = 21,
                TaskName = "Development of final design",
                StartDate = new DateTime(2025, 4, 30),
                EndDate = new DateTime(2025, 5, 8),
                ParentID = 13
            };
            GanttDataSource Record22 = new GanttDataSource()
            {
                TaskId = 22,
                TaskName = "Develop dimensions and design",
                StartDate = new DateTime(2025, 4, 30),
                EndDate = new DateTime(2025, 5, 1),
                Duration = 4,
                Progress = 30,
                ParentID = 21,
                Predecessor = "19,20"
            };
            GanttDataSource Record23 = new GanttDataSource()
            {
                TaskId = 23,
                TaskName = "Develop designs to meet industry",
                StartDate = new DateTime(2025, 5, 2),
                EndDate = new DateTime(2025, 5, 3),
                Duration = 3,
                Progress = 40,
                ParentID = 21,
                Predecessor = "22"
            };
            GanttDataSource Record24 = new GanttDataSource()
            {
                TaskId = 24,
                TaskName = "Include all the details",
                StartDate = new DateTime(2025, 5, 6),
                EndDate = new DateTime(2025, 5, 8),
                Duration = 4,
                Progress = 30,
                ParentID = 21,
                Predecessor = "23"
            };
            GanttDataSource Record25 = new GanttDataSource()
            {
                TaskId = 25,
                TaskName = "CAD - Computer Aided Design",
                StartDate = new DateTime(2025, 5, 9),
                EndDate = new DateTime(2025, 5, 13),
                Duration = 3,
                Predecessor = "24"
            };
            GanttDataSource Record26 = new GanttDataSource()
            {
                TaskId = 26,
                TaskName = "CAM - Computer Aided Manufacturing",
                StartDate = new DateTime(2025, 5, 14),
                EndDate = new DateTime(2025, 5, 16),
                Duration = 4,
                Progress = 30,
                Predecessor = "25"
            };
            GanttDataSource Record27 = new GanttDataSource()
            {
                TaskId = 27,
                TaskName = "Finalize the design",
                StartDate = new DateTime(2025, 4, 16),
                EndDate = new DateTime(2025, 4, 16),
                Duration = 0,
                Progress = 40,
                Predecessor = "26"
            };
            GanttDataSource Record28 = new GanttDataSource()
            {
                TaskId = 28,
                TaskName = "Prototype testing",
                StartDate = new DateTime(2025, 5, 17),
                EndDate = new DateTime(2025, 5, 22),
                Duration = 4,
                Progress = 30,
                Predecessor = "27"
            };
            GanttDataSource Record29 = new GanttDataSource()
            {
                TaskId = 29,
                TaskName = "Include feedback",
                StartDate = new DateTime(2025, 5, 17),
                EndDate = new DateTime(2025, 5, 22),
                Duration = 4,
                Predecessor = "28ss",
                Indicators = new List<GanttIndicators>() {
            new GanttIndicators {
                date = new DateTime(2025, 5, 30),
                name = "Production phase",
                tooltip = "Production phase completed",
                iconClass = "okIcon e-icons"
            }
        }
            };
            GanttDataSource Record30 = new GanttDataSource()
            {
                TaskId = 30,
                TaskName = "Manufacturing",
                StartDate = new DateTime(2025, 5, 23),
                EndDate = new DateTime(2025, 5, 29),
                Duration = 5,
                Progress = 30,
                Predecessor = "28,29"
            };
            GanttDataSource Record31 = new GanttDataSource()
            {
                TaskId = 31,
                TaskName = "Assembling material into finished goods",
                StartDate = new DateTime(2025, 5, 30),
                EndDate = new DateTime(2025, 6, 5),
                Duration = 5,
                Progress = 40,
                Predecessor = "30"
            };
            GanttDataSource Record32 = new GanttDataSource()
            {
                TaskId = 32,
                TaskName = "Final product development",
                StartDate = new DateTime(2025, 6, 6),
                EndDate = new DateTime(2025, 6, 13),
                Progress = 30
            };
            GanttDataSource Record33 = new GanttDataSource()
            {
                TaskId = 33,
                TaskName = "Important improvement",
                StartDate = new DateTime(2025, 6, 6),
                EndDate = new DateTime(2025, 6, 10),
                Duration = 3,
                ParentID = 32,
                Predecessor = "31"
            };
            GanttDataSource Record34 = new GanttDataSource()
            {
                TaskId = 34,
                TaskName = "Customer testing and feedback",
                StartDate = new DateTime(2025, 6, 11),
                EndDate = new DateTime(2025, 6, 13),
                Duration = 4,
                Progress = 30,
                ParentID = 32,
                Predecessor = "33"
            };
            GanttDataSource Record35 = new GanttDataSource()
            {
                TaskId = 35,
                TaskName = "Final product development",
                StartDate = new DateTime(2025, 6, 14),
                EndDate = new DateTime(2025, 6, 19),
                Progress = 40
            };
            GanttDataSource Record36 = new GanttDataSource()
            {
                TaskId = 36,
                TaskName = "Important improvement",
                StartDate = new DateTime(2025, 6, 14),
                EndDate = new DateTime(2025, 6, 19),
                Duration = 4,
                Progress = 30,
                ParentID = 35,
                Predecessor = "34"
            };
            GanttDataSource Record37 = new GanttDataSource()
            {
                TaskId = 37,
                TaskName = "Address any unforeseen issues",
                StartDate = new DateTime(2025, 6, 14),
                EndDate = new DateTime(2025, 6, 19),
                Duration = 4,
                Progress = 30,
                Predecessor = "36ss",
                ParentID = 35,
                Indicators = new List<GanttIndicators>() {
            new GanttIndicators {
                date = new DateTime(2025, 6, 30),
                name = "Sales and marketing",
                tooltip = "Sales and marketing",
                iconClass = "description e-icons"
            }
        }
            };
            GanttDataSource Record38 = new GanttDataSource()
            {
                TaskId = 38,
                TaskName = "Finalize the product",
                StartDate = new DateTime(2025, 6, 20),
                EndDate = new DateTime(2025, 7, 1),
                Progress = 40
            };
            GanttDataSource Record39 = new GanttDataSource()
            {
                TaskId = 39,
                TaskName = "Branding the product",
                StartDate = new DateTime(2025, 6, 20),
                EndDate = new DateTime(2025, 6, 25),
                Duration = 4,
                Progress = 30,
                ParentID = 38,
                Predecessor = "37"
            };
            GanttDataSource Record40 = new GanttDataSource()
            {
                TaskId = 40,
                TaskName = "Marketing and presales",
                StartDate = new DateTime(2025, 6, 26),
                EndDate = new DateTime(2025, 7, 1),
                Duration = 4,
                ParentID = 38,
                Predecessor = "39"
            };

            // Add all records to collection
            GanttDataSourceCollection.Add(Record1);
            GanttDataSourceCollection.Add(Record2);
            GanttDataSourceCollection.Add(Record3);
            GanttDataSourceCollection.Add(Record4);
            GanttDataSourceCollection.Add(Record5);
            GanttDataSourceCollection.Add(Record6);
            GanttDataSourceCollection.Add(Record7);
            GanttDataSourceCollection.Add(Record8);
            GanttDataSourceCollection.Add(Record9);
            GanttDataSourceCollection.Add(Record10);
            GanttDataSourceCollection.Add(Record11);
            GanttDataSourceCollection.Add(Record12);
            GanttDataSourceCollection.Add(Record13);
            GanttDataSourceCollection.Add(Record14);
            GanttDataSourceCollection.Add(Record15);
            GanttDataSourceCollection.Add(Record16);
            GanttDataSourceCollection.Add(Record17);
            GanttDataSourceCollection.Add(Record18);
            GanttDataSourceCollection.Add(Record19);
            GanttDataSourceCollection.Add(Record20);
            GanttDataSourceCollection.Add(Record21);
            GanttDataSourceCollection.Add(Record22);
            GanttDataSourceCollection.Add(Record23);
            GanttDataSourceCollection.Add(Record24);
            GanttDataSourceCollection.Add(Record25);
            GanttDataSourceCollection.Add(Record26);
            GanttDataSourceCollection.Add(Record27);
            GanttDataSourceCollection.Add(Record28);
            GanttDataSourceCollection.Add(Record29);
            GanttDataSourceCollection.Add(Record30);
            GanttDataSourceCollection.Add(Record31);
            GanttDataSourceCollection.Add(Record32);
            GanttDataSourceCollection.Add(Record33);
            GanttDataSourceCollection.Add(Record34);
            GanttDataSourceCollection.Add(Record35);
            GanttDataSourceCollection.Add(Record36);
            GanttDataSourceCollection.Add(Record37);
            GanttDataSourceCollection.Add(Record38);
            GanttDataSourceCollection.Add(Record39);
            GanttDataSourceCollection.Add(Record40);

            return GanttDataSourceCollection;
        }

        public static List<GanttDataSource> TimelineTemplateData()
        {
            List<GanttDataSource> GanttDataSourceCollection = new List<GanttDataSource>();

            GanttDataSource Record1 = new GanttDataSource()
            {
                TaskId = 1,
                TaskName = "Product concept",
                StartDate = new DateTime(2025, 03, 31),
                EndDate = new DateTime(2025, 04, 21),
                SubTasks = new List<GanttDataSource>(),
            };

            GanttDataSource Child11 = new GanttDataSource()
            {
                TaskId = 2,
                TaskName = "Defining the product and its usage",
                StartDate = new DateTime(2025, 03, 31),
                Progress = 30,
                Duration = 3,
            };

            GanttDataSource Child12 = new GanttDataSource()
            {
                TaskId = 3,
                TaskName = "Defining target audience",
                StartDate = new DateTime(2025, 03, 31),
                Duration = 3,
            };

            GanttDataSource Child13 = new GanttDataSource()
            {
                TaskId = 4,
                TaskName = "Prepare product sketch and notes",
                StartDate = new DateTime(2025, 03, 31),
                Progress = 30,
                Duration = 2,
                Predecessor = "2"
            };
            Record1.SubTasks.Add(Child11);
            Record1.SubTasks.Add(Child12);
            Record1.SubTasks.Add(Child13);

            GanttDataSource Record2 = new GanttDataSource()
            {
                TaskId = 5,
                TaskName = "Concept approval",
                StartDate = new DateTime(2025, 03, 31),
                Duration = 0,
                Predecessor = "3, 4",
                Indicators = new List<GanttIndicators>(),
            };
            GanttIndicators indicator1 = new GanttIndicators()
            {
                date = new DateTime(2025, 03, 31),
                name = "Design Phase",
                tooltip = "Design phase completed",
                iconClass = "designPhase e-icons"
            };
            Record2.Indicators.Add(indicator1);
            GanttDataSource Record3 = new GanttDataSource()
            {
                TaskId = 6,
                TaskName = "Market research",
                StartDate = new DateTime(2025, 03, 31),
                EndDate = new DateTime(2025, 04, 21),
                SubTasks = new List<GanttDataSource>(),
            };

            GanttDataSource Record6Child1 = new GanttDataSource()
            {
                TaskId = 7,
                TaskName = "Demand analysis",
                StartDate = new DateTime(2025, 03, 31),
                EndDate = new DateTime(2025, 04, 21),
                SubTasks = new List<GanttDataSource>(),
            };

            GanttDataSource Record7Child1 = new GanttDataSource()
            {
                TaskId = 8,
                TaskName = "Customer strength",
                StartDate = new DateTime(2025, 03, 31),
                Duration = 4,
                Predecessor = "5",
                Progress = 30
            };

            GanttDataSource Record7Child2 = new GanttDataSource()
            {
                TaskId = 9,
                TaskName = "Market opportunity analysis",
                StartDate = new DateTime(2025, 03, 31),
                Duration = 4,
                Predecessor = "5",
            };
            Record6Child1.SubTasks.Add(Record7Child1);
            Record6Child1.SubTasks.Add(Record7Child2);

            GanttDataSource Record6Child2 = new GanttDataSource()
            {
                TaskId = 10,
                TaskName = "Competitor analysis",
                StartDate = new DateTime(2025, 03, 31),
                Duration = 4,
                Predecessor = "7, 8",
                Progress = 30,
            };
            GanttDataSource Record6Child3 = new GanttDataSource()
            {
                TaskId = 11,
                TaskName = "Product strength analsysis",
                StartDate = new DateTime(2025, 03, 31),
                Duration = 4,
                Predecessor = "9",
            };
            GanttDataSource Record6Child4 = new GanttDataSource()
            {
                TaskId = 12,
                TaskName = "Research complete",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 0,
                Predecessor = "10",
                Indicators = new List<GanttIndicators>(),
            };

            GanttIndicators indicator2 = new GanttIndicators()
            {
                date = new DateTime(2025, 04, 28),
                name = "Research completed",
                tooltip = "Research completed",
                iconClass = "researchPhase e-icons"
            };
            Record6Child4.Indicators.Add(indicator2);

            Record3.SubTasks.Add(Record6Child1);
            Record3.SubTasks.Add(Record6Child2);
            Record3.SubTasks.Add(Record6Child3);
            Record3.SubTasks.Add(Record6Child4);

            GanttDataSource Record4 = new GanttDataSource()
            {
                TaskId = 13,
                TaskName = "Product design and development",
                StartDate = new DateTime(2025, 03, 31),
                EndDate = new DateTime(2025, 04, 21),
                SubTasks = new List<GanttDataSource>(),
            };
            GanttDataSource Record13Child1 = new GanttDataSource()
            {
                TaskId = 14,
                TaskName = "Functionality design",
                StartDate = new DateTime(2025, 03, 31),
                Duration = 3,
                Progress = 30,
                Predecessor = "12"
            };
            GanttDataSource Record13Child2 = new GanttDataSource()
            {
                TaskId = 15,
                TaskName = "Quality design",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 3,
                Predecessor = "12"
            };
            GanttDataSource Record13Child3 = new GanttDataSource()
            {
                TaskId = 16,
                TaskName = "Define reliability",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 2,
                Progress = 30,
                Predecessor = "15"
            };
            GanttDataSource Record13Child4 = new GanttDataSource()
            {
                TaskId = 17,
                TaskName = "Identifying raw materials",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 2,
                Predecessor = "15"
            };
            GanttDataSource Record13Child5 = new GanttDataSource()
            {
                TaskId = 18,
                TaskName = "Define cost plan",
                StartDate = new DateTime(2025, 04, 04),
                EndDate = new DateTime(2025, 04, 21),
                SubTasks = new List<GanttDataSource>(),
            };
            GanttDataSource Record18Child1 = new GanttDataSource()
            {
                TaskId = 19,
                TaskName = "Manufacturing cost",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 2,
                Predecessor = "17",
                Progress = 30
            };
            GanttDataSource Record18Child2 = new GanttDataSource()
            {
                TaskId = 20,
                TaskName = "Selling cost",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 2,
                Predecessor = "17",
            };
            Record13Child5.SubTasks.Add(Record18Child1);
            Record13Child5.SubTasks.Add(Record18Child2);

            GanttDataSource Record13Child6 = new GanttDataSource()
            {
                TaskId = 21,
                TaskName = "Development of the final design",
                StartDate = new DateTime(2025, 04, 04),
                EndDate = new DateTime(2025, 04, 21),
                SubTasks = new List<GanttDataSource>(),
            };
            GanttDataSource Record21Child1 = new GanttDataSource()
            {
                TaskId = 22,
                TaskName = "Defining dimensions and package volume",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 2,
                Predecessor = "19, 20",
                Progress = 30
            };
            GanttDataSource Record21Child2 = new GanttDataSource()
            {
                TaskId = 23,
                TaskName = "Develop design to meet industry standards",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 2,
                Predecessor = "22",
            };
            GanttDataSource Record21Child3 = new GanttDataSource()
            {
                TaskId = 24,
                TaskName = "Include all the details",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 3,
                Predecessor = "23",
            };
            Record13Child6.SubTasks.Add(Record21Child1);
            Record13Child6.SubTasks.Add(Record21Child2);
            Record13Child6.SubTasks.Add(Record21Child3);
            GanttDataSource Record13Child7 = new GanttDataSource()
            {
                TaskId = 25,
                TaskName = "CAD computer-aided design",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 3,
                Progress = 30,
                Predecessor = "24"
            };
            GanttDataSource Record13Child8 = new GanttDataSource()
            {
                TaskId = 26,
                TaskName = "CAM computer-aided manufacturing",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 3,
                Predecessor = "25"
            };
            GanttDataSource Record13Child9 = new GanttDataSource()
            {
                TaskId = 27,
                TaskName = "Design complete",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 0,
                Predecessor = "26",
            };
            GanttDataSource Record5 = new GanttDataSource()
            {
                TaskId = 28,
                TaskName = "Prototype testing",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 4,
                Progress = 30,
                Predecessor = "27"
            };
            GanttDataSource Record6 = new GanttDataSource()
            {
                TaskId = 29,
                TaskName = "Include feedback",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 4,
                Predecessor = "28ss",
                Indicators = new List<GanttIndicators>(),
            };

            GanttIndicators indicator3 = new GanttIndicators()
            {
                date = new DateTime(2025, 05, 24),
                name = "Production phase",
                tooltip = "Production phase completed",
                iconClass = "productionPhase e-icons"
            };
            Record6.Indicators.Add(indicator3);

            GanttDataSource Record7 = new GanttDataSource()
            {
                TaskId = 30,
                TaskName = "Manufacturing",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 5,
                Progress = 30,
                Predecessor = "28, 29"
            };
            GanttDataSource Record8 = new GanttDataSource()
            {
                TaskId = 31,
                TaskName = "Assembling materials to finsihed goods",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 5,
                Predecessor = "30"
            };
            Record4.SubTasks.Add(Record13Child1);
            Record4.SubTasks.Add(Record13Child2);
            Record4.SubTasks.Add(Record13Child3);
            Record4.SubTasks.Add(Record13Child4);
            Record4.SubTasks.Add(Record13Child5);
            Record4.SubTasks.Add(Record13Child6);
            Record4.SubTasks.Add(Record13Child7);
            Record4.SubTasks.Add(Record13Child8);
            Record4.SubTasks.Add(Record13Child9);

            GanttDataSource Record9 = new GanttDataSource()
            {
                TaskId = 32,
                TaskName = "Feedback and testing",
                StartDate = new DateTime(2025, 04, 04),
                EndDate = new DateTime(2025, 04, 21),
                SubTasks = new List<GanttDataSource>(),
            };
            GanttDataSource Record9Child1 = new GanttDataSource()
            {
                TaskId = 33,
                TaskName = "Internal testing and feedback",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 3,
                Progress = 45,
                Predecessor = "31",
            };
            GanttDataSource Record9Child2 = new GanttDataSource()
            {
                TaskId = 34,
                TaskName = "Customer testing and feedback",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 3,
                Progress = 50,
                Predecessor = "33",
            };
            Record9.SubTasks.Add(Record9Child1);
            Record9.SubTasks.Add(Record9Child2);
            GanttDataSource Record10 = new GanttDataSource()
            {
                TaskId = 35,
                TaskName = "Final product development",
                StartDate = new DateTime(2025, 04, 04),
                EndDate = new DateTime(2025, 04, 21),
                SubTasks = new List<GanttDataSource>(),
            };
            GanttDataSource Record10Child1 = new GanttDataSource()
            {
                TaskId = 36,
                TaskName = "Important improvements",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 4,
                Progress = 30,
                Predecessor = "34",
            };
            GanttDataSource Record10Child2 = new GanttDataSource()
            {
                TaskId = 37,
                TaskName = "Address any unforeseen issues",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 4,
                Progress = 30,
                Predecessor = "36ss",
                Indicators = new List<GanttIndicators>()
            };

            GanttIndicators indicator4 = new GanttIndicators()
            {
                date = new DateTime(2025, 06, 21),
                name = "Sales and marketing",
                tooltip = "Sales and marketing",
                iconClass = "salesPhase e-icons"
            };
            Record10Child2.Indicators.Add(indicator4);

            Record10.SubTasks.Add(Record10Child1);
            Record10.SubTasks.Add(Record10Child2);
            GanttDataSource Record11 = new GanttDataSource()
            {
                TaskId = 38,
                TaskName = "Final product",
                StartDate = new DateTime(2025, 04, 04),
                EndDate = new DateTime(2025, 04, 21),
                SubTasks = new List<GanttDataSource>(),
            };
            GanttDataSource Record11Child1 = new GanttDataSource()
            {
                TaskId = 39,
                TaskName = "Branding product",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 4,
                Predecessor = "37",
            };
            GanttDataSource Record11Child2 = new GanttDataSource()
            {
                TaskId = 40,
                TaskName = "Marketing and presales",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 4,
                Progress = 30,
                Predecessor = "39",
            };
            Record11.SubTasks.Add(Record11Child1);
            Record11.SubTasks.Add(Record11Child2);
            GanttDataSourceCollection.Add(Record1);
            GanttDataSourceCollection.Add(Record2);
            GanttDataSourceCollection.Add(Record3);
            GanttDataSourceCollection.Add(Record4);
            GanttDataSourceCollection.Add(Record5);
            GanttDataSourceCollection.Add(Record6);
            GanttDataSourceCollection.Add(Record7);
            GanttDataSourceCollection.Add(Record8);
            GanttDataSourceCollection.Add(Record9);
            GanttDataSourceCollection.Add(Record10);
            GanttDataSourceCollection.Add(Record11);
            return GanttDataSourceCollection;
        }

        public static List<GanttDataSource> TemplateData()
        {
            List<GanttDataSource> GanttDataSourceCollection = new List<GanttDataSource>();

            GanttDataSource Record1 = new GanttDataSource()
            {
                TaskId = 1,
                TaskName = "Product concept",
                StartDate = new DateTime(2025, 04, 02),
                EndDate = new DateTime(2025, 04, 21),
                SubTasks = new List<GanttDataSource>(),
            };

            GanttDataSource Child11 = new GanttDataSource()
            {
                TaskId = 2,
                TaskName = "Defining the product and its usage",
                StartDate = new DateTime(2025, 04, 02),
                Progress = 30,
                Duration = 3,
                ResourceId = new int[] { 2 }
            };

            GanttDataSource Child12 = new GanttDataSource()
            {
                TaskId = 3,
                TaskName = "Defining target audience",
                StartDate = new DateTime(2025, 04, 02),
                Duration = 3,
                ResourceId = new int[] { 3 }
            };

            GanttDataSource Child13 = new GanttDataSource()
            {
                TaskId = 4,
                TaskName = "Prepare product sketch and notes",
                StartDate = new DateTime(2025, 04, 02),
                Progress = 30,
                Duration = 2,
                Predecessor = "2",
                ResourceId = new int[] { 4 }
            };
            Record1.SubTasks.Add(Child11);
            Record1.SubTasks.Add(Child12);
            Record1.SubTasks.Add(Child13);

            GanttDataSource Record2 = new GanttDataSource()
            {
                TaskId = 5,
                TaskName = "Concept approval",
                StartDate = new DateTime(2025, 04, 02),
                Duration = 0,
                Predecessor = "3, 4",
                ResourceId = new int[] { 1 }
            };

            GanttDataSource Record3 = new GanttDataSource()
            {
                TaskId = 6,
                TaskName = "Market research",
                StartDate = new DateTime(2025, 04, 02),
                EndDate = new DateTime(2025, 04, 21),
                SubTasks = new List<GanttDataSource>(),
            };

            GanttDataSource Record6Child1 = new GanttDataSource()
            {
                TaskId = 7,
                TaskName = "Demand analysis",
                StartDate = new DateTime(2025, 04, 04),
                EndDate = new DateTime(2025, 04, 21),
                SubTasks = new List<GanttDataSource>(),
            };

            GanttDataSource Record7Child1 = new GanttDataSource()
            {
                TaskId = 8,
                TaskName = "Customer strength",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 4,
                Predecessor = "5",
                Progress = 30,
                ResourceId = new int[] { 5 }
            };

            GanttDataSource Record7Child2 = new GanttDataSource()
            {
                TaskId = 9,
                TaskName = "Market opportunity analysis",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 4,
                Predecessor = "5",
                ResourceId = new int[] { 6 }
            };
            Record6Child1.SubTasks.Add(Record7Child1);
            Record6Child1.SubTasks.Add(Record7Child2);

            GanttDataSource Record6Child2 = new GanttDataSource()
            {
                TaskId = 10,
                TaskName = "Competitor analysis",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 4,
                Predecessor = "7, 8",
                Progress = 30,
                ResourceId = new int[] { 4 }
            };
            GanttDataSource Record6Child3 = new GanttDataSource()
            {
                TaskId = 11,
                TaskName = "Product strength analsysis",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 4,
                Predecessor = "9",
                ResourceId = new int[] { 8 }
            };
            var productDesign = new GanttDataSource
            {
                TaskId = 12,
                TaskName = "Product design",
                StartDate = new DateTime(2025, 4, 5),
                EndDate = new DateTime(2025, 4, 12),
                SubTasks = new List<GanttDataSource>
        {
            new GanttDataSource
            {
                TaskId = 13,
                TaskName = "Create wireframes",
                StartDate = new DateTime(2025, 4, 5),
                Duration = 3,
                Predecessor = "11",
                Progress = 20,
                ResourceId = new int[] { 2 }
            },
            new GanttDataSource
            {
                TaskId = 14,
                TaskName = "Develop mockups",
                StartDate = new DateTime(2025, 4, 6),
                Duration = 3,
                Predecessor = "13",
                Progress = 10,
                ResourceId = new int[] { 4 }
            },
            new GanttDataSource
            {
                TaskId = 15,
                TaskName = "Design review",
                StartDate = new DateTime(2025, 4, 9),
                Duration = 2,
                Predecessor = "14",
                Progress = 0,
                ResourceId = new int[] { 8 }
            }
        }
            };

            // Design approval (Task 16, milestone)
            var designApproval = new GanttDataSource
            {
                TaskId = 16,
                TaskName = "Design approval",
                StartDate = new DateTime(2025, 4, 12),
                Duration = 0,
                Predecessor = "15",
                ResourceId = new int[] { 1 }
            };

            // Development (Task 17, with 18-20 as subtasks)
            var development = new GanttDataSource
            {
                TaskId = 17,
                TaskName = "Development",
                StartDate = new DateTime(2025, 4, 13),
                EndDate = new DateTime(2025, 4, 20),
                SubTasks = new List<GanttDataSource>
        {
            new GanttDataSource
            {
                TaskId = 18,
                TaskName = "Setup development environment",
                StartDate = new DateTime(2025, 4, 13),
                Duration = 2,
                Predecessor = "16",
                Progress = 0,
                ResourceId = new int[] { 1 }
            },
            new GanttDataSource
            {
                TaskId = 19,
                TaskName = "Develop core features",
                StartDate = new DateTime(2025, 4, 14),
                Duration = 3,
                Predecessor = "18",
                Progress = 0,
                ResourceId = new int[] { 2 }
            },
            new GanttDataSource
            {
                TaskId = 20,
                TaskName = "Integrate APIs",
                StartDate = new DateTime(2025, 4, 16),
                Duration = 3,
                Predecessor = "19",
                Progress = 0,
                ResourceId = new int[] { 5 }
            }
        }
            };

            // Development complete (Task 21, milestone)
            var developmentComplete = new GanttDataSource
            {
                TaskId = 21,
                TaskName = "Development complete",
                StartDate = new DateTime(2025, 4, 20),
                Duration = 0,
                Predecessor = "20",
                ResourceId = new int[] { 4 }
            };

            // Testing (Task 22, with 23-25 as subtasks)
            var testing = new GanttDataSource
            {
                TaskId = 22,
                TaskName = "Testing",
                StartDate = new DateTime(2025, 4, 21),
                EndDate = new DateTime(2025, 4, 27),
                SubTasks = new List<GanttDataSource>
        {
            new GanttDataSource
            {
                TaskId = 23,
                TaskName = "Unit testing",
                StartDate = new DateTime(2025, 4, 21),
                Duration = 3,
                Predecessor = "21",
                Progress = 0,
                ResourceId = new int[] { 5 }
            },
            new GanttDataSource
            {
                TaskId = 24,
                TaskName = "Integration testing",
                StartDate = new DateTime(2025, 4, 23),
                Duration = 3,
                Predecessor = "23",
                Progress = 0,
                ResourceId = new int[] { 6 }
            },
            new GanttDataSource
            {
                TaskId = 25,
                TaskName = "User acceptance testing",
                StartDate = new DateTime(2025, 4, 25),
                Duration = 2,
                Predecessor = "24",
                Progress = 0,
                ResourceId = new int[] { 2 }
            }
        }
            };

            // Test report approval (Task 26, milestone)
            var testReportApproval = new GanttDataSource
            {
                TaskId = 26,
                TaskName = "Test report approval",
                StartDate = new DateTime(2025, 4, 27),
                Duration = 0,
                Predecessor = "25",
                ResourceId = new int[] { 8 }
            };

            // Deployment (Task 27, with 28-30 as subtasks)
            var deployment = new GanttDataSource
            {
                TaskId = 27,
                TaskName = "Deployment",
                StartDate = new DateTime(2025, 4, 28),
                EndDate = new DateTime(2025, 4, 30),
                SubTasks = new List<GanttDataSource>
        {
            new GanttDataSource
            {
                TaskId = 28,
                TaskName = "Configure production environment",
                StartDate = new DateTime(2025, 4, 28),
                Duration = 2,
                Predecessor = "26",
                Progress = 0,
                ResourceId = new int[] { 5 }
            },
            new GanttDataSource
            {
                TaskId = 29,
                TaskName = "Deploy product",
                StartDate = new DateTime(2025, 4, 29),
                Duration = 1,
                Predecessor = "28",
                Progress = 0,
                ResourceId = new int[] { 4 }
            },
            new GanttDataSource
            {
                TaskId = 30,
                TaskName = "Deployment verification",
                StartDate = new DateTime(2025, 4, 30),
                Duration = 0,
                Predecessor = "29",
                ResourceId = new int[] { 2 }
            }
        }
            };


            Record3.SubTasks.Add(Record6Child1);
            Record3.SubTasks.Add(Record6Child2);
            Record3.SubTasks.Add(Record6Child3);
            // Add all to collection in order

            GanttDataSourceCollection.Add(Record1);
            GanttDataSourceCollection.Add(Record2);
            GanttDataSourceCollection.Add(Record3);
            GanttDataSourceCollection.Add(productDesign);
            GanttDataSourceCollection.Add(designApproval);
            GanttDataSourceCollection.Add(development);
            GanttDataSourceCollection.Add(developmentComplete);
            GanttDataSourceCollection.Add(testing);
            GanttDataSourceCollection.Add(testReportApproval);
            GanttDataSourceCollection.Add(deployment);
            return GanttDataSourceCollection;
        }

        public static List<GanttDataSource> OverviewData()
        {
             List<GanttDataSource> tasks = new List<GanttDataSource>()
    {
        new GanttDataSource()
        {
            TaskId = 1,
            TaskName = "E-commerce platform redesign",
            StartDate = new DateTime(2025, 2, 1),
            EndDate = new DateTime(2025, 12, 20),
            Progress = 36,
            Status = "In Progress",
            Priority = "Critical",
            Assignee = "Martin Tamer",
            Resource = new List<ResourceModel> { new ResourceModel { ResourceId = 1 } },
            Department = "IT",
            Predecessor = "",
            ConstraintType = 0,
            ConstraintDate = new DateTime(2025, 2, 1),
            ParentID = null
        },
        new GanttDataSource()
        {
            TaskId = 2,
            TaskName = "Project initiation",
            ParentID = 1,
            StartDate = new DateTime(2025, 2, 1),
            EndDate = new DateTime(2025, 2, 20),
            Progress = 100,
            Status = "Completed",
            Priority = "High",
            Assignee = "Rose Fuller",
            Resource = new List<ResourceModel> { new ResourceModel { ResourceId = 2 } },
            Department = "Project management",
            Predecessor = "",
            ConstraintType = 1,
            ConstraintDate = new DateTime(2025, 2, 1)
        },
        new GanttDataSource()
        {
            TaskId = 3,
            TaskName = "Stakeholder identification",
            ParentID = 2,
            StartDate = new DateTime(2025, 2, 1),
            EndDate = new DateTime(2025, 2, 17),
            Progress = 100,
            Status = "Completed",
            Priority = "Normal",
            Assignee = "Margaret Buchanan",
            Resource = new List<ResourceModel> { new ResourceModel { ResourceId = 3 } },
            Department = "Business analysis",
            Predecessor = "",
            ConstraintType = 2,
            ConstraintDate = new DateTime(2025, 2, 1)
        },
        new GanttDataSource()
        {
            TaskId = 4,
            TaskName = "Project charter creation",
            ParentID = 2,
            StartDate = new DateTime(2025, 2, 10),
            EndDate = new DateTime(2025, 2, 27),
            Progress = 100,
            Status = "Open",
            Priority = "High",
            Assignee = "Nancy Davolio",
            Resource = new List<ResourceModel> { new ResourceModel { ResourceId = 13 } },
            Department = "QA",
            Predecessor = "3FS",
            ConstraintType = 2,
            ConstraintDate = new DateTime(2025, 2, 10)
        },
        new GanttDataSource()
        {
            TaskId = 5,
            TaskName = "Kickoff meeting",
            ParentID = 2,
            StartDate = new DateTime(2025, 2, 28),
            EndDate = new DateTime(2025, 3, 10),
            Progress = 100,
            Status = "Completed",
            Priority = "Normal",
            Assignee = "Rose Fuller",
            Resource = new List<ResourceModel> { new ResourceModel { ResourceId = 2 } },
            Department = "Project management",
            Predecessor = "4FS",
            ConstraintType = 4,
            ConstraintDate = new DateTime(2025, 2, 28)
        },
        new GanttDataSource()
        {
            TaskId = 6,
            TaskName = "Requirements gathering",
            ParentID = 1,
            StartDate = new DateTime(2025, 3, 10),
            EndDate = new DateTime(2025, 3, 29),
            Progress = 100,
            Status = "Completed",
            Priority = "High",
            Assignee = "Margaret Buchanan",
            Resource = new List<ResourceModel> { new ResourceModel { ResourceId = 3 } },
            Department = "Business analysis",
            Predecessor = "2FS",
            ConstraintType = 5,
            ConstraintDate = new DateTime(2025, 3, 10)
        },
        new GanttDataSource()
        {
            TaskId = 7,
            TaskName = "User interviews",
            ParentID = 6,
            StartDate = new DateTime(2025, 3, 10),
            EndDate = new DateTime(2025, 3, 25),
            Progress = 100,
            Status = "Open",
            Priority = "Normal",
            Assignee = "Anne Dodsworth",
            Resource = new List<ResourceModel> { new ResourceModel { ResourceId = 14 } },
            Department = "Frontend development",
            Predecessor = "",
            ConstraintType = 6,
            ConstraintDate = new DateTime(2025, 3, 10)
        },
        new GanttDataSource()
        {
            TaskId = 8,
            TaskName = "Competitor analysis",
            ParentID = 6,
            StartDate = new DateTime(2025, 3, 25),
            EndDate = new DateTime(2025, 4, 10),
            Progress = 100,
            Status = "In Progress",
            Priority = "Low",
            Assignee = "Fuller King",
            Resource = new List<ResourceModel> { new ResourceModel { ResourceId = 4 } },
            Department = "Backend development",
            Predecessor = "",
            ConstraintType = 7,
            ConstraintDate = new DateTime(2025, 3, 25)
        },
        new GanttDataSource()
        {
            TaskId = 9,
            TaskName = "Requirements documentation",
            ParentID = 6,
            StartDate = new DateTime(2025, 4, 1),
            EndDate = new DateTime(2025, 4, 20),
            Progress = 100,
            Status = "Completed",
            Priority = "High",
            Assignee = "Nancy Davolio",
            Resource = new List<ResourceModel> { new ResourceModel { ResourceId = 13 } },
            Department = "QA",
            Predecessor = "7FS,8FS",
            ConstraintType = 0,
            ConstraintDate = new DateTime(2025, 4, 1)
        },
        new GanttDataSource()
        {
            TaskId = 10,
            TaskName = "Design phase",
            ParentID = 1,
            StartDate = new DateTime(2025, 4, 15),
            EndDate = new DateTime(2025, 5, 20),
            Progress = 90,
            Status = "In Progress",
            Priority = "Critical",
            Assignee = "Davolio Fuller",
            Resource = new List<ResourceModel> { new ResourceModel { ResourceId = 5 } },
            Department = "UX/UI design",
            Predecessor = "6FS",
            ConstraintType = 1,
            ConstraintDate = new DateTime(2025, 4, 15)
        },
        new GanttDataSource()
        {
            TaskId = 11,
            TaskName = "Information architecture",
            ParentID = 10,
            StartDate = new DateTime(2025, 4, 22),
            EndDate = new DateTime(2025, 5, 5),
            Progress = 100,
            Status = "Completed",
            Priority = "High",
            Assignee = "Van Jack",
            Resource = new List<ResourceModel> { new ResourceModel { ResourceId = 6 } },
            Department = "DevOps",
            Predecessor = "",
            ConstraintType = 2,
            ConstraintDate = new DateTime(2025, 4, 22)
        },
        new GanttDataSource()
        {
            TaskId = 12,
            TaskName = "Wireframing",
            ParentID = 10,
            StartDate = new DateTime(2025, 5, 6),
            EndDate = new DateTime(2025, 5, 20),
            Progress = 100,
            Status = "Completed",
            Priority = "Normal",
            Assignee = "Margaret Buchanan",
            Resource = new List<ResourceModel> { new ResourceModel { ResourceId = 3 } },
            Department = "Business analysis",
            Predecessor = "",
            ConstraintType = 3,
            ConstraintDate = new DateTime(2025, 5, 6)
        },
        new GanttDataSource()
        {
            TaskId = 13,
            TaskName = "Visual design",
            ParentID = 10,
            StartDate = new DateTime(2025, 5, 21),
            EndDate = new DateTime(2025, 5, 31),
            Progress = 80,
            Status = "Open",
            Priority = "High",
            Assignee = "Anne Dodsworth",
            Resource = new List<ResourceModel> { new ResourceModel { ResourceId = 14 } },
            Department = "Frontend development",
            Predecessor = "12FS",
            ConstraintType = 4,
            ConstraintDate = new DateTime(2025, 5, 21)
        },
        new GanttDataSource()
        {
            TaskId = 14,
            TaskName = "Development phase",
            ParentID = 1,
            StartDate = new DateTime(2025, 6, 1),
            EndDate = new DateTime(2025, 9, 1),
            Progress = 20,
            Status = "On Hold",
            Priority = "Critical",
            Assignee = "Construction Supervisor",
            Resource = new List<ResourceModel> { new ResourceModel { ResourceId = 12 } },
            Department = "Engineering",
            Predecessor = "10FS",
            ConstraintType = 5,
            ConstraintDate = new DateTime(2025, 6, 1)
        },
        new GanttDataSource()
        {
            TaskId = 15,
            TaskName = "Sprint 1: User authentication",
            ParentID = 14,
            StartDate = new DateTime(2025, 6, 10),
            EndDate = new DateTime(2025, 6, 26),
            Progress = 100,
            Status = "Completed",
            Priority = "High",
            Assignee = "Rachel Green",
            Resource = new List<ResourceModel> { new ResourceModel { ResourceId = 5 } },
            Department = "Engineering",
            Predecessor = "",
            ConstraintType = 6,
            ConstraintDate = new DateTime(2025, 6, 10)
        },
        new GanttDataSource()
        {
            TaskId = 16,
            TaskName = "Sprint 2: Product catalog",
            ParentID = 14,
            StartDate = new DateTime(2025, 7, 1),
            EndDate = new DateTime(2025, 7, 15),
            Progress = 100,
            Status = "Completed",
            Priority = "Normal",
            Assignee = "Margaret Buchanan",
            Resource = new List<ResourceModel> { new ResourceModel { ResourceId = 3 } },
            Department = "Business analysis",
            Predecessor = "",
            ConstraintType = 7,
            ConstraintDate = new DateTime(2025, 7, 1)
        },
        new GanttDataSource()
        {
            TaskId = 17,
            TaskName = "Sprint 3: Shopping cart",
            ParentID = 14,
            StartDate = new DateTime(2025, 7, 16),
            EndDate = new DateTime(2025, 7, 31),
            Progress = 100,
            Status = "Open",
            Priority = "High",
            Assignee = "Jack Davolio",
            Resource = new List<ResourceModel> { new ResourceModel { ResourceId = 8 } },
            Department = "Quality assurance",
            Predecessor = "",
            ConstraintType = 0,
            ConstraintDate = new DateTime(2025, 7, 16)
        },
        new GanttDataSource()
        {
            TaskId = 18,
            TaskName = "Sprint 4: Checkout process",
            ParentID = 14,
            StartDate = new DateTime(2025, 8, 1),
            EndDate = new DateTime(2025, 8, 15),
            Progress = 90,
            Status = "In Progress",
            Priority = "Critical",
            Assignee = "Anne Dodsworth",
            Resource = new List<ResourceModel> { new ResourceModel { ResourceId = 14 } },
            Department = "Frontend development",
            Predecessor = "",
            ConstraintType = 1,
            ConstraintDate = new DateTime(2025, 8, 1)
        },
        new GanttDataSource()
        {
            TaskId = 19,
            TaskName = "Sprint 5: User profile and orders",
            ParentID = 14,
            StartDate = new DateTime(2025, 8, 16),
            EndDate = new DateTime(2025, 8, 30),
            Progress = 0,
            Status = "Open",
            Priority = "Normal",
            Assignee = "Van Jack",
            Resource = new List<ResourceModel> { new ResourceModel { ResourceId = 6 } },
            Department = "DevOps",
            Predecessor = "",
            ConstraintType = 2,
            ConstraintDate = new DateTime(2025, 8, 16)
        },
        new GanttDataSource()
        {
            TaskId = 20,
            TaskName = "Sprint 6: Search and filtering",
            ParentID = 14,
            StartDate = new DateTime(2025, 9, 2),
            EndDate = new DateTime(2025, 9, 15),
            Progress = 0,
            Status = "Open",
            Priority = "Low",
            Assignee = "Davolio Fuller",
            Resource = new List<ResourceModel> { new ResourceModel { ResourceId = 5 } },
            Department = "UX/UI design",
            Predecessor = "",
            ConstraintType = 3,
            ConstraintDate = new DateTime(2025, 9, 2)
        },
        new GanttDataSource()
        {
            TaskId = 21,
            TaskName = "Sprint 7: Admin dashboard",
            ParentID = 14,
            StartDate = new DateTime(2025, 9, 16),
            EndDate = new DateTime(2025, 9, 30),
            Progress = 0,
            Status = "Open",
            Priority = "Normal",
            Assignee = "Margaret Buchanan",
            Resource = new List<ResourceModel> { new ResourceModel { ResourceId = 3 } },
            Department = "Business analysis",
            Predecessor = "",
            ConstraintType = 4,
            ConstraintDate = new DateTime(2025, 9, 16)
        },
        new GanttDataSource()
        {
            TaskId = 22,
            TaskName = "Sprint 8: Performance optimization",
            ParentID = 14,
            StartDate = new DateTime(2025, 10, 2),
            EndDate = new DateTime(2025, 10, 15),
            Progress = 0,
            Status = "Completed",
            Priority = "High",
            Assignee = "Van Jack",
            Resource = new List<ResourceModel> { new ResourceModel { ResourceId = 6 } },
            Department = "DevOps",
            Predecessor = "",
            ConstraintType = 4,
            ConstraintDate = new DateTime(2025, 10, 2)
        },
        new GanttDataSource()
        {
            TaskId = 23,
            TaskName = "Quality assurance",
            ParentID = 1,
            StartDate = new DateTime(2025, 9, 15),
            EndDate = new DateTime(2025, 10, 12),
            Progress = 40,
            Status = "In Progress",
            Priority = "Critical",
            Assignee = "Emma Watson",
            Resource = new List<ResourceModel>(),
            Department = "Quality assurance",
            Predecessor = "14FS",
            ConstraintType = 6,
            ConstraintDate = new DateTime(2025, 9, 15)
        },
        new GanttDataSource()
        {
            TaskId = 24,
            TaskName = "Unit testing",
            ParentID = 23,
            StartDate = new DateTime(2025, 9, 20),
            EndDate = new DateTime(2025, 10, 1),
            Progress = 0,
            Status = "Completed",
            Priority = "High",
            Assignee = "Chris Evans",
            Resource = new List<ResourceModel>(),
            Department = "Engineering",
            Predecessor = "",
            ConstraintType = 7,
            ConstraintDate = new DateTime(2025, 9, 20)
        },
        new GanttDataSource()
        {
            TaskId = 25,
            TaskName = "Integration testing",
            ParentID = 23,
            StartDate = new DateTime(2025, 10, 2),
            EndDate = new DateTime(2025, 10, 14),
            Progress = 0,
            Status = "In Progress",
            Priority = "Normal",
            Assignee = "Rose Fuller",
            Resource = new List<ResourceModel> { new ResourceModel { ResourceId = 2 } },
            Department = "Project management",
            Predecessor = "24FS",
            ConstraintType = 0,
            ConstraintDate = new DateTime(2025, 10, 2)
        },
        new GanttDataSource()
        {
            TaskId = 26,
            TaskName = "User acceptance testing",
            ParentID = 23,
            StartDate = new DateTime(2025, 10, 15),
            EndDate = new DateTime(2025, 10, 25),
            Progress = 0,
            Status = "In Progress",
            Priority = "High",
            Assignee = "Jack Davolio",
            Resource = new List<ResourceModel> { new ResourceModel { ResourceId = 8 } },
            Department = "Quality assurance",
            Predecessor = "25FS",
            ConstraintType = 1,
            ConstraintDate = new DateTime(2025, 10, 15)
        },
        new GanttDataSource()
        {
            TaskId = 27,
            TaskName = "Performance optimization",
            ParentID = 1,
            StartDate = new DateTime(2025, 10, 6),
            EndDate = new DateTime(2025, 10, 18),
            Progress = 0,
            Status = "Open",
            Priority = "Critical",
            Assignee = "Margaret Buchanan",
            Resource = new List<ResourceModel> { new ResourceModel { ResourceId = 3 } },
            Department = "Business analysis",
            Predecessor = "14FS",
            ConstraintType = 2,
            ConstraintDate = new DateTime(2025, 10, 6)
        },
        new GanttDataSource()
        {
            TaskId = 28,
            TaskName = "Frontend optimization",
            ParentID = 27,
            StartDate = new DateTime(2025, 10, 7),
            EndDate = new DateTime(2025, 10, 18),
            Progress = 0,
            Status = "Open",
            Priority = "High",
            Assignee = "Emily Chen",
            Resource = new List<ResourceModel>(),
            Department = "Engineering",
            Predecessor = "",
            ConstraintType = 3,
            ConstraintDate = new DateTime(2025, 10, 7)
        },
        new GanttDataSource()
        {
            TaskId = 29,
            TaskName = "Backend optimization",
            ParentID = 27,
            StartDate = new DateTime(2025, 10, 19),
            EndDate = new DateTime(2025, 10, 30),
            Progress = 0,
            Status = "Completed",
            Priority = "Normal",
            Assignee = "Davolio Fuller",
            Resource = new List<ResourceModel> { new ResourceModel { ResourceId = 5 } },
            Department = "UX/UI design",
            Predecessor = "28FS",
            ConstraintType = 4,
            ConstraintDate = new DateTime(2025, 10, 19)
        },
        new GanttDataSource()
        {
            TaskId = 30,
            TaskName = "Security audit",
            ParentID = 1,
            StartDate = new DateTime(2025, 11, 1),
            EndDate = new DateTime(2025, 11, 17),
            Progress = 0,
            Status = "Open",
            Priority = "Critical",
            Assignee = "Rose Fuller",
            Resource = new List<ResourceModel> { new ResourceModel { ResourceId = 2 } },
            Department = "Project management",
            Predecessor = "",
            ConstraintType = 2,
            ConstraintDate = new DateTime(2025, 11, 1)
        },
        new GanttDataSource()
        {
            TaskId = 31,
            TaskName = "Deployment",
            ParentID = 1,
            StartDate = new DateTime(2025, 11, 20),
            EndDate = new DateTime(2025, 11, 30),
            Progress = 0,
            Status = "In Progress",
            Priority = "Critical",
            Assignee = "Jack Davolio",
            Resource = new List<ResourceModel> { new ResourceModel { ResourceId = 8 } },
            Department = "Quality assurance",
            Predecessor = "",
            ConstraintType = 6,
            ConstraintDate = new DateTime(2025, 11, 20)
        },
        new GanttDataSource()
        {
            TaskId = 32,
            TaskName = "Infrastructure setup",
            ParentID = 31,
            StartDate = new DateTime(2025, 12, 1),
            EndDate = new DateTime(2025, 12, 10),
            Progress = 0,
            Status = "On Hold",
            Priority = "High",
            Assignee = "Margaret Buchanan",
            Resource = new List<ResourceModel> { new ResourceModel { ResourceId = 3 } },
            Department = "Business analysis",
            Predecessor = "30FS",
            ConstraintType = 7,
            ConstraintDate = new DateTime(2025, 12, 1)
        },
        new GanttDataSource()
        {
            TaskId = 33,
            TaskName = "Data migration",
            ParentID = 31,
            StartDate = new DateTime(2025, 12, 11),
            EndDate = new DateTime(2025, 12, 20),
            Progress = 0,
            Status = "Completed",
            Priority = "Normal",
            Assignee = "Davolio Fuller",
            Resource = new List<ResourceModel> { new ResourceModel { ResourceId = 5 } },
            Department = "UX/UI design",
            Predecessor = "32FS",
            ConstraintType = 0,
            ConstraintDate = new DateTime(2025, 12, 11)
        },
        new GanttDataSource()
        {
            TaskId = 34,
            TaskName = "Final deployment",
            ParentID = 31,
            StartDate = new DateTime(2025, 12, 21),
            EndDate = new DateTime(2025, 12, 29),
            Progress = 0,
            Status = "Completed",
            Priority = "Critical",
            Assignee = "Jack Davolio",
            Resource = new List<ResourceModel> { new ResourceModel { ResourceId = 8 } },
            Department = "Quality assurance",
            Predecessor = "33FS",
            ConstraintType = 1,
            ConstraintDate = new DateTime(2025, 12, 21)
        },
        new GanttDataSource()
        {
            TaskId = 35,
            TaskName = "Test user authentication",
            ParentID = 15,
            StartDate = new DateTime(2025, 6, 25),
            EndDate = new DateTime(2025, 7, 10),
            Progress = 0,
            Status = "Open",
            Priority = "High",
            Assignee = "Rose Fuller",
            Resource = new List<ResourceModel> { new ResourceModel { ResourceId = 2 } },
            Department = "Project management",
            Predecessor = "15FS",
            ConstraintType = 2,
            ConstraintDate = new DateTime(2025, 6, 25)
        },
        new GanttDataSource()
        {
            TaskId = 36,
            TaskName = "Enhance security measures",
            ParentID = 15,
            StartDate = new DateTime(2025, 7, 11),
            EndDate = new DateTime(2025, 7, 21),
            Progress = 0,
            Status = "Open",
            Priority = "Normal",
            Assignee = "Nancy Davolio",
            Resource = new List<ResourceModel> { new ResourceModel { ResourceId = 13 } },
            Department = "QA",
            Predecessor = "35FS",
            ConstraintType = 3,
            ConstraintDate = new DateTime(2025, 7, 11)
        },
        new GanttDataSource()
        {
            TaskId = 37,
            TaskName = "UI design review",
            ParentID = 16,
            StartDate = new DateTime(2025, 7, 15),
            EndDate = new DateTime(2025, 7, 27),
            Progress = 0,
            Status = "In Progress",
            Priority = "High",
            Assignee = "Jack Davolio",
            Resource = new List<ResourceModel> { new ResourceModel { ResourceId = 8 } },
            Department = "Quality assurance",
            Predecessor = "",
            ConstraintType = 4,
            ConstraintDate = new DateTime(2025, 7, 15)
        },
        new GanttDataSource()
        {
            TaskId = 38,
            TaskName = "Product page optimization",
            ParentID = 16,
            StartDate = new DateTime(2025, 7, 28),
            EndDate = new DateTime(2025, 8, 8),
            Progress = 0,
            Status = "In Progress",
            Priority = "Low",
            Assignee = "Davolio Fuller",
            Resource = new List<ResourceModel> { new ResourceModel { ResourceId = 5 } },
            Department = "UX/UI design",
            Predecessor = "",
            ConstraintType = 5,
            ConstraintDate = new DateTime(2025, 7, 28)
        },
        new GanttDataSource()
        {
            TaskId = 39,
            TaskName = "Cart functionality testing",
            ParentID = 17,
            StartDate = new DateTime(2025, 7, 31),
            EndDate = new DateTime(2025, 8, 13),
            Progress = 0,
            Status = "Completed",
            Priority = "High",
            Assignee = "Margaret Buchanan",
            Resource = new List<ResourceModel> { new ResourceModel { ResourceId = 3 } },
            Department = "Business analysis",
            Predecessor = "",
            ConstraintType = 6,
            ConstraintDate = new DateTime(2025, 7, 31)
        },
        new GanttDataSource()
        {
            TaskId = 40,
            TaskName = "Cart performance optimization",
            ParentID = 17,
            StartDate = new DateTime(2025, 8, 14),
            EndDate = new DateTime(2025, 8, 28),
            Progress = 0,
            Status = "In Progress",
            Priority = "Normal",
            Assignee = "Rose Fuller",
            Resource = new List<ResourceModel> { new ResourceModel { ResourceId = 2 } },
            Department = "Project management",
            Predecessor = "",
            ConstraintType = 7,
            ConstraintDate = new DateTime(2025, 8, 14)
        },
        new GanttDataSource()
        {
            TaskId = 41,
            TaskName = "Payment gateway integration",
            ParentID = 18,
            StartDate = new DateTime(2025, 8, 21),
            EndDate = new DateTime(2025, 9, 6),
            Progress = 0,
            Status = "Open",
            Priority = "Critical",
            Assignee = "Emily Chen",
            Resource = new List<ResourceModel>(),
            Department = "Engineering",
            Predecessor = "",
            ConstraintType = 0,
            ConstraintDate = new DateTime(2025, 8, 21)
        },
        new GanttDataSource()
        {
            TaskId = 42,
            TaskName = "Secure payment integration",
            ParentID = 18,
            StartDate = new DateTime(2025, 9, 7),
            EndDate = new DateTime(2025, 9, 20),
            Progress = 0,
            Status = "In Progress",
            Priority = "High",
            Assignee = "Davolio Fuller",
            Resource = new List<ResourceModel> { new ResourceModel { ResourceId = 5 } },
            Department = "UX/UI design",
            Predecessor = "",
            ConstraintType = 1,
            ConstraintDate = new DateTime(2025, 9, 7)
        },
        new GanttDataSource()
        {
            TaskId = 43,
            TaskName = "User profile UI update",
            ParentID = 19,
            StartDate = new DateTime(2025, 9, 11),
            EndDate = new DateTime(2025, 9, 24),
            Progress = 0,
            Status = "Completed",
            Priority = "Low",
            Assignee = "Jack Davolio",
            Resource = new List<ResourceModel> { new ResourceModel { ResourceId = 8 } },
            Department = "Quality assurance",
            Predecessor = "",
            ConstraintType = 2,
            ConstraintDate = new DateTime(2025, 9, 11)
        },
        new GanttDataSource()
        {
            TaskId = 44,
            TaskName = "Order history backend",
            ParentID = 19,
            StartDate = new DateTime(2025, 9, 25),
            EndDate = new DateTime(2025, 10, 8),
            Progress = 0,
            Status = "Completed",
            Priority = "High",
            Assignee = "Nancy Davolio",
            Resource = new List<ResourceModel> { new ResourceModel { ResourceId = 13 } },
            Department = "QA",
            Predecessor = "",
            ConstraintType = 3,
            ConstraintDate = new DateTime(2025, 9, 25)
        },
        new GanttDataSource()
        {
            TaskId = 45,
            TaskName = "Advanced search testing",
            ParentID = 20,
            StartDate = new DateTime(2025, 10, 15),
            EndDate = new DateTime(2025, 10, 28),
            Progress = 0,
            Status = "Open",
            Priority = "Normal",
            Assignee = "Anne Dodsworth",
            Resource = new List<ResourceModel> { new ResourceModel { ResourceId = 14 } },
            Department = "Frontend development",
            Predecessor = "",
            ConstraintType = 4,
            ConstraintDate = new DateTime(2025, 10, 15)
        },
        new GanttDataSource()
        {
            TaskId = 46,
            TaskName = "Filtering enhancement",
            ParentID = 20,
            StartDate = new DateTime(2025, 10, 29),
            EndDate = new DateTime(2025, 11, 11),
            Progress = 0,
            Status = "Completed",
            Priority = "Low",
            Assignee = "Anne Dodsworth",
            Resource = new List<ResourceModel> { new ResourceModel { ResourceId = 14 } },
            Department = "Frontend development",
            Predecessor = "",
            ConstraintType = 5,
            ConstraintDate = new DateTime(2025, 10, 29)
        },
        new GanttDataSource()
        {
            TaskId = 47,
            TaskName = "Admin dashboard design",
            ParentID = 21,
            StartDate = new DateTime(2025, 11, 15),
            EndDate = new DateTime(2025, 11, 28),
            Progress = 0,
            Status = "On Hold",
            Priority = "Normal",
            Assignee = "Nancy Davolio",
            Resource = new List<ResourceModel> { new ResourceModel { ResourceId = 13 } },
            Department = "QA",
            Predecessor = "",
            ConstraintType = 6,
            ConstraintDate = new DateTime(2025, 11, 15)
        },
        new GanttDataSource()
        {
            TaskId = 48,
            TaskName = "Dashboard analytics module",
            ParentID = 21,
            StartDate = new DateTime(2025, 12, 1),
            EndDate = new DateTime(2025, 12, 13),
            Progress = 0,
            Status = "Open",
            Priority = "High",
            Assignee = "Emily Chen",
            Resource = new List<ResourceModel>(),
            Department = "Engineering",
            Predecessor = "",
            ConstraintType = 7,
            ConstraintDate = new DateTime(2025, 12, 1)
        },
        new GanttDataSource()
        {
            TaskId = 49,
            TaskName = "Review existing optimizations",
            ParentID = 22,
            StartDate = new DateTime(2025, 12, 14),
            EndDate = new DateTime(2025, 12, 22),
            Progress = 0,
            Status = "In Progress",
            Priority = "Low",
            Assignee = "Emily Chen",
            Resource = new List<ResourceModel>(),
            Department = "Engineering",
            Predecessor = "",
            ConstraintType = 4,
            ConstraintDate = new DateTime(2025, 12, 10)
        },
        new GanttDataSource()
        {
            TaskId = 50,
            TaskName = "Implement new optimizations",
            ParentID = 22,
            StartDate = new DateTime(2025, 12, 23),
            EndDate = new DateTime(2025, 12, 30),
            Progress = 0,
            Status = "Completed",
            Priority = "Critical",
            Assignee = "Anne Dodsworth",
            Resource = new List<ResourceModel> { new ResourceModel { ResourceId = 14 } },
            Department = "Frontend development",
            Predecessor = "",
            ConstraintType = 2,
            ConstraintDate = new DateTime(2025, 12, 18)
        }
    };

            return tasks;
        }
        public static List<GanttDataSource> ZoomingData()
        {
            List<GanttDataSource> GanttDataSourceCollection = new List<GanttDataSource>();

            GanttDataSource Record1 = new GanttDataSource()
            {
                TaskId = 1,
                TaskName = "Product concept",
                StartDate = new DateTime(2025, 04, 02),
                EndDate = new DateTime(2025, 04, 21),
                SubTasks = new List<GanttDataSource>(),
            };

            GanttDataSource Child11 = new GanttDataSource()
            {
                TaskId = 2,
                TaskName = "Defining the product and its usage",
                StartDate = new DateTime(2025, 04, 02),
                Progress = 30,
                Duration = 3,
            };

            GanttDataSource Child12 = new GanttDataSource()
            {
                TaskId = 3,
                TaskName = "Defining target audience",
                StartDate = new DateTime(2025, 04, 02),
                Duration = 3,
            };

            GanttDataSource Child13 = new GanttDataSource()
            {
                TaskId = 4,
                TaskName = "Prepare product sketch and notes",
                StartDate = new DateTime(2025, 04, 02),
                Progress = 30,
                Duration = 2,
                Predecessor = "2"
            };
            Record1.SubTasks.Add(Child11);
            Record1.SubTasks.Add(Child12);
            Record1.SubTasks.Add(Child13);

            GanttDataSource Record2 = new GanttDataSource()
            {
                TaskId = 5,
                TaskName = "Concept approval",
                StartDate = new DateTime(2025, 04, 02),
                Duration = 0,
                Predecessor = "3, 4",
            };

            GanttDataSource Record3 = new GanttDataSource()
            {
                TaskId = 6,
                TaskName = "Market research",
                StartDate = new DateTime(2025, 04, 02),
                EndDate = new DateTime(2025, 04, 21),
                SubTasks = new List<GanttDataSource>(),
            };

            GanttDataSource Record6Child1 = new GanttDataSource()
            {
                TaskId = 7,
                TaskName = "Demand analysis",
                StartDate = new DateTime(2025, 04, 04),
                EndDate = new DateTime(2025, 04, 21),
                SubTasks = new List<GanttDataSource>(),
            };

            GanttDataSource Record7Child1 = new GanttDataSource()
            {
                TaskId = 8,
                TaskName = "Customer strength",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 4,
                Predecessor = "5",
                Progress = 30
            };

            GanttDataSource Record7Child2 = new GanttDataSource()
            {
                TaskId = 9,
                TaskName = "Market opportunity analysis",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 4,
                Predecessor = "5",
            };
            Record6Child1.SubTasks.Add(Record7Child1);
            Record6Child1.SubTasks.Add(Record7Child2);

            GanttDataSource Record6Child2 = new GanttDataSource()
            {
                TaskId = 10,
                TaskName = "Competitor analysis",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 4,
                Predecessor = "7, 8",
                Progress = 30,
            };
            GanttDataSource Record6Child3 = new GanttDataSource()
            {
                TaskId = 11,
                TaskName = "Product strength analsysis",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 4,
                Predecessor = "9",
            };
            GanttDataSource Record6Child4 = new GanttDataSource()
            {
                TaskId = 12,
                TaskName = "Research complete",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 1,
                Predecessor = "10",
            };
            GanttDataSource ProductDesign = new GanttDataSource
            {
                TaskId = 13,
                TaskName = "Product design",
                StartDate = new DateTime(2025, 4, 5),
                EndDate = new DateTime(2025, 4, 12),
                SubTasks = new List<GanttDataSource>(),
            };
            GanttDataSource ProductDesignChild1 = new GanttDataSource
            {
                TaskId = 14,
                TaskName = "Create wireframes",
                StartDate = new DateTime(2025, 4, 5),
                Duration = 3,
                Predecessor = "12",
                Progress = 20
            };
            GanttDataSource ProductDesignChild2 = new GanttDataSource
            {
                TaskId = 15,
                TaskName = "Develop mockups",
                StartDate = new DateTime(2025, 4, 7),
                Duration = 3,
                Predecessor = "14",
                Progress = 10
            };
            GanttDataSource ProductDesignChild3 = new GanttDataSource
            {
                TaskId = 16,
                TaskName = "Design review",
                StartDate = new DateTime(2025, 4, 10),
                Duration = 2,
                Predecessor = "15",
                Progress = 0
            };
            ProductDesign.SubTasks.Add(ProductDesignChild1);
            ProductDesign.SubTasks.Add(ProductDesignChild2);
            ProductDesign.SubTasks.Add(ProductDesignChild3);

            // 17. Design approval
            GanttDataSource DesignApproval = new GanttDataSource
            {
                TaskId = 17,
                TaskName = "Design approval",
                StartDate = new DateTime(2025, 4, 12),
                Duration = 0,
                Predecessor = "16",
                Indicators = new List<GanttIndicators>
        {
            new GanttIndicators
            {
                date = new DateTime(2025, 4, 12),
                name = "#review",
                tooltip = "Design approval meeting"
            }
        }
            };

            // 18. Development (parent)
            GanttDataSource Development = new GanttDataSource
            {
                TaskId = 18,
                TaskName = "Development",
                StartDate = new DateTime(2025, 4, 13),
                EndDate = new DateTime(2025, 4, 20),
                SubTasks = new List<GanttDataSource>(),
            };
            GanttDataSource DevelopmentChild1 = new GanttDataSource
            {
                TaskId = 19,
                TaskName = "Setup development environment",
                StartDate = new DateTime(2025, 4, 13),
                Duration = 2,
                Predecessor = "17",
                Progress = 0
            };
            GanttDataSource DevelopmentChild2 = new GanttDataSource
            {
                TaskId = 20,
                TaskName = "Develop core features",
                StartDate = new DateTime(2025, 4, 14),
                Duration = 3,
                Predecessor = "19",
                Progress = 0
            };
            GanttDataSource DevelopmentChild3 = new GanttDataSource
            {
                TaskId = 21,
                TaskName = "Integrate APIs",
                StartDate = new DateTime(2025, 4, 16),
                Duration = 3,
                Predecessor = "20",
                Progress = 0
            };
            Development.SubTasks.Add(DevelopmentChild1);
            Development.SubTasks.Add(DevelopmentChild2);
            Development.SubTasks.Add(DevelopmentChild3);

            // 22. Development complete
            GanttDataSource DevelopmentComplete = new GanttDataSource
            {
                TaskId = 22,
                TaskName = "Development complete",
                StartDate = new DateTime(2025, 4, 20),
                Duration = 0,
                Predecessor = "21",
                Indicators = new List<GanttIndicators>
        {
            new GanttIndicators
            {
                date = new DateTime(2025, 4, 20),
                name = "#milestone",
                tooltip = "Development completion milestone"
            }
        }
            };

            // 23. Testing (parent)
            GanttDataSource Testing = new GanttDataSource
            {
                TaskId = 23,
                TaskName = "Testing",
                StartDate = new DateTime(2025, 4, 21),
                EndDate = new DateTime(2025, 4, 27),
                SubTasks = new List<GanttDataSource>(),
            };
            GanttDataSource TestingChild1 = new GanttDataSource
            {
                TaskId = 24,
                TaskName = "Unit testing",
                StartDate = new DateTime(2025, 4, 21),
                Duration = 3,
                Predecessor = "22",
                Progress = 0
            };
            GanttDataSource TestingChild2 = new GanttDataSource
            {
                TaskId = 25,
                TaskName = "Integration testing",
                StartDate = new DateTime(2025, 4, 23),
                Duration = 3,
                Predecessor = "24",
                Progress = 0
            };
            GanttDataSource TestingChild3 = new GanttDataSource
            {
                TaskId = 26,
                TaskName = "User acceptance testing",
                StartDate = new DateTime(2025, 4, 25),
                Duration = 2,
                Predecessor = "25",
                Progress = 0
            };
            Testing.SubTasks.Add(TestingChild1);
            Testing.SubTasks.Add(TestingChild2);
            Testing.SubTasks.Add(TestingChild3);

            // 27. Test report approval
            GanttDataSource TestReportApproval = new GanttDataSource
            {
                TaskId = 27,
                TaskName = "Test report approval",
                StartDate = new DateTime(2025, 4, 27),
                Duration = 0,
                Predecessor = "26",
                Indicators = new List<GanttIndicators>
        {
            new GanttIndicators
            {
                date = new DateTime(2025, 4, 27),
                name = "#approval",
                tooltip = "Test report approval meeting"
            }
        }
            };

            // 28. Deployment (parent)
            GanttDataSource Deployment = new GanttDataSource
            {
                TaskId = 28,
                TaskName = "Deployment",
                StartDate = new DateTime(2025, 4, 28),
                EndDate = new DateTime(2025, 4, 30),
                SubTasks = new List<GanttDataSource>(),
            };
            GanttDataSource DeploymentChild1 = new GanttDataSource
            {
                TaskId = 29,
                TaskName = "Configure production environment",
                StartDate = new DateTime(2025, 4, 28),
                Duration = 2,
                Predecessor = "27",
                Progress = 0
            };
            GanttDataSource DeploymentChild2 = new GanttDataSource
            {
                TaskId = 30,
                TaskName = "Deploy product",
                StartDate = new DateTime(2025, 4, 30),
                Duration = 1,
                Predecessor = "29",
                Progress = 0
            };
            Deployment.SubTasks.Add(DeploymentChild1);
            Deployment.SubTasks.Add(DeploymentChild2);

            // --- Add All to Main Collection ---

            GanttDataSourceCollection.Add(Record1);
            GanttDataSourceCollection.Add(Record2);
            GanttDataSourceCollection.Add(Record3);
            GanttDataSourceCollection.Add(ProductDesign);
            GanttDataSourceCollection.Add(DesignApproval);
            GanttDataSourceCollection.Add(Development);
            GanttDataSourceCollection.Add(DevelopmentComplete);
            GanttDataSourceCollection.Add(Testing);
            GanttDataSourceCollection.Add(TestReportApproval);
            GanttDataSourceCollection.Add(Deployment);

            return GanttDataSourceCollection;
        }
        public static List<GanttResources> EditingResources()
        {
            List<GanttResources> GanttResourcesCollection = new List<GanttResources>();

            GanttResources Record1 = new GanttResources()
            {
                ResourceId = 1,
                ResourceName = "Martin Tamer"
            };
            GanttResources Record2 = new GanttResources()
            {
                ResourceId = 2,
                ResourceName = "Rose Fuller"
            };
            GanttResources Record3 = new GanttResources()
            {
                ResourceId = 3,
                ResourceName = "Margaret Buchanan"
            };
            GanttResources Record4 = new GanttResources()
            {
                ResourceId = 4,
                ResourceName = "Fuller King"
            };
            GanttResources Record5 = new GanttResources()
            {
                ResourceId = 5,
                ResourceName = "Davolio Fuller"
            };
            GanttResources Record6 = new GanttResources()
            {
                ResourceId = 6,
                ResourceName = "Van Jack"
            };
            GanttResources Record7 = new GanttResources()
            {
                ResourceId = 7,
                ResourceName = "Fuller Buchanan"
            };
            GanttResources Record8 = new GanttResources()
            {
                ResourceId = 8,
                ResourceName = "Jack Davolio"
            };
            GanttResources Record9 = new GanttResources()
            {
                ResourceId = 9,
                ResourceName = "Tamer Vinet"
            };
            GanttResources Record10 = new GanttResources()
            {
                ResourceId = 10,
                ResourceName = "Vinet Fuller"
            };
            GanttResources Record11 = new GanttResources()
            {
                ResourceId = 11,
                ResourceName = "Bergs Anton"
            };
            GanttResources Record12 = new GanttResources()
            {
                ResourceId = 12,
                ResourceName = "Construction Supervisor"
            };
             GanttResources Record13 = new GanttResources()
            {
                ResourceId = 13,
                ResourceName = "Nancy Davolio"
            };
            GanttResources Record14 = new GanttResources()
            {
                ResourceId = 14,
                ResourceName = "Anne Dodsworth"
            };
            GanttResourcesCollection.Add(Record1);
            GanttResourcesCollection.Add(Record2);
            GanttResourcesCollection.Add(Record3);
            GanttResourcesCollection.Add(Record4);
            GanttResourcesCollection.Add(Record5);
            GanttResourcesCollection.Add(Record6);
            GanttResourcesCollection.Add(Record7);
            GanttResourcesCollection.Add(Record8);
            GanttResourcesCollection.Add(Record9);
            GanttResourcesCollection.Add(Record10);
            GanttResourcesCollection.Add(Record11);
            GanttResourcesCollection.Add(Record12);
            GanttResourcesCollection.Add(Record13);
            GanttResourcesCollection.Add(Record14);
            return GanttResourcesCollection;
        }
        public static List<GanttDataSource> EditingData()
        {
          var GanttDataSourceCollection = new List<GanttDataSource>();

        GanttDataSource Record1 = new GanttDataSource()
        {
            TaskId = 1,
            TaskName = "Planning and permits",
            StartDate = new DateTime(2025, 4, 2),
            EndDate = new DateTime(2025, 4, 10),
            Duration = 7,
            Progress = 100,
            ResourceId = new int[] { 1, 2, 3 }
        };
        GanttDataSource Record2 = new GanttDataSource()
        {
            TaskId = 2,
            TaskName = "Site evaluation",
            StartDate = new DateTime(2025, 4, 2),
            EndDate = new DateTime(2025, 4, 4),
            Duration = 2,
            Progress = 100,
            ParentID = 1,
            ResourceId = new int[] { 1 }
        };
        GanttDataSource Record3 = new GanttDataSource()
        {
            TaskId = 3,
            TaskName = "Obtain permits",
            StartDate = new DateTime(2025, 4, 7),
            EndDate = new DateTime(2025, 4, 9),
            Duration = 3,
            Progress = 100,
            ParentID = 1,
            Predecessor = "2",
            ResourceId = new int[] { 2, 4 }
        };
        GanttDataSource Record4 = new GanttDataSource()
        {
            TaskId = 4,
            TaskName = "Finalize planning",
            StartDate = new DateTime(2025, 4, 10),
            EndDate = new DateTime(2025, 4, 11),
            Duration = 2,
            Progress = 100,
            ParentID = 1,
            Predecessor = "3",
            ResourceId = new int[] { 3 }
        };
        GanttDataSource Record5 = new GanttDataSource()
        {
            TaskId = 5,
            TaskName = "Site preparation",
            StartDate = new DateTime(2025, 4, 14),
            EndDate = new DateTime(2025, 4, 18),
            Duration = 5,
            Progress = 100,
            ResourceId = new int[] { 5, 6, 12 }
        };
        GanttDataSource Record6 = new GanttDataSource()
        {
            TaskId = 6,
            TaskName = "Site clearing",
            StartDate = new DateTime(2025, 4, 14),
            Duration = 0,
            Progress = 100,
            ParentID = 5,
            Predecessor = "4",
            ResourceId = new int[] { 5 }
        };
        GanttDataSource Record7 = new GanttDataSource()
        {
            TaskId = 7,
            TaskName = "Grading and excavation",
            StartDate = new DateTime(2025, 4, 15),
            EndDate = new DateTime(2025, 4, 17),
            Duration = 3,
            Progress = 100,
            ParentID = 5,
            Predecessor = "6",
            ResourceId = new int[] { 6, 7 }
        };
        GanttDataSource Record8 = new GanttDataSource()
        {
            TaskId = 8,
            TaskName = "Foundation work",
            StartDate = new DateTime(2025, 4, 18),
            EndDate = new DateTime(2025, 4, 21),
            Duration = 4,
            Progress = 100,
            ParentID = 5,
            Predecessor = "7",
            ResourceId = new int[] { 12 }
        };
        GanttDataSource Record9 = new GanttDataSource()
        {
            TaskId = 9,
            TaskName = "Foundation and basement",
            StartDate = new DateTime(2025, 4, 22),
            EndDate = new DateTime(2025, 4, 28),
            Duration = 5,
            Progress = 100,
            ParentID = 5,
            ResourceId = new int[] { 8, 9, 10 }
        };
        GanttDataSource Record10 = new GanttDataSource()
        {
            TaskId = 10,
            TaskName = "Pour foundation",
            StartDate = new DateTime(2025, 4, 22),
            EndDate = new DateTime(2025, 4, 23),
            Duration = 2,
            Progress = 100,
            ParentID = 9,
            Predecessor = "8",
            ResourceId = new int[] { 8 }
        };
        GanttDataSource Record11 = new GanttDataSource()
        {
            TaskId = 11,
            TaskName = "Cure foundation",
            StartDate = new DateTime(2025, 4, 24),
            EndDate = new DateTime(2025, 4, 25),
            Duration = 2,
            Progress = 100,
            ParentID = 9,
            Predecessor = "10",
            ResourceId = new int[] { 9 }
        };
        GanttDataSource Record12 = new GanttDataSource()
        {
            TaskId = 12,
            TaskName = "Basement walls",
            StartDate = new DateTime(2025, 4, 28),
            EndDate = new DateTime(2025, 4, 30),
            Duration = 3,
            Progress = 100,
            ParentID = 9,
            Predecessor = "11",
            ResourceId = new int[] { 10, 11 }
        };
        GanttDataSource Record13 = new GanttDataSource()
        {
            TaskId = 13,
            TaskName = "Framing",
            StartDate = new DateTime(2025, 5, 1),
            EndDate = new DateTime(2025, 5, 7),
            Duration = 5,
            Progress = 100,
            ResourceId = new int[] { 11, 12, 1 }
        };
        GanttDataSource Record14 = new GanttDataSource()
        {
            TaskId = 14,
            TaskName = "Frame floors",
            StartDate = new DateTime(2025, 5, 1),
            EndDate = new DateTime(2025, 5, 2),
            Duration = 2,
            Progress = 100,
            ParentID = 13,
            Predecessor = "12",
            ResourceId = new int[] { 11 }
        };
        GanttDataSource Record15 = new GanttDataSource()
        {
            TaskId = 15,
            TaskName = "Frame walls",
            StartDate = new DateTime(2025, 5, 5),
            EndDate = new DateTime(2025, 5, 6),
            Duration = 2,
            Progress = 100,
            ParentID = 13,
            Predecessor = "14",
            ResourceId = new int[] { 12 }
        };
        GanttDataSource Record16 = new GanttDataSource()
        {
            TaskId = 16,
            TaskName = "Install trusses",
            StartDate = new DateTime(2025, 5, 7),
            EndDate = new DateTime(2025, 5, 8),
            Duration = 2,
            Progress = 100,
            ParentID = 13,
            Predecessor = "15",
            ResourceId = new int[] { 1, 2 }
        };
        GanttDataSource Record17 = new GanttDataSource()
        {
            TaskId = 17,
            TaskName = "Roofing",
            StartDate = new DateTime(2025, 5, 9),
            EndDate = new DateTime(2025, 5, 13),
            Duration = 3,
            Progress = 100,
            Predecessor = "16",
            ResourceId = new int[] { 3, 4 }
        };
        GanttDataSource Record18 = new GanttDataSource()
        {
            TaskId = 18,
            TaskName = "Mechanical, Electrical, Plumbing",
            StartDate = new DateTime(2025, 5, 14),
            EndDate = new DateTime(2025, 5, 24),
            Duration = 9,
            Progress = 50,
            ResourceId = new int[] { 5, 6, 7 }
        };
        GanttDataSource Record19 = new GanttDataSource()
        {
            TaskId = 19,
            TaskName = "HVAC installation",
            StartDate = new DateTime(2025, 5, 14),
            EndDate = new DateTime(2025, 5, 16),
            Duration = 3,
            Progress = 100,
            ParentID = 18,
            Predecessor = "17",
            ResourceId = new int[] { 5 }
        };
        GanttDataSource Record20 = new GanttDataSource()
        {
            TaskId = 20,
            TaskName = "Plumbing installation",
            StartDate = new DateTime(2025, 5, 19),
            EndDate = new DateTime(2025, 5, 21),
            Duration = 3,
            Progress = 50,
            ParentID = 18,
            Predecessor = "19",
            ResourceId = new int[] { 6 }
        };
        GanttDataSource Record21 = new GanttDataSource()
        {
            TaskId = 21,
            TaskName = "Electrical installation",
            StartDate = new DateTime(2025, 5, 22),
            EndDate = new DateTime(2025, 5, 24),
            Duration = 3,
            Progress = 0,
            ParentID = 18,
            Predecessor = "20",
            ResourceId = new int[] { 7, 8 }
        };
        GanttDataSource Record22 = new GanttDataSource()
        {
            TaskId = 22,
            TaskName = "Interior finishing",
            StartDate = new DateTime(2025, 5, 26),
            EndDate = new DateTime(2025, 6, 17),
            Duration = 15,
            Progress = 0,
            Predecessor = "21",
            ResourceId = new int[] { 9, 10, 11 }
        };
        GanttDataSource Record23 = new GanttDataSource()
        {
            TaskId = 23,
            TaskName = "Insulation and drywall",
            StartDate = new DateTime(2025, 5, 26),
            EndDate = new DateTime(2025, 5, 30),
            Duration = 5,
            Progress = 0,
            ParentID = 22,
            Predecessor = "21",
            ResourceId = new int[] { 9 }
        };
        GanttDataSource Record24 = new GanttDataSource()
        {
            TaskId = 24,
            TaskName = "Interior painting",
            StartDate = new DateTime(2025, 6, 2),
            EndDate = new DateTime(2025, 6, 5),
            Duration = 4,
            Progress = 0,
            ParentID = 22,
            Predecessor = "23",
            ResourceId = new int[] { 10 }
        };
        GanttDataSource Record25 = new GanttDataSource()
        {
            TaskId = 25,
            TaskName = "Flooring installation",
            StartDate = new DateTime(2025, 6, 6),
            EndDate = new DateTime(2025, 6, 9),
            Duration = 4,
            Progress = 0,
            ParentID = 22,
            Predecessor = "24",
            ResourceId = new int[] { 11 }
        };
        GanttDataSource Record26 = new GanttDataSource()
        {
            TaskId = 26,
            TaskName = "Cabinet and fixture setup",
            StartDate = new DateTime(2025, 6, 10),
            EndDate = new DateTime(2025, 6, 12),
            Duration = 3,
            Progress = 0,
            ParentID = 22,
            Predecessor = "25",
            ResourceId = new int[] { 12 }
        };
        GanttDataSource Record27 = new GanttDataSource()
        {
            TaskId = 27,
            TaskName = "Final fixture installation",
            StartDate = new DateTime(2025, 6, 13),
            EndDate = new DateTime(2025, 6, 15),
            Duration = 3,
            Progress = 0,
            ParentID = 22,
            Predecessor = "26",
            ResourceId = new int[] { 1 }
        };
        GanttDataSource Record28 = new GanttDataSource()
        {
            TaskId = 28,
            TaskName = "Exterior finishing",
            StartDate = new DateTime(2025, 6, 16),
            EndDate = new DateTime(2025, 6, 19),
            Duration = 4,
            Progress = 0,
            Predecessor = "27",
            ResourceId = new int[] { 2, 3 }
        };
        GanttDataSource Record29 = new GanttDataSource()
        {
            TaskId = 29,
            TaskName = "Landscaping",
            StartDate = new DateTime(2025, 6, 20),
            EndDate = new DateTime(2025, 6, 25),
            Duration = 5,
            Progress = 0,
            Predecessor = "28",
            ResourceId = new int[] { 4, 5 }
        };
        GanttDataSource Record30 = new GanttDataSource()
        {
            TaskId = 30,
            TaskName = "Final inspection",
            StartDate = new DateTime(2025, 6, 26),
            EndDate = new DateTime(2025, 6, 30),
            Duration = 3,
            Progress = 0,
            Predecessor = "29",
            ResourceId = new int[] { 6 },
            Indicators = new List<GanttIndicators>()
            {
                new GanttIndicators
                {
                    date = new DateTime(2025, 6, 30),
                    name = "Final inspection",
                    tooltip = "Final inspection completed",
                    iconClass = "okIcon e-icons"
                }
            }
        };
        GanttDataSource Record31 = new GanttDataSource()
        {
            TaskId = 31,
            TaskName = "Correction of issues",
            StartDate = new DateTime(2025, 7, 1),
            EndDate = new DateTime(2025, 7, 3),
            Duration = 3,
            Progress = 0,
            Predecessor = "30",
            ResourceId = new int[] { 7, 8 }
        };
        GanttDataSource Record32 = new GanttDataSource()
        {
            TaskId = 32,
            TaskName = "Final walkthrough",
            StartDate = new DateTime(2025, 7, 4),
            EndDate = new DateTime(2025, 7, 7),
            Duration = 2,
            Progress = 0,
            Predecessor = "31",
            ResourceId = new int[] { 9 }
        };
        GanttDataSource Record33 = new GanttDataSource()
        {
            TaskId = 33,
            TaskName = "Handover preparation",
            StartDate = new DateTime(2025, 7, 8),
            EndDate = new DateTime(2025, 7, 10),
            Duration = 3,
            Progress = 0,
            Predecessor = "32",
            ResourceId = new int[] { 10 }
        };
        GanttDataSource Record34 = new GanttDataSource()
        {
            TaskId = 34,
            TaskName = "Client handover",
            StartDate = new DateTime(2025, 7, 11),
            EndDate = new DateTime(2025, 7, 12),
            Duration = 2,
            Progress = 0,
            Predecessor = "33",
            ResourceId = new int[] { 11 }
        };
        GanttDataSource Record35 = new GanttDataSource()
        {
            TaskId = 35,
            TaskName = "Warranty period begins",
            StartDate = new DateTime(2025, 7, 14),
            EndDate = new DateTime(2025, 7, 15),
            Duration = 2,
            Progress = 0,
            Predecessor = "34",
            ResourceId = new int[] { 12 },
            Indicators = new List<GanttIndicators>()
            {
                new GanttIndicators
                {
                    date = new DateTime(2025, 7, 15),
                    name = "Warranty Start",
                    tooltip = "Warranty period started",
                    iconClass = "description e-icons"
                }
            }
        };
        GanttDataSource Record36 = new GanttDataSource()
        {
            TaskId = 36,
            TaskName = "Routine maintenance visits",
            StartDate = new DateTime(2025, 7, 16),
            EndDate = new DateTime(2025, 7, 25),
            Duration = 10,
            Progress = 0,
            Predecessor = "35",
            ResourceId = new int[] { 1, 2 }
        };
        GanttDataSource Record37 = new GanttDataSource()
        {
            TaskId = 37,
            TaskName = "First year warranty review",
            StartDate = new DateTime(2025, 7, 28),
            EndDate = new DateTime(2025, 8, 1),
            Duration = 5,
            Progress = 0,
            Predecessor = "36",
            ResourceId = new int[] { 3, 4 }
        };
        GanttDataSource Record38 = new GanttDataSource()
        {
            TaskId = 38,
            TaskName = "Final project documentation",
            StartDate = new DateTime(2025, 8, 4),
            EndDate = new DateTime(2025, 8, 6),
            Duration = 3,
            Progress = 0,
            Predecessor = "37",
            ResourceId = new int[] { 5 }
        };
        GanttDataSource Record39 = new GanttDataSource()
        {
            TaskId = 39,
            TaskName = "Celebrate project completion",
            StartDate = new DateTime(2025, 8, 7),
            EndDate = new DateTime(2025, 8, 9),
            Duration = 3,
            Progress = 0,
            Predecessor = "38",
            ResourceId = new int[] { 6, 7 },
            Indicators = new List<GanttIndicators>()
            {
                new GanttIndicators
                {
                    date = new DateTime(2025, 8, 9),
                    name = "Project Completion",
                    tooltip = "Project completion celebrated",
                    iconClass = "okIcon e-icons"
                }
            }
        };
        GanttDataSource Record40 = new GanttDataSource()
        {
            TaskId = 40,
            TaskName = "Begin next project planning",
            StartDate = new DateTime(2025, 8, 10),
            EndDate = new DateTime(2025, 8, 13),
            Duration = 4,
            Progress = 0,
            Predecessor = "39",
            ResourceId = new int[] { 8, 9 }
        };

        GanttDataSourceCollection.Add(Record1);
        GanttDataSourceCollection.Add(Record2);
        GanttDataSourceCollection.Add(Record3);
        GanttDataSourceCollection.Add(Record4);
        GanttDataSourceCollection.Add(Record5);
        GanttDataSourceCollection.Add(Record6);
        GanttDataSourceCollection.Add(Record7);
        GanttDataSourceCollection.Add(Record8);
        GanttDataSourceCollection.Add(Record9);
        GanttDataSourceCollection.Add(Record10);
        GanttDataSourceCollection.Add(Record11);
        GanttDataSourceCollection.Add(Record12);
        GanttDataSourceCollection.Add(Record13);
        GanttDataSourceCollection.Add(Record14);
        GanttDataSourceCollection.Add(Record15);
        GanttDataSourceCollection.Add(Record16);
        GanttDataSourceCollection.Add(Record17);
        GanttDataSourceCollection.Add(Record18);
        GanttDataSourceCollection.Add(Record19);
        GanttDataSourceCollection.Add(Record20);
        GanttDataSourceCollection.Add(Record21);
        GanttDataSourceCollection.Add(Record22);
        GanttDataSourceCollection.Add(Record23);
        GanttDataSourceCollection.Add(Record24);
        GanttDataSourceCollection.Add(Record25);
        GanttDataSourceCollection.Add(Record26);
        GanttDataSourceCollection.Add(Record27);
        GanttDataSourceCollection.Add(Record28);
        GanttDataSourceCollection.Add(Record29);
        GanttDataSourceCollection.Add(Record30);
        GanttDataSourceCollection.Add(Record31);
        GanttDataSourceCollection.Add(Record32);
        GanttDataSourceCollection.Add(Record33);
        GanttDataSourceCollection.Add(Record34);
        GanttDataSourceCollection.Add(Record35);
        GanttDataSourceCollection.Add(Record36);
        GanttDataSourceCollection.Add(Record37);
        GanttDataSourceCollection.Add(Record38);
        GanttDataSourceCollection.Add(Record39);
        GanttDataSourceCollection.Add(Record40);

        return GanttDataSourceCollection;
        }
        public static List<GanttDataSource> DefaultEditingData()
        {
            return new List<GanttDataSource>
            {
                new GanttDataSource
                {
                    TaskId = 1,
                    TaskName = "Planning and permits",
                    StartDate = new DateTime(2025, 4, 2),
                    EndDate = new DateTime(2025, 4, 10),
                    Duration = 7,
                    Progress = 100,
                    ResourceId = new int[] { 1, 2, 3 }
                },

                new GanttDataSource
                {
                    TaskId = 2,
                    TaskName = "Site evaluation",
                    StartDate = new DateTime(2025, 4, 2),
                    EndDate = new DateTime(2025, 4, 4),
                    Duration = 2,
                    Progress = 100,
                    ParentID = 1,
                    ResourceId = new int[] { 1 }
                },

                new GanttDataSource
                {
                    TaskId = 3,
                    TaskName = "Obtain permits",
                    StartDate = new DateTime(2025, 4, 7),
                    EndDate = new DateTime(2025, 4, 9),
                    Duration = 3,
                    Progress = 100,
                    ParentID = 1,
                    Predecessor = "2",
                    ResourceId = new int[] { 2, 4 }
                },

                new GanttDataSource
                {
                    TaskId = 4,
                    TaskName = "Finalize planning",
                    StartDate = new DateTime(2025, 4, 10),
                    EndDate = new DateTime(2025, 4, 11),
                    Duration = 1,
                    DurationUnit = "week",
                    Progress = 100,
                    ParentID = 1,
                    Predecessor = "3",
                    ResourceId = new int[] { 3 }
                },

                new GanttDataSource
                {
                    TaskId = 5,
                    TaskName = "Site preparation",
                    StartDate = new DateTime(2025, 4, 14),
                    EndDate = new DateTime(2025, 4, 18),
                    Duration = 5,
                    DurationUnit = "month",
                    Progress = 100,
                    ResourceId = new int[] { 5, 6, 12 }
                },

                new GanttDataSource
                {
                    TaskId = 6,
                    TaskName = "Site clearing",
                    StartDate = new DateTime(2025, 4, 10),
                    Duration = 0,
                    Progress = 100,
                    ParentID = 5,
                    ResourceId = new int[] { 5 }
                },

                new GanttDataSource
                {
                    TaskId = 7,
                    TaskName = "Grading and excavation",
                    StartDate = new DateTime(2025, 4, 15),
                    EndDate = new DateTime(2025, 4, 17),
                    Duration = 3,
                    Progress = 100,
                    ParentID = 5,
                    Predecessor = "6",
                    ResourceId = new int[] { 6, 7 }
                },

                new GanttDataSource
                {
                    TaskId = 8,
                    TaskName = "Foundation work",
                    StartDate = new DateTime(2025, 4, 18),
                    EndDate = new DateTime(2025, 4, 21),
                    Duration = 3,
                    DurationUnit = "week",
                    Progress = 100,
                    ParentID = 5,
                    Predecessor = "7",
                    ResourceId = new int[] { 12 }
                },

                new GanttDataSource
                {
                    TaskId = 9,
                    TaskName = "Foundation and basement",
                    StartDate = new DateTime(2025, 4, 22),
                    EndDate = new DateTime(2025, 4, 28),
                    Duration = 5,
                    Progress = 100,
                    ParentID = 5,
                    ResourceId = new int[] { 8, 9, 10 }
                },

                new GanttDataSource
                {
                    TaskId = 10,
                    TaskName = "Pour foundation",
                    StartDate = new DateTime(2025, 4, 8),
                    EndDate = new DateTime(2025, 4, 23),
                    Duration = 1,
                    DurationUnit = "week",
                    Progress = 100,
                    ParentID = 9,
                    ResourceId = new int[] { 8 }
                },

                new GanttDataSource
                {
                    TaskId = 11,
                    TaskName = "Cure foundation",
                    StartDate = new DateTime(2025, 4, 24),
                    EndDate = new DateTime(2025, 4, 25),
                    Duration = 2,
                    Progress = 100,
                    ParentID = 9,
                    Predecessor = "10",
                    ResourceId = new int[] { 9 }
                },

                new GanttDataSource
                {
                    TaskId = 12,
                    TaskName = "Basement walls",
                    StartDate = new DateTime(2025, 4, 28),
                    EndDate = new DateTime(2025, 4, 30),
                    Duration = 3,
                    Progress = 100,
                    ParentID = 9,
                    Predecessor = "11",
                    ResourceId = new int[] { 10, 11 }
                },

                new GanttDataSource
                {
                    TaskId = 13,
                    TaskName = "Framing",
                    StartDate = new DateTime(2025, 5, 1),
                    EndDate = new DateTime(2025, 5, 7),
                    Duration = 5,
                    Progress = 100,
                    ResourceId = new int[] { 11, 12, 1 }
                },

                new GanttDataSource
                {
                    TaskId = 14,
                    TaskName = "Frame floors",
                    StartDate = new DateTime(2025, 5, 1),
                    EndDate = new DateTime(2025, 5, 2),
                    Duration = 2,
                    Progress = 100,
                    ParentID = 13,
                    Predecessor = "12",
                    ResourceId = new int[] { 11 }
                },

                new GanttDataSource
                {
                    TaskId = 15,
                    TaskName = "Frame walls",
                    StartDate = new DateTime(2025, 5, 5),
                    EndDate = new DateTime(2025, 5, 6),
                    Duration = 2,
                    DurationUnit = "week",
                    Progress = 100,
                    ParentID = 13,
                    Predecessor = "14",
                    ResourceId = new int[] { 12 }
                },

                new GanttDataSource
                {
                    TaskId = 16,
                    TaskName = "Install trusses",
                    StartDate = new DateTime(2025, 5, 7),
                    EndDate = new DateTime(2025, 5, 8),
                    Duration = 2,
                    Progress = 100,
                    ParentID = 13,
                    Predecessor = "15",
                    ResourceId = new int[] { 1, 2 }
                },

                new GanttDataSource
                {
                    TaskId = 17,
                    TaskName = "Roofing",
                    StartDate = new DateTime(2025, 5, 9),
                    EndDate = new DateTime(2025, 5, 13),
                    Duration = 3,
                    Progress = 100,
                    Predecessor = "16",
                    ResourceId = new int[] { 3, 4 }
                },

                new GanttDataSource
                {
                    TaskId = 18,
                    TaskName = "Mechanical, Electrical, Plumbing",
                    StartDate = new DateTime(2025, 5, 14),
                    EndDate = new DateTime(2025, 5, 24),
                    Duration = 9,
                    Progress = 50,
                    ResourceId = new int[] { 5, 6, 7 }
                },

                new GanttDataSource
                {
                    TaskId = 19,
                    TaskName = "HVAC installation",
                    StartDate = new DateTime(2025, 5, 14),
                    EndDate = new DateTime(2025, 5, 16),
                    Duration = 3,
                    Progress = 100,
                    ParentID = 18,
                    Predecessor = "17",
                    ResourceId = new int[] { 5 }
                },

                new GanttDataSource
                {
                    TaskId = 20,
                    TaskName = "Plumbing installation",
                    StartDate = new DateTime(2025, 5, 19),
                    EndDate = new DateTime(2025, 5, 21),
                    Duration = 3,
                    DurationUnit = "week",
                    Progress = 50,
                    ParentID = 18,
                    Predecessor = "19",
                    ResourceId = new int[] { 6 }
                },
                new GanttDataSource
                {
                    TaskId = 21,
                    TaskName = "Electrical installation",
                    StartDate = new DateTime(2025, 5, 22),
                    EndDate = new DateTime(2025, 5, 24),
                    Duration = 3,
                    Progress = 0,
                    ParentID = 18,
                    Predecessor = "20",
                    ResourceId = new int[] { 7, 8 }
                },

                new GanttDataSource
                {
                    TaskId = 22,
                    TaskName = "Interior finishing",
                    StartDate = new DateTime(2025, 5, 26),
                    EndDate = new DateTime(2025, 6, 17),
                    Duration = 2,
                    DurationUnit = "month",
                    Progress = 0,
                    Predecessor = "21",
                    ResourceId = new int[] { 9, 10, 11 }
                },

                new GanttDataSource
                {
                    TaskId = 23,
                    TaskName = "Insulation and drywall",
                    StartDate = new DateTime(2025, 5, 26),
                    EndDate = new DateTime(2025, 5, 30),
                    Duration = 5,
                    Progress = 0,
                    ParentID = 22,
                    Predecessor = "21",
                    ResourceId = new int[] { 9 }
                },

                new GanttDataSource
                {
                    TaskId = 24,
                    TaskName = "Interior painting",
                    StartDate = new DateTime(2025, 6, 2),
                    EndDate = new DateTime(2025, 6, 5),
                    Duration = 4,
                    Progress = 0,
                    ParentID = 22,
                    Predecessor = "23",
                    ResourceId = new int[] { 10 }
                },

                new GanttDataSource
                {
                    TaskId = 25,
                    TaskName = "Flooring installation",
                    StartDate = new DateTime(2025, 6, 6),
                    EndDate = new DateTime(2025, 6, 9),
                    Duration = 4,
                    DurationUnit = "week",
                    Progress = 0,
                    ParentID = 22,
                    Predecessor = "24",
                    ResourceId = new int[] { 11 }
                },

                new GanttDataSource
                {
                    TaskId = 26,
                    TaskName = "Cabinet and fixture setup",
                    StartDate = new DateTime(2025, 6, 10),
                    EndDate = new DateTime(2025, 6, 12),
                    Duration = 3,
                    Progress = 0,
                    ParentID = 22,
                    Predecessor = "25",
                    ResourceId = new int[] { 12 }
                },

                new GanttDataSource
                {
                    TaskId = 27,
                    TaskName = "Final fixture installation",
                    StartDate = new DateTime(2025, 6, 13),
                    EndDate = new DateTime(2025, 6, 15),
                    Duration = 3,
                    Progress = 0,
                    ParentID = 22,
                    Predecessor = "26",
                    ResourceId = new int[] { 1 }
                },

                new GanttDataSource
                {
                    TaskId = 28,
                    TaskName = "Exterior finishing",
                    StartDate = new DateTime(2025, 6, 16),
                    EndDate = new DateTime(2025, 6, 19),
                    Duration = 4,
                    Progress = 0,
                    Predecessor = "27",
                    ResourceId = new int[] { 2, 3 }
                },

                new GanttDataSource
                {
                    TaskId = 29,
                    TaskName = "Landscaping",
                    StartDate = new DateTime(2025, 6, 20),
                    EndDate = new DateTime(2025, 6, 25),
                    Duration = 5,
                    Progress = 0,
                    Predecessor = "28",
                    ResourceId = new int[] { 4, 5 }
                },

                new GanttDataSource
                {
                    TaskId = 30,
                    TaskName = "Final inspection",
                    StartDate = new DateTime(2025, 6, 26),
                    EndDate = new DateTime(2025, 6, 30),
                    Duration = 3,
                    Progress = 0,
                    Predecessor = "29",
                    ResourceId = new int[] { 6 }
                },

                new GanttDataSource
                {
                    TaskId = 31,
                    TaskName = "Correction of issues",
                    StartDate = new DateTime(2025, 7, 1),
                    EndDate = new DateTime(2025, 7, 3),
                    Duration = 3,
                    Progress = 0,
                    Predecessor = "30",
                    ResourceId = new int[] { 7, 8 }
                },

                new GanttDataSource
                {
                    TaskId = 32,
                    TaskName = "Final walkthrough",
                    StartDate = new DateTime(2025, 7, 4),
                    EndDate = new DateTime(2025, 7, 7),
                    Duration = 2,
                    Progress = 0,
                    Predecessor = "31",
                    ResourceId = new int[] { 9 }
                },

                new GanttDataSource
                {
                    TaskId = 33,
                    TaskName = "Handover preparation",
                    StartDate = new DateTime(2025, 7, 8),
                    EndDate = new DateTime(2025, 7, 10),
                    Duration = 3,
                    DurationUnit = "week",
                    Progress = 0,
                    Predecessor = "32",
                    ResourceId = new int[] { 10 }
                },

                new GanttDataSource
                {
                    TaskId = 34,
                    TaskName = "Client handover",
                    StartDate = new DateTime(2025, 7, 11),
                    EndDate = new DateTime(2025, 7, 12),
                    Duration = 2,
                    Progress = 0,
                    Predecessor = "33",
                    ResourceId = new int[] { 11 }
                },

                new GanttDataSource
                {
                    TaskId = 35,
                    TaskName = "Warranty period begins",
                    StartDate = new DateTime(2025, 7, 14),
                    EndDate = new DateTime(2025, 7, 15),
                    Duration = 2,
                    DurationUnit = "week",
                    Progress = 0,
                    Predecessor = "34",
                    ResourceId = new int[] { 12 }
                },

                new GanttDataSource
                {
                    TaskId = 36,
                    TaskName = "Routine maintenance visits",
                    StartDate = new DateTime(2025, 7, 16),
                    EndDate = new DateTime(2025, 7, 25),
                    Duration = 10,
                    Progress = 0,
                    Predecessor = "35",
                    ResourceId = new int[] { 1, 2 }
                },

                new GanttDataSource
                {
                    TaskId = 37,
                    TaskName = "First year warranty review",
                    StartDate = new DateTime(2025, 7, 28),
                    EndDate = new DateTime(2025, 8, 1),
                    Duration = 5,
                    Progress = 0,
                    Predecessor = "36",
                    ResourceId = new int[] { 3, 4 }
                },

                new GanttDataSource
                {
                    TaskId = 38,
                    TaskName = "Final project documentation",
                    StartDate = new DateTime(2025, 8, 4),
                    EndDate = new DateTime(2025, 8, 6),
                    Duration = 3,
                    Progress = 0,
                    Predecessor = "37",
                    ResourceId = new int[] { 5 }
                },

                new GanttDataSource
                {
                    TaskId = 39,
                    TaskName = "Celebrate project completion",
                    StartDate = new DateTime(2025, 8, 7),
                    EndDate = new DateTime(2025, 8, 9),
                    Duration = 3,
                    Progress = 0,
                    Predecessor = "38",
                    ResourceId = new int[] { 6, 7 }
                },

                new GanttDataSource
                {
                    TaskId = 40,
                    TaskName = "Begin next project planning",
                    StartDate = new DateTime(2025, 8, 10),
                    EndDate = new DateTime(2025, 8, 13),
                    Duration = 4,
                    Progress = 0,
                    Predecessor = "39",
                    ResourceId = new int[] { 8, 9 }
                }                
            };
        }
        public static List<GanttDataSource> ContextMenuData()
        {
            return new List<GanttDataSource>()
            {
                new GanttDataSource()
                {
                    TaskId = 1,
                    TaskName = "Planning and permits",
                    StartDate = new DateTime(2025, 4, 2),
                    EndDate = new DateTime(2025, 4, 10),
                    Duration = 7,
                    Progress = 100,
                    ResourceId = new int[] { 1, 2, 3 }
                },

                new GanttDataSource()
                {
                    TaskId = 2,
                    TaskName = "Site evaluation",
                    StartDate = new DateTime(2025, 4, 2),
                    EndDate = new DateTime(2025, 4, 4),
                    Duration = 2,
                    Progress = 100,
                    ParentID = 1,
                    ResourceId = new int[] { 1 }
                },

                new GanttDataSource()
                {
                    TaskId = 3,
                    TaskName = "Obtain permits",
                    StartDate = new DateTime(2025, 4, 7),
                    EndDate = new DateTime(2025, 4, 9),
                    Duration = 3,
                    Progress = 100,
                    ParentID = 1,
                    Predecessor = "2",
                    ResourceId = new int[] { 2, 4 }
                },

                new GanttDataSource()
                {
                    TaskId = 4,
                    TaskName = "Finalize planning",
                    ParentID = 1,
                    ResourceId = new int[] { 3 }
                },

                new GanttDataSource()
                {
                    TaskId = 5,
                    TaskName = "Site preparation",
                    StartDate = new DateTime(2025, 4, 14),
                    EndDate = new DateTime(2025, 4, 18),
                    Duration = 5,
                    Progress = 100,
                    ResourceId = new int[] { 5, 6, 12 }
                },

                new GanttDataSource()
                {
                    TaskId = 6,
                    TaskName = "Site clearing",
                    StartDate = new DateTime(2025, 4, 4),
                    Duration = 0,
                    Progress = 100,
                    ParentID = 5,
                    ResourceId = new int[] { 5 }
                },

                new GanttDataSource()
                {
                    TaskId = 7,
                    TaskName = "Grading and excavation",
                    StartDate = new DateTime(2025, 4, 15),
                    EndDate = new DateTime(2025, 4, 17),
                    Duration = 3,
                    Progress = 100,
                    ParentID = 5,
                    Predecessor = "6",
                    ResourceId = new int[] { 6, 7 }
                },

                new GanttDataSource()
                {
                    TaskId = 8,
                    TaskName = "Foundation work",
                    StartDate = new DateTime(2025, 4, 18),
                    EndDate = new DateTime(2025, 4, 21),
                    Duration = 3,
                    Progress = 100,
                    ParentID = 5,
                    Predecessor = "7",
                    ResourceId = new int[] { 12 }
                },

                new GanttDataSource()
                {
                    TaskId = 9,
                    TaskName = "Foundation and basement",
                    StartDate = new DateTime(2025, 4, 22),
                    EndDate = new DateTime(2025, 4, 28),
                    Duration = 4,
                    Progress = 100,
                    ParentID = 5,
                    ResourceId = new int[] { 8, 9, 10 }
                },

                new GanttDataSource()
                {
                    TaskId = 10,
                    TaskName = "Pour foundation",
                    StartDate = new DateTime(2025, 4, 7),
                    EndDate = new DateTime(2025, 4, 23),
                    Duration = 2,
                    Progress = 100,
                    ParentID = 9,
                    ResourceId = new int[] { 8 }
                },

                new GanttDataSource()
                {
                    TaskId = 11,
                    TaskName = "Cure foundation",
                    ParentID = 9,
                    ResourceId = new int[] { 9 }
                },

                new GanttDataSource()
                {
                    TaskId = 12,
                    TaskName = "Basement walls",
                    StartDate = new DateTime(2025, 4, 28),
                    EndDate = new DateTime(2025, 4, 30),
                    Duration = 3,
                    Progress = 100,
                    ParentID = 9,
                    ResourceId = new int[] { 10, 11 }
                },

                new GanttDataSource()
                {
                    TaskId = 13,
                    TaskName = "Framing",
                    StartDate = new DateTime(2025, 5, 1),
                    EndDate = new DateTime(2025, 5, 7),
                    Duration = 5,
                    Progress = 100,
                    ResourceId = new int[] { 11, 12, 1 }
                },

                new GanttDataSource()
                {
                    TaskId = 14,
                    TaskName = "Frame floors",
                    StartDate = new DateTime(2025, 4, 7),
                    EndDate = new DateTime(2025, 5, 2),
                    Duration = 2,
                    Progress = 100,
                    ParentID = 13,
                    ResourceId = new int[] { 11 }
                },

                new GanttDataSource()
                {
                    TaskId = 15,
                    TaskName = "Frame walls",
                    StartDate = new DateTime(2025, 5, 5),
                    EndDate = new DateTime(2025, 5, 6),
                    Duration = 2,
                    Progress = 100,
                    ParentID = 13,
                    Predecessor = "14",
                    ResourceId = new int[] { 12 }
                },

                new GanttDataSource()
                {
                    TaskId = 16,
                    TaskName = "Install trusses",
                    StartDate = new DateTime(2025, 5, 7),
                    EndDate = new DateTime(2025, 5, 8),
                    Duration = 2,
                    Progress = 100,
                    ParentID = 13,
                    Predecessor = "15",
                    ResourceId = new int[] { 1, 2 }
                },

                new GanttDataSource()
                {
                    TaskId = 17,
                    TaskName = "Roofing",
                    StartDate = new DateTime(2025, 5, 9),
                    EndDate = new DateTime(2025, 5, 13),
                    Duration = 3,
                    Progress = 100,
                    Predecessor = "16",
                    ResourceId = new int[] { 3, 4 }
                },

                new GanttDataSource()
                {
                    TaskId = 18,
                    TaskName = "Mechanical, Electrical, Plumbing",
                    StartDate = new DateTime(2025, 5, 14),
                    EndDate = new DateTime(2025, 5, 24),
                    Duration = 9,
                    Progress = 50,
                    ResourceId = new int[] { 5, 6, 7 }
                },

                new GanttDataSource()
                {
                    TaskId = 19,
                    TaskName = "HVAC installation",
                    StartDate = new DateTime(2025, 5, 14),
                    EndDate = new DateTime(2025, 5, 16),
                    Duration = 3,
                    Progress = 100,
                    ParentID = 18,
                    Predecessor = "17",
                    ResourceId = new int[] { 5 }
                },

                new GanttDataSource()
                {
                    TaskId = 20,
                    TaskName = "Plumbing installation",
                    StartDate = new DateTime(2025, 5, 19),
                    EndDate = new DateTime(2025, 5, 21),
                    Duration = 3,
                    Progress = 50,
                    ParentID = 18,
                    Predecessor = "19",
                    ResourceId = new int[] { 6 }
                },

                new GanttDataSource()
                {
                    TaskId = 21,
                    TaskName = "Electrical installation",
                    StartDate = new DateTime(2025, 5, 22),
                    EndDate = new DateTime(2025, 5, 24),
                    Duration = 3,
                    Progress = 0,
                    ParentID = 18,
                    Predecessor = "20",
                    ResourceId = new int[] { 7, 8 }
                },

                new GanttDataSource()
                {
                    TaskId = 22,
                    TaskName = "Interior finishing",
                    StartDate = new DateTime(2025, 5, 26),
                    EndDate = new DateTime(2025, 6, 17),
                    Duration = 15,
                    Progress = 0,
                    Predecessor = "21",
                    ResourceId = new int[] { 9, 10, 11 }
                },

                new GanttDataSource()
                {
                    TaskId = 23,
                    TaskName = "Insulation and drywall",
                    StartDate = new DateTime(2025, 5, 26),
                    EndDate = new DateTime(2025, 5, 30),
                    Duration = 5,
                    Progress = 0,
                    ParentID = 22,
                    Predecessor = "21",
                    ResourceId = new int[] { 9 }
                },

                new GanttDataSource()
                {
                    TaskId = 24,
                    TaskName = "Interior painting",
                    StartDate = new DateTime(2025, 6, 2),
                    EndDate = new DateTime(2025, 6, 5),
                    Duration = 4,
                    Progress = 0,
                    ParentID = 22,
                    Predecessor = "23",
                    ResourceId = new int[] { 10 }
                },

                new GanttDataSource()
                {
                    TaskId = 25,
                    TaskName = "Flooring installation",
                    StartDate = new DateTime(2025, 6, 6),
                    EndDate = new DateTime(2025, 6, 9),
                    Duration = 4,
                    Progress = 0,
                    ParentID = 22,
                    Predecessor = "24",
                    ResourceId = new int[] { 11 }
                },

                new GanttDataSource()
                {
                    TaskId = 26,
                    TaskName = "Cabinet and fixture setup",
                    StartDate = new DateTime(2025, 6, 10),
                    EndDate = new DateTime(2025, 6, 12),
                    Duration = 3,
                    Progress = 0,
                    ParentID = 22,
                    Predecessor = "25",
                    ResourceId = new int[] { 12 }
                },

                new GanttDataSource()
                {
                    TaskId = 27,
                    TaskName = "Final fixture installation",
                    StartDate = new DateTime(2025, 6, 13),
                    EndDate = new DateTime(2025, 6, 15),
                    Duration = 3,
                    Progress = 0,
                    ParentID = 22,
                    Predecessor = "26",
                    ResourceId = new int[] { 1 }
                },

                new GanttDataSource()
                {
                    TaskId = 28,
                    TaskName = "Exterior finishing",
                    StartDate = new DateTime(2025, 6, 16),
                    EndDate = new DateTime(2025, 6, 19),
                    Duration = 4,
                    Progress = 0,
                    Predecessor = "27",
                    ResourceId = new int[] { 2, 3 }
                        },

                new GanttDataSource()
                {
                    TaskId = 29,
                    TaskName = "Landscaping",
                    StartDate = new DateTime(2025, 6, 20),
                    EndDate = new DateTime(2025, 6, 25),
                    Duration = 5,
                    Progress = 0,
                    Predecessor = "28",
                    ResourceId = new int[] { 4, 5 }
                },

                new GanttDataSource()
                {
                    TaskId = 30,
                    TaskName = "Final inspection",
                    StartDate = new DateTime(2025, 6, 26),
                    EndDate = new DateTime(2025, 6, 30),
                    Duration = 3,
                    Progress = 0,
                    Predecessor = "29",
                    ResourceId = new int[] { 6 }
                },

                new GanttDataSource()
                {
                    TaskId = 31,
                    TaskName = "Correction of issues",
                    StartDate = new DateTime(2025, 7, 1),
                    EndDate = new DateTime(2025, 7, 3),
                    Duration = 3,
                    Progress = 0,
                    Predecessor = "30",
                    ResourceId = new int[] { 7, 8 }
                },

                new GanttDataSource()
                {
                    TaskId = 32,
                    TaskName = "Final walkthrough",
                    StartDate = new DateTime(2025, 7, 4),
                    EndDate = new DateTime(2025, 7, 7),
                    Duration = 2,
                    Progress = 0,
                    Predecessor = "31",
                    ResourceId = new int[] { 9 }
                },

                new GanttDataSource()
                {
                    TaskId = 33,
                    TaskName = "Handover preparation",
                    StartDate = new DateTime(2025, 7, 8),
                    EndDate = new DateTime(2025, 7, 10),
                    Duration = 3,
                    Progress = 0,
                    Predecessor = "32",
                    ResourceId = new int[] { 10 }
                },

                new GanttDataSource()
                {
                    TaskId = 34,
                    TaskName = "Client handover",
                    StartDate = new DateTime(2025, 7, 11),
                    EndDate = new DateTime(2025, 7, 12),
                    Duration = 2,
                    Progress = 0,
                    Predecessor = "33",
                    ResourceId = new int[] { 11 }
                },

                new GanttDataSource()
                {
                    TaskId = 35,
                    TaskName = "Warranty period begins",
                    StartDate = new DateTime(2025, 7, 14),
                    EndDate = new DateTime(2025, 7, 15),
                    Duration = 2,
                    Progress = 0,
                    Predecessor = "34",
                    ResourceId = new int[] { 12 }
                },

                new GanttDataSource()
                {
                    TaskId = 36,
                    TaskName = "Routine maintenance visits",
                    StartDate = new DateTime(2025, 7, 16),
                    EndDate = new DateTime(2025, 7, 25),
                    Duration = 10,
                    Progress = 0,
                    Predecessor = "35",
                    ResourceId = new int[] { 1, 2 }
                },

                new GanttDataSource()
                {
                    TaskId = 37,
                    TaskName = "First year warranty review",
                    StartDate = new DateTime(2025, 7, 28),
                    EndDate = new DateTime(2025, 8, 1),
                    Duration = 5,
                    Progress = 0,
                    Predecessor = "36",
                    ResourceId = new int[] { 3, 4 }
                },

                new GanttDataSource()
                {
                    TaskId = 38,
                    TaskName = "Final project documentation",
                    StartDate = new DateTime(2025, 8, 4),
                    EndDate = new DateTime(2025, 8, 6),
                    Duration = 3,
                    Progress = 0,
                    Predecessor = "37",
                    ResourceId = new int[] { 5 }
                },

                new GanttDataSource()
                {
                    TaskId = 39,
                    TaskName = "Celebrate project completion",
                    StartDate = new DateTime(2025, 8, 7),
                    EndDate = new DateTime(2025, 8, 9),
                    Duration = 3,
                    Progress = 0,
                    Predecessor = "38",
                    ResourceId = new int[] { 6, 7 }
                },

                new GanttDataSource()
                {
                    TaskId = 40,
                    TaskName = "Begin next project planning",
                    StartDate = new DateTime(2025, 8, 10),
                    EndDate = new DateTime(2025, 8, 13),
                    Duration = 4,
                    Progress = 0,
                    Predecessor = "39",
                    ResourceId = new int[] { 8, 9 }
                }
            };
        }
        public static List<GanttDataSource> DialogData()
        {
            List<GanttDataSource> GanttDataSourceCollection = new List<GanttDataSource>();

            // Record 1: Project Kickoff
            GanttDataSource Record1 = new GanttDataSource()
            {
                TaskId = 1,
                TaskName = "Project kickoff",
                StartDate = new DateTime(2025, 04, 01),
                EndDate = new DateTime(2025, 04, 03),
                ConstraintType = 4,
                ConstraintDate = new DateTime(2025, 04, 01),
                IsManual = true,
                SubTasks = new List<GanttDataSource>()
            };
            GanttDataSource Record1Child1 = new GanttDataSource()
            {
                TaskId = 2,
                TaskName = "Requirement analysis",
                StartDate = new DateTime(2025, 04, 01),
                Duration = 2,
                Progress = 100,
                Resources = new List<ResourceModel>
            {
                new ResourceModel { ResourceId = 1, ResourceUnit = 70 },
                new ResourceModel { ResourceId = 2, ResourceUnit = 70 }
            },
                ConstraintType = 4,
                ConstraintDate = new DateTime(2025, 04, 01),
                BaselineStartDate = new DateTime(2025, 04, 01),
                BaselineDuration = 2,
                Work = 32,
                Segments = new List<GanttSegment>
            {
                new GanttSegment { StartDate = new DateTime(2025, 04, 01), Duration = 1 },
                new GanttSegment { StartDate = new DateTime(2025, 04, 02), Duration = 1 }
            }
            };
            GanttDataSource Record1Child2 = new GanttDataSource()
            {
                TaskId = 3,
                TaskName = "Feasibility study",
                StartDate = new DateTime(2025, 04, 03),
                Duration = 3,
                Progress = 30,
                Predecessor = "2FS",
                Resources = new List<ResourceModel>
            {
                new ResourceModel { ResourceId = 2, ResourceUnit = 70 },
                new ResourceModel { ResourceId = 3, ResourceUnit = 70 }
            },
                ConstraintType = 2,
                ConstraintDate = new DateTime(2025, 04, 05),
                IsManual = true,
                Work = 24
            };
            Record1.SubTasks.Add(Record1Child1);
            Record1.SubTasks.Add(Record1Child2);

            // Record 2: Design Phase
            GanttDataSource Record2 = new GanttDataSource()
            {
                TaskId = 4,
                TaskName = "Design phase",
                StartDate = new DateTime(2025, 04, 04),
                EndDate = new DateTime(2025, 04, 11),
                ConstraintType = 0,
                IsManual = true,
                SubTasks = new List<GanttDataSource>()
            };
            GanttDataSource Record2Child1 = new GanttDataSource()
            {
                TaskId = 5,
                TaskName = "UI design",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 4,
                Progress = 60,
                Resources = new List<ResourceModel>
            {
                new ResourceModel { ResourceId = 1, ResourceUnit = 70 }
            },
                ConstraintType = 4,
                ConstraintDate = new DateTime(2025, 04, 04),
                BaselineStartDate = new DateTime(2025, 04, 04),
                BaselineDuration = 4,
                Work = 32,
                Segments = new List<GanttSegment>
            {
                new GanttSegment { StartDate = new DateTime(2025, 04, 04), Duration = 2 },
                new GanttSegment { StartDate = new DateTime(2025, 04, 06), Duration = 2 }
            }
            };
            GanttDataSource Record2Child2 = new GanttDataSource()
            {
                TaskId = 6,
                TaskName = "Database design",
                StartDate = new DateTime(2025, 04, 08),
                Duration = 4,
                Progress = 40,
                Predecessor = "5FS",
                Resources = new List<ResourceModel>
            {
                new ResourceModel { ResourceId = 8, ResourceUnit = 70 }
            },
                ConstraintType = 2,
                ConstraintDate = new DateTime(2025, 04, 08),
                IsManual = true,
                Work = 32,
                Segments = new List<GanttSegment>
            {
                new GanttSegment { StartDate = new DateTime(2025, 04, 08), Duration = 2 },
                new GanttSegment { StartDate = new DateTime(2025, 04, 10), Duration = 2 }
            }
            };
            Record2.SubTasks.Add(Record2Child1);
            Record2.SubTasks.Add(Record2Child2);

            // Record 3: Development Phase
            GanttDataSource Record3 = new GanttDataSource()
            {
                TaskId = 7,
                TaskName = "Development phase",
                StartDate = new DateTime(2025, 04, 12),
                EndDate = new DateTime(2025, 04, 28),
                ConstraintType = 0,
                SubTasks = new List<GanttDataSource>()
            };
            GanttDataSource Record3Child1 = new GanttDataSource()
            {
                TaskId = 8,
                TaskName = "Frontend development",
                StartDate = new DateTime(2025, 04, 12),
                Duration = 6,
                Progress = 20,
                Resources = new List<ResourceModel>
            {
                new ResourceModel { ResourceId = 4, ResourceUnit = 70 },
                new ResourceModel { ResourceId = 5, ResourceUnit = 70 },
                new ResourceModel { ResourceId = 1, ResourceUnit = 70 },
                new ResourceModel { ResourceId = 2, ResourceUnit = 70 }
            },
                ConstraintType = 4,
                ConstraintDate = new DateTime(2025, 04, 12),
                IsManual = true,
                Work = 48
            };
            GanttDataSource Record3Child2 = new GanttDataSource()
            {
                TaskId = 9,
                TaskName = "Backend development",
                StartDate = new DateTime(2025, 04, 18),
                Duration = 8,
                Progress = 10,
                Predecessor = "8FS",
                Resources = new List<ResourceModel>
            {
                new ResourceModel { ResourceId = 5, ResourceUnit = 70 },
                new ResourceModel { ResourceId = 6, ResourceUnit = 70 }
            },
                ConstraintType = 2,
                ConstraintDate = new DateTime(2025, 04, 18),
                BaselineStartDate = new DateTime(2025, 04, 18),
                BaselineDuration = 8,
                Work = 64,
                Segments = new List<GanttSegment>
            {
                new GanttSegment { StartDate = new DateTime(2025, 04, 18), Duration = 4 },
                new GanttSegment { StartDate = new DateTime(2025, 04, 22), Duration = 4 }
            }
            };
            GanttDataSource Record3Child3 = new GanttDataSource()
            {
                TaskId = 10,
                TaskName = "API integration",
                StartDate = new DateTime(2025, 04, 26),
                Duration = 3,
                Progress = 0,
                Predecessor = "9FS",
                Resources = new List<ResourceModel>
            {
                new ResourceModel { ResourceId = 6, ResourceUnit = 70 }
            },
                ConstraintType = 2,
                ConstraintDate = new DateTime(2025, 04, 26),
                IsManual = true,
                Work = 24
            };
            Record3.SubTasks.Add(Record3Child1);
            Record3.SubTasks.Add(Record3Child2);
            Record3.SubTasks.Add(Record3Child3);

            // Record 4: Testing Phase
            GanttDataSource Record4 = new GanttDataSource()
            {
                TaskId = 11,
                TaskName = "Testing phase",
                StartDate = new DateTime(2025, 04, 29),
                EndDate = new DateTime(2025, 05, 08),
                ConstraintType = 0,
                SubTasks = new List<GanttDataSource>()
            };
            GanttDataSource Record4Child1 = new GanttDataSource()
            {
                TaskId = 12,
                TaskName = "Unit testing",
                StartDate = new DateTime(2025, 04, 29),
                Duration = 3,
                Progress = 0,
                Resources = new List<ResourceModel>
            {
                new ResourceModel { ResourceId = 7, ResourceUnit = 70 }
            },
                ConstraintType = 4,
                ConstraintDate = new DateTime(2025, 04, 29),
                IsManual = true,
                Work = 24,
                Segments = new List<GanttSegment>
            {
                new GanttSegment { StartDate = new DateTime(2025, 04, 29), Duration = 2 },
                new GanttSegment { StartDate = new DateTime(2025, 05, 01), Duration = 1 }
            }
            };
            GanttDataSource Record4Child2 = new GanttDataSource()
            {
                TaskId = 13,
                TaskName = "Integration testing",
                StartDate = new DateTime(2025, 05, 02),
                Duration = 3,
                Progress = 0,
                Predecessor = "12FS",
                Resources = new List<ResourceModel>
            {
                new ResourceModel { ResourceId = 8, ResourceUnit = 70 }
            },
                ConstraintType = 2,
                ConstraintDate = new DateTime(2025, 05, 02),
                BaselineStartDate = new DateTime(2025, 05, 02),
                BaselineDuration = 3,
                Work = 24
            };
            GanttDataSource Record4Child3 = new GanttDataSource()
            {
                TaskId = 14,
                TaskName = "User acceptance testing",
                StartDate = new DateTime(2025, 05, 05),
                Duration = 4,
                Progress = 0,
                Predecessor = "13FS",
                Resources = new List<ResourceModel>
            {
                new ResourceModel { ResourceId = 1, ResourceUnit = 70 }
            },
                ConstraintType = 2,
                ConstraintDate = new DateTime(2025, 05, 05),
                IsManual = true,
                Work = 32
            };
            Record4.SubTasks.Add(Record4Child1);
            Record4.SubTasks.Add(Record4Child2);
            Record4.SubTasks.Add(Record4Child3);

            // Record 5: Deployment Phase
            GanttDataSource Record5 = new GanttDataSource()
            {
                TaskId = 15,
                TaskName = "Deployment phase",
                StartDate = new DateTime(2025, 05, 09),
                EndDate = new DateTime(2025, 05, 13),
                ConstraintType = 0,
                SubTasks = new List<GanttDataSource>()
            };
            GanttDataSource Record5Child1 = new GanttDataSource()
            {
                TaskId = 16,
                TaskName = "Server setup",
                StartDate = new DateTime(2025, 05, 09),
                Duration = 2,
                Progress = 0,
                Resources = new List<ResourceModel>
            {
                new ResourceModel { ResourceId = 2, ResourceUnit = 70 },
                new ResourceModel { ResourceId = 3, ResourceUnit = 70 }
            },
                ConstraintType = 4,
                ConstraintDate = new DateTime(2025, 05, 09),
                IsManual = true,
                Work = 16,
                Segments = new List<GanttSegment>
            {
                new GanttSegment { StartDate = new DateTime(2025, 05, 09), Duration = 1 },
                new GanttSegment { StartDate = new DateTime(2025, 05, 10), Duration = 1 }
            }
            };
            GanttDataSource Record5Child2 = new GanttDataSource()
            {
                TaskId = 17,
                TaskName = "Application deployment",
                StartDate = new DateTime(2025, 05, 11),
                Duration = 3,
                Progress = 0,
                Predecessor = "16FS",
                Resources = new List<ResourceModel>
            {
                new ResourceModel { ResourceId = 3, ResourceUnit = 70 }
            },
                ConstraintType = 2,
                ConstraintDate = new DateTime(2025, 05, 11),
                BaselineStartDate = new DateTime(2025, 05, 11),
                BaselineDuration = 3,
                Work = 24
            };
            Record5.SubTasks.Add(Record5Child1);
            Record5.SubTasks.Add(Record5Child2);

            // Record 6: Maintenance Phase
            GanttDataSource Record6 = new GanttDataSource()
            {
                TaskId = 18,
                TaskName = "Maintenance phase",
                StartDate = new DateTime(2025, 05, 14),
                EndDate = new DateTime(2025, 05, 24),
                ConstraintType = 0,
                IsManual = true,
                SubTasks = new List<GanttDataSource>()
            };
            GanttDataSource Record6Child1 = new GanttDataSource()
            {
                TaskId = 19,
                TaskName = "Bug fixes",
                StartDate = new DateTime(2025, 05, 14),
                Duration = 5,
                Progress = 0,
                Resources = new List<ResourceModel>
            {
                new ResourceModel { ResourceId = 4, ResourceUnit = 70 }
            },
                ConstraintType = 4,
                ConstraintDate = new DateTime(2025, 05, 14),
                BaselineStartDate = new DateTime(2025, 05, 14),
                BaselineDuration = 5,
                Work = 40,
                Segments = new List<GanttSegment>
            {
                new GanttSegment { StartDate = new DateTime(2025, 05, 14), Duration = 3 },
                new GanttSegment { StartDate = new DateTime(2025, 05, 17), Duration = 2 }
            }
            };
            GanttDataSource Record6Child2 = new GanttDataSource()
            {
                TaskId = 20,
                TaskName = "Performance optimization",
                StartDate = new DateTime(2025, 05, 19),
                Duration = 6,
                Progress = 0,
                Predecessor = "19FS",
                Resources = new List<ResourceModel>
            {
                new ResourceModel { ResourceId = 1, ResourceUnit = 70 }
            },
                ConstraintType = 2,
                ConstraintDate = new DateTime(2025, 05, 19),
                IsManual = true,
                Work = 48
            };
            Record6.SubTasks.Add(Record6Child1);
            Record6.SubTasks.Add(Record6Child2);

            // Record 7: Documentation
            GanttDataSource Record7 = new GanttDataSource()
            {
                TaskId = 21,
                TaskName = "Documentation",
                StartDate = new DateTime(2025, 05, 25),
                EndDate = new DateTime(2025, 06, 13),
                ConstraintType = 0,
                SubTasks = new List<GanttDataSource>()
            };
            GanttDataSource Record7Child1 = new GanttDataSource()
            {
                TaskId = 22,
                TaskName = "User manual",
                StartDate = new DateTime(2025, 05, 25),
                Duration = 10,
                Progress = 50,
                Resources = new List<ResourceModel>
            {
                new ResourceModel { ResourceId = 2, ResourceUnit = 70 }
            },
                ConstraintType = 4,
                ConstraintDate = new DateTime(2025, 05, 25),
                BaselineStartDate = new DateTime(2025, 05, 25),
                BaselineDuration = 10,
                Work = 80,
                Segments = new List<GanttSegment>
            {
                new GanttSegment { StartDate = new DateTime(2025, 05, 25), Duration = 5 },
                new GanttSegment { StartDate = new DateTime(2025, 05, 30), Duration = 5 }
            }
            };
            GanttDataSource Record7Child2 = new GanttDataSource()
            {
                TaskId = 23,
                TaskName = "Technical docs",
                StartDate = new DateTime(2025, 06, 04),
                Duration = 10,
                Progress = 30,
                Predecessor = "22FS",
                Resources = new List<ResourceModel>
            {
                new ResourceModel { ResourceId = 3, ResourceUnit = 70 }
            },
                ConstraintType = 2,
                ConstraintDate = new DateTime(2025, 06, 04),
                IsManual = true,
                Work = 80
            };
            Record7.SubTasks.Add(Record7Child1);
            Record7.SubTasks.Add(Record7Child2);

            // Record 8: Training
            GanttDataSource Record8 = new GanttDataSource()
            {
                TaskId = 24,
                TaskName = "Training",
                StartDate = new DateTime(2025, 06, 14),
                EndDate = new DateTime(2025, 06, 23),
                ConstraintType = 0,
                SubTasks = new List<GanttDataSource>()
            };
            GanttDataSource Record8Child1 = new GanttDataSource()
            {
                TaskId = 25,
                TaskName = "Training material preparation",
                StartDate = new DateTime(2025, 06, 14),
                Duration = 5,
                Progress = 0,
                Resources = new List<ResourceModel>
            {
                new ResourceModel { ResourceId = 4, ResourceUnit = 70 }
            },
                ConstraintType = 4,
                ConstraintDate = new DateTime(2025, 06, 14),
                IsManual = true,
                Work = 40,
                Segments = new List<GanttSegment>
            {
                new GanttSegment { StartDate = new DateTime(2025, 06, 14), Duration = 3 },
                new GanttSegment { StartDate = new DateTime(2025, 06, 17), Duration = 2 }
            }
            };
            GanttDataSource Record8Child2 = new GanttDataSource()
            {
                TaskId = 26,
                TaskName = "Conduct training",
                StartDate = new DateTime(2025, 06, 19),
                Duration = 5,
                Progress = 0,
                Predecessor = "25FS",
                Resources = new List<ResourceModel>
            {
                new ResourceModel { ResourceId = 5, ResourceUnit = 70 }
            },
                ConstraintType = 2,
                ConstraintDate = new DateTime(2025, 06, 19),
                BaselineStartDate = new DateTime(2025, 06, 19),
                BaselineDuration = 5,
                Work = 40
            };
            Record8.SubTasks.Add(Record8Child1);
            Record8.SubTasks.Add(Record8Child2);

            // Record 9: Review Phase
            GanttDataSource Record9 = new GanttDataSource()
            {
                TaskId = 27,
                TaskName = "Review phase",
                StartDate = new DateTime(2025, 06, 24),
                EndDate = new DateTime(2025, 06, 28),
                ConstraintType = 0,
                IsManual = true,
                SubTasks = new List<GanttDataSource>()
            };
            GanttDataSource Record9Child1 = new GanttDataSource()
            {
                TaskId = 28,
                TaskName = "Internal review",
                StartDate = new DateTime(2025, 06, 24),
                Duration = 2,
                Progress = 0,
                Resources = new List<ResourceModel>
            {
                new ResourceModel { ResourceId = 6, ResourceUnit = 70 },
                new ResourceModel { ResourceId = 7, ResourceUnit = 70 }
            },
                ConstraintType = 4,
                ConstraintDate = new DateTime(2025, 06, 24),
                BaselineStartDate = new DateTime(2025, 06, 24),
                BaselineDuration = 2,
                Work = 16,
                Segments = new List<GanttSegment>
            {
                new GanttSegment { StartDate = new DateTime(2025, 06, 24), Duration = 1 },
                new GanttSegment { StartDate = new DateTime(2025, 06, 25), Duration = 1 }
            }
            };
            GanttDataSource Record9Child2 = new GanttDataSource()
            {
                TaskId = 29,
                TaskName = "Client review",
                StartDate = new DateTime(2025, 06, 26),
                Duration = 3,
                Progress = 0,
                Predecessor = "28FS",
                Resources = new List<ResourceModel>
            {
                new ResourceModel { ResourceId = 8, ResourceUnit = 70 }
            },
                ConstraintType = 2,
                ConstraintDate = new DateTime(2025, 06, 26),
                BaselineStartDate = new DateTime(2025, 06, 26),
                BaselineDuration = 3,
                Work = 24
            };
            Record9.SubTasks.Add(Record9Child1);
            Record9.SubTasks.Add(Record9Child2);

            // Record 10: Project Closure
            GanttDataSource Record10 = new GanttDataSource()
            {
                TaskId = 30,
                TaskName = "Project closure",
                StartDate = new DateTime(2025, 06, 29),
                EndDate = new DateTime(2025, 07, 13),
                ConstraintType = 0,
                Work = 120,
                SubTasks = new List<GanttDataSource>()
            };
            GanttDataSource Record10Child1 = new GanttDataSource()
            {
                TaskId = 31,
                TaskName = "Final report",
                StartDate = new DateTime(2025, 06, 29),
                Duration = 10,
                Progress = 0,
                Resources = new List<ResourceModel>
            {
                new ResourceModel { ResourceId = 1, ResourceUnit = 70 }
            },
                ConstraintType = 4,
                ConstraintDate = new DateTime(2025, 06, 29),
                IsManual = true,
                Work = 80,
                Segments = new List<GanttSegment>
            {
                new GanttSegment { StartDate = new DateTime(2025, 06, 29), Duration = 5 },
                new GanttSegment { StartDate = new DateTime(2025, 07, 04), Duration = 5 }
            }
            };
            GanttDataSource Record10Child2 = new GanttDataSource()
            {
                TaskId = 32,
                TaskName = "Sign-off",
                StartDate = new DateTime(2025, 07, 09),
                Duration = 5,
                Progress = 0,
                Predecessor = "31FS",
                Resources = new List<ResourceModel>
            {
                new ResourceModel { ResourceId = 2, ResourceUnit = 70 },
                new ResourceModel { ResourceId = 3, ResourceUnit = 70 }
            },
                ConstraintType = 2,
                ConstraintDate = new DateTime(2025, 07, 09),
                BaselineStartDate = new DateTime(2025, 07, 09),
                BaselineDuration = 5,
                Work = 40
            };
            Record10.SubTasks.Add(Record10Child1);
            Record10.SubTasks.Add(Record10Child2);

            // Add all records to the collection
            GanttDataSourceCollection.Add(Record1);
            GanttDataSourceCollection.Add(Record2);
            GanttDataSourceCollection.Add(Record3);
            GanttDataSourceCollection.Add(Record4);
            GanttDataSourceCollection.Add(Record5);
            GanttDataSourceCollection.Add(Record6);
            GanttDataSourceCollection.Add(Record7);
            GanttDataSourceCollection.Add(Record8);
            GanttDataSourceCollection.Add(Record9);
            GanttDataSourceCollection.Add(Record10);

            return GanttDataSourceCollection;
        }
        public static List<DataResource> DataResources()
        {
            List<DataResource> ResourceCollection = new List<DataResource>
        {
          new DataResource { ResourceId = "1", ResourceName = "Martin Tamer", Unit = 100, Role = "UI/UX Designer" },
        new DataResource { ResourceId = "2", ResourceName = "Rose Fuller", Unit = 100, Role = "Business Analyst" },
        new DataResource { ResourceId = "3", ResourceName = "Margaret Buchanan", Unit = 100, Role = "Technical Lead" },
        new DataResource { ResourceId = "4", ResourceName = "Fuller King", Unit = 100, Role = "Frontend Developer" },
        new DataResource { ResourceId = "5", ResourceName = "Davolio Fuller", Unit = 100, Role = "Full-Stack Developer" },
        new DataResource { ResourceId = "6", ResourceName = "Van Jack", Unit = 100, Role = "Backend Developer" },
        new DataResource { ResourceId = "7", ResourceName = "Jack Davolio", Unit = 100, Role = "Quality Assurance Engineer" },
        new DataResource { ResourceId = "8", ResourceName = "Construction Supervisor", Unit = 100, Role = "Database Engineer" }
        };

            return ResourceCollection;
        }
         public static List<GanttDataSource> PDFData()
        {
            List<GanttDataSource> GanttDataSourceCollection = new List<GanttDataSource>();

            GanttDataSource Record1 = new GanttDataSource()
            {
                TaskId = 1,
                TaskName = "Project initiation",
                StartDate = new DateTime(2025, 04, 02),
                EndDate = new DateTime(2025, 04, 21),
                SubTasks = new List<GanttDataSource>(),
            };
            GanttDataSource Record1Child1 = new GanttDataSource()
            {
                TaskId = 2,
                TaskName = "Identify site location",
                StartDate = new DateTime(2025, 04, 02),
                Duration = 0,
                Progress = 30,
                ResourceId = new int[] { 1 },
                EmailId = "MartinTamer@gmail.com",
                resourcesImage = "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",
                Notes = "Measure the total property area alloted for construction"
            };
            GanttDataSource Record1Child2 = new GanttDataSource()
            {
                TaskId = 3,
                TaskName = "Perform soil test",
                StartDate = new DateTime(2025, 04, 02),
                Duration = 4,
                Predecessor = "2",
                Progress = 30,
                ResourceId = new int[] { 2 },
                EmailId = "RoseFuller@gmail.com",
                resourcesImage = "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",
                Notes = "Obtain an engineered soil test of lot where construction is planned.From an engineer or company specializing in soil testing"

            };
            GanttDataSource Record1Child3 = new GanttDataSource()
            {
                TaskId = 4,
                TaskName = "Soil test approval",
                StartDate = new DateTime(2025, 04, 02),
                Duration = 0,
                Progress = 30,
                Predecessor = "3"
            };
            Record1.SubTasks.Add(Record1Child1);
            Record1.SubTasks.Add(Record1Child2);
            Record1.SubTasks.Add(Record1Child3);

            GanttDataSource Record2 = new GanttDataSource()
            {
                TaskId = 5,
                TaskName = "Project estimation",
                StartDate = new DateTime(2025, 04, 02),
                EndDate = new DateTime(2025, 04, 21),
                SubTasks = new List<GanttDataSource>(),
            };
            GanttDataSource Record2Child1 = new GanttDataSource()
            {
                TaskId = 6,
                TaskName = "Develop floor plan for estimation",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 3,
                Progress = 30,
                Predecessor = "4",
                ResourceId = new int[] { 4 },
                EmailId = "FullerKing@gmail.com",
                resourcesImage = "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",
                Notes = "Develop floor plans and obtain a materials list for estimations"
            };
            GanttDataSource Record2Child2 = new GanttDataSource()
            {
                TaskId = 7,
                TaskName = "List materials",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 3,
                Predecessor = "6",
                Progress = 30,
                ResourceId = new int[] { 4 },
                EmailId = "FullerKing@gmail.com",
                resourcesImage = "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",
                Notes = ""
            };
            GanttDataSource Record2Child3 = new GanttDataSource()
            {
                TaskId = 8,
                TaskName = "Estimation approval",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 0,
                Predecessor = "7",
                ResourceId = new int[] { 2 },
                EmailId = "RoseFuller@gmail.com",
                resourcesImage = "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",
                Notes = ""
            };
            Record2.SubTasks.Add(Record2Child1);
            Record2.SubTasks.Add(Record2Child2);
            Record2.SubTasks.Add(Record2Child3);

            GanttDataSource Record3 = new GanttDataSource()
            {
                TaskId = 9,
                TaskName = "Sign contract",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 1,
                Predecessor = "8",
                Progress = 30,
                ResourceId = new int[] { 2 },
                EmailId = "RoseFuller@gmail.com",
                resourcesImage = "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",
                Notes = "If required obtain approval from HOA (homeowners association) or ARC (architectural review committee)"
            };

            GanttDataSource Record4 = new GanttDataSource()
            {
                TaskId = 10,
                TaskName = "Project approval and kick off",
                StartDate = new DateTime(2025, 04, 04),
                EndDate = new DateTime(2025, 04, 21),
                Duration = 0,
                Predecessor = "9",
            };

            GanttDataSource Record5 = new GanttDataSource()
            {
                TaskId = 11,
                TaskName = "Site work",
                StartDate = new DateTime(2025, 04, 04),
                EndDate = new DateTime(2025, 04, 21),
                SubTasks = new List<GanttDataSource>(),
            };
            GanttDataSource Record5Child1 = new GanttDataSource()
            {
                TaskId = 12,
                TaskName = "Clear the building site",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 2,
                Progress = 30,
                Predecessor = "9",
                ResourceId = new int[] { 1 },
                EmailId = "MartinTamer@gmail.com",
                resourcesImage = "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",
                Notes = "Clear the building site (demolition of existing home if necessary)"
            };
            GanttDataSource Record5Child2 = new GanttDataSource()
            {
                TaskId = 13,
                TaskName = "Install temporary power service",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 2,
                Predecessor = "12",
                ResourceId = new int[] { 1 },
                EmailId = "MartinTamer@gmail.com",
                resourcesImage = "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",
                Notes = ""
            };
            Record5.SubTasks.Add(Record5Child1);
            Record5.SubTasks.Add(Record5Child2);

            GanttDataSource Record6 = new GanttDataSource()
            {
                TaskId = 14,
                TaskName = "Foundation",
                StartDate = new DateTime(2025, 04, 04),
                EndDate = new DateTime(2025, 04, 21),
                SubTasks = new List<GanttDataSource>(),
            };
            GanttDataSource Record6Child1 = new GanttDataSource()
            {
                TaskId = 15,
                TaskName = "Excavate for foundations",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 3,
                Progress = 30,
                Predecessor = "13",
                ResourceId = new int[] { 8 },
                EmailId = "JackDavolio@gmail.com",
                resourcesImage = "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",
                Notes = "Excavate the foundation and dig footers (Scope of work is dependent of foundation designed by engineer)"
            };
            GanttDataSource Record6Child2 = new GanttDataSource()
            {
                TaskId = 16,
                TaskName = "Dig footer",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 2,
                Predecessor = "15FF",
                ResourceId = new int[] { 8 },
                Progress = 30,
                EmailId = "JackDavolio@gmail.com",
                resourcesImage = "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",
                Notes = ""
            };
            GanttDataSource Record6Child3 = new GanttDataSource()
            {
                TaskId = 17,
                TaskName = "Install plumbing grounds",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 4,
                Progress = 30,
                Predecessor = "15",
                ResourceId = new int[] { 6 },
                EmailId = "VanJack@gmail.com",
                resourcesImage = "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",
                Notes = ""
            };
            GanttDataSource Record6Child4 = new GanttDataSource()
            {
                TaskId = 18,
                TaskName = "Pour a foundation and footer with concrete",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 1,
                Predecessor = "17",
                Progress = 30,
                ResourceId = new int[] { 8 },
                EmailId = "JackDavolio@gmail.com",
                resourcesImage = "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",
                Notes = ""
            };
            GanttDataSource Record6Child5 = new GanttDataSource()
            {
                TaskId = 19,
                TaskName = "Cure basement walls",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 4,
                Progress = 30,
                Predecessor = "18",
                ResourceId = new int[] { 5 },
                EmailId = "DavolioFuller@gmail.com",
                resourcesImage = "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",
                Notes = ""
            };
            Record6.SubTasks.Add(Record6Child1);
            Record6.SubTasks.Add(Record6Child2);
            Record6.SubTasks.Add(Record6Child3);
            Record6.SubTasks.Add(Record6Child4);
            Record6.SubTasks.Add(Record6Child5);


            GanttDataSource Record7 = new GanttDataSource()
            {
                TaskId = 20,
                TaskName = "Framing",
                StartDate = new DateTime(2025, 04, 04),
                EndDate = new DateTime(2025, 04, 21),
                SubTasks = new List<GanttDataSource>(),
            };
            GanttDataSource Record7Child1 = new GanttDataSource()
            {
                TaskId = 21,
                TaskName = "Add load-bearing structure",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 3,
                Progress = 30,
                Predecessor = "19",
                ResourceId = new int[] { 4 },
                EmailId = "FullerKing@gmail.com",
                resourcesImage = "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",
                Notes = "Build the main load-bearing structure out of thick pieces of wood and possibly metal I-beams for large spans with few supports"
            };
            GanttDataSource Record7Child2 = new GanttDataSource()
            {
                TaskId = 22,
                TaskName = "Install floor joists",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 3,
                Predecessor = "21",
                Progress = 30,
                ResourceId = new int[] { 3 },
                EmailId = "DavolioFuller@gmail.com",
                resourcesImage = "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",
                Notes = "Add floor and ceiling joists and install subfloor panels"
            };
            GanttDataSource Record7Child3 = new GanttDataSource()
            {
                TaskId = 23,
                TaskName = "Add ceiling joists",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 3,
                Progress = 30,
                Predecessor = "22SS",
                ResourceId = new int[] { 5 },
                EmailId = "DavolioFuller@gmail.com",
                resourcesImage = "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",
                Notes = ""
            };
            GanttDataSource Record7Child4 = new GanttDataSource()
            {
                TaskId = 24,
                TaskName = "Install subfloor panels",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 3,
                Predecessor = "23",
                Progress = 30,
                ResourceId = new int[] { 8 },
                EmailId = "JackDavolio@gmail.com",
                resourcesImage = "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",
                Notes = ""
            };
            GanttDataSource Record7Child5 = new GanttDataSource()
            {
                TaskId = 25,
                TaskName = "Frame floor walls",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 3,
                Progress = 30,
                Predecessor = "24",
                ResourceId = new int[] { 1 },
                EmailId = "MartinTamer@gmail.com",
                resourcesImage = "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",
                Notes = ""
            };
            GanttDataSource Record7Child6 = new GanttDataSource()
            {
                TaskId = 26,
                TaskName = "Frame floor decking",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 3,
                Progress = 30,
                Predecessor = "25SS",
                ResourceId = new int[] { 4 },
                EmailId = "FullerKing@gmail.com",
                resourcesImage = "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",
                Notes = ""
            };
            Record7.SubTasks.Add(Record7Child1);
            Record7.SubTasks.Add(Record7Child2);
            Record7.SubTasks.Add(Record7Child3);
            Record7.SubTasks.Add(Record7Child4);
            Record7.SubTasks.Add(Record7Child5);
            Record7.SubTasks.Add(Record7Child6);



            GanttDataSourceCollection.Add(Record1);
            GanttDataSourceCollection.Add(Record2);
            GanttDataSourceCollection.Add(Record3);
            GanttDataSourceCollection.Add(Record4);
            GanttDataSourceCollection.Add(Record5);
            GanttDataSourceCollection.Add(Record6);
            GanttDataSourceCollection.Add(Record7);
            return GanttDataSourceCollection;
        }
        // public static List<GanttDataSource> RemoteData()
        // {
        //     List<GanttDataSource> GanttDataSourceCollection = new List<GanttDataSource>();

        //     GanttDataSource Record1 = new GanttDataSource()
        //     {
        //         TaskId = 1,
        //         TaskName = "Germination",
        //         StartDate = new DateTime(2024, 03, 01),
        //         SubTasks = new List<GanttDataSource>(),
        //     };
        //     GanttDataSource Record1Child1 = new GanttDataSource()
        //     {
        //         TaskId = 2,
        //         TaskName = "Dry seed (caryopsis)",
        //         StartDate = new DateTime(2024, 03, 01),
        //         Duration = 0,
        //     };
        //     GanttDataSource Record1Child2 = new GanttDataSource()
        //     {
        //         TaskId = 3,
        //         TaskName = "Seed imbibition complete",
        //         StartDate = new DateTime(2024, 03, 01),
        //         Duration = 3,
        //         Predecessor = "2"
        //     };
        //     GanttDataSource Record1Child3 = new GanttDataSource()
        //     {
        //         TaskId = 4,
        //         TaskName = "Radicle emerged from caryopsis",
        //         StartDate = new DateTime(2024, 03, 04),
        //         Duration = 2,
        //         Predecessor = "3"
        //     };
        //     GanttDataSource Record1Child4 = new GanttDataSource()
        //     {
        //         TaskId = 5,
        //         TaskName = "Coleoptile emerged from caryopsis",
        //         StartDate = new DateTime(2024, 03, 06),
        //         Duration = 2,
        //         Predecessor = "4"
        //     };
        //     GanttDataSource Record1Child5 = new GanttDataSource()
        //     {
        //         TaskId = 6,
        //         TaskName = "Emergence: coleoptile penetrates soil surface (cracking stage)",
        //         StartDate = new DateTime(2024, 03, 08),
        //         Duration = 2,
        //         Predecessor = "5"
        //     };
        //     Record1.SubTasks.Add(Record1Child1);
        //     Record1.SubTasks.Add(Record1Child2);
        //     Record1.SubTasks.Add(Record1Child3);
        //     Record1.SubTasks.Add(Record1Child4);
        //     Record1.SubTasks.Add(Record1Child5);


        //     GanttDataSource Record2 = new GanttDataSource()
        //     {
        //         TaskId = 7,
        //         TaskName = "Leaf development",
        //         StartDate = new DateTime(2024, 03, 10),
        //         SubTasks = new List<GanttDataSource>(),
        //     };
        //     GanttDataSource Record2Child1 = new GanttDataSource()
        //     {
        //         TaskId = 8,
        //         TaskName = "First leaf through coleoptile",
        //         StartDate = new DateTime(2024, 03, 10),
        //         Duration = 1,
        //         Predecessor = "6"
        //     };
        //     GanttDataSource Record2Child2 = new GanttDataSource()
        //     {
        //         TaskId = 9,
        //         TaskName = "First leaf unfolded",
        //         StartDate = new DateTime(2024, 03, 11),
        //         Duration = 1,
        //         Predecessor = "8"
        //     };
        //     GanttDataSource Record2Child3 = new GanttDataSource()
        //     {
        //         TaskId = 10,
        //         TaskName = "3 leaves unfolded",
        //         StartDate = new DateTime(2024, 03, 12),
        //         Duration = 2,
        //         Predecessor = "9"
        //     };
        //     GanttDataSource Record2Child4 = new GanttDataSource()
        //     {
        //         TaskId = 11,
        //         TaskName = "9 or more leaves unfolded",
        //         StartDate = new DateTime(2024, 03, 14),
        //         Duration = 5,
        //         Predecessor = "10"
        //     };
        //     Record2.SubTasks.Add(Record2Child1);
        //     Record2.SubTasks.Add(Record2Child2);
        //     Record2.SubTasks.Add(Record2Child3);
        //     Record2.SubTasks.Add(Record2Child4);

        //     GanttDataSource Record3 = new GanttDataSource()
        //     {
        //         TaskId = 12,
        //         TaskName = "Tillering",
        //         StartDate = new DateTime(2024, 03, 18),
        //         SubTasks = new List<GanttDataSource>(),
        //     };
        //     GanttDataSource Record3Child1 = new GanttDataSource()
        //     {
        //         TaskId = 13,
        //         TaskName = "Beginning of tillering: first tiller detectable",
        //         StartDate = new DateTime(2024, 03, 18),
        //         Duration = 0,
        //         Predecessor = "11"
        //     };
        //     GanttDataSource Record3Child2 = new GanttDataSource()
        //     {
        //         TaskId = 14,
        //         TaskName = "2 tillers detectable",
        //         StartDate = new DateTime(2024, 03, 19),
        //         Duration = 3,
        //         Predecessor = "13"
        //     };
        //     GanttDataSource Record3Child3 = new GanttDataSource()
        //     {
        //         TaskId = 15,
        //         TaskName = "3 tillers detectable",
        //         StartDate = new DateTime(2024, 03, 22),
        //         Duration = 3,
        //         Predecessor = "14"
        //     };
        //     GanttDataSource Record3Child4 = new GanttDataSource()
        //     {
        //         TaskId = 16,
        //         TaskName = "Maximum no. of tillers detectable",
        //         StartDate = new DateTime(2024, 03, 25),
        //         Duration = 6,
        //         Predecessor = "15"
        //     };
        //     GanttDataSource Record3Child5 = new GanttDataSource()
        //     {
        //         TaskId = 17,
        //         TaskName = "End of tillering",
        //         StartDate = new DateTime(2024, 03, 30),
        //         Duration = 0,
        //         Predecessor = "16"
        //     };
        //     Record3.SubTasks.Add(Record3Child1);
        //     Record3.SubTasks.Add(Record3Child2);
        //     Record3.SubTasks.Add(Record3Child3);
        //     Record3.SubTasks.Add(Record3Child4);
        //     Record3.SubTasks.Add(Record3Child5);

        //     GanttDataSource Record4 = new GanttDataSource()
        //     {
        //         TaskId = 18,
        //         TaskName = "Stem elongation",
        //         StartDate = new DateTime(2024, 03, 30),
        //         SubTasks = new List<GanttDataSource>(),
        //     };
        //     GanttDataSource Record4Child1 = new GanttDataSource()
        //     {
        //         TaskId = 19,
        //         TaskName = "Beginning of stem elongation: pseudostem and tillers erect, first internode begins to elongate, top of inflorescence at least 1 cm above tillering node",
        //         StartDate = new DateTime(2024, 03, 30),
        //         Duration = 0,
        //         Predecessor = "17"
        //     };
        //     GanttDataSource Record4Child2 = new GanttDataSource()
        //     {
        //         TaskId = 20,
        //         TaskName = "First node at least 1 cm above tillering node",
        //         StartDate = new DateTime(2024, 03, 31),
        //         Duration = 1,
        //         Predecessor = "19"
        //     };
        //     GanttDataSource Record4Child3 = new GanttDataSource()
        //     {
        //         TaskId = 21,
        //         TaskName = "Node 3 at least 2 cm above node 2",
        //         StartDate = new DateTime(2024, 04, 01),
        //         Duration = 2,
        //         Predecessor = "20"
        //     };
        //     GanttDataSource Record4Child4 = new GanttDataSource()
        //     {
        //         TaskId = 22,
        //         TaskName = "Flag leaf just visible, still rolled",
        //         StartDate = new DateTime(2024, 04, 03),
        //         Duration = 4,
        //         Predecessor = "21"
        //     };
        //     GanttDataSource Record4Child5 = new GanttDataSource()
        //     {
        //         TaskId = 23,
        //         TaskName = "Flag leaf stage: flag leaf fully unrolled, ligule just visible",
        //         StartDate = new DateTime(2024, 04, 07),
        //         Duration = 2,
        //         Predecessor = "22"
        //     };
        //     Record4.SubTasks.Add(Record4Child1);
        //     Record4.SubTasks.Add(Record4Child2);
        //     Record4.SubTasks.Add(Record4Child3);
        //     Record4.SubTasks.Add(Record4Child4);
        //     Record4.SubTasks.Add(Record4Child5);

        //     GanttDataSource Record5 = new GanttDataSource()
        //     {
        //         TaskId = 24,
        //         TaskName = "Booting",
        //         StartDate = new DateTime(2024, 04, 09),
        //         SubTasks = new List<GanttDataSource>(),
        //     };
        //     GanttDataSource Record5Child1 = new GanttDataSource()
        //     {
        //         TaskId = 25,
        //         TaskName = "Early boot stage: flag leaf sheath extending",
        //         StartDate = new DateTime(2024, 04, 09),
        //         Duration = 2,
        //         Predecessor = "23"
        //     };
        //     GanttDataSource Record5Child2 = new GanttDataSource()
        //     {
        //         TaskId = 26,
        //         TaskName = "Mid boot stage: flag leaf sheath just visibly swollen",
        //         StartDate = new DateTime(2024, 04, 11),
        //         Duration = 2,
        //         Predecessor = "25"
        //     };
        //     GanttDataSource Record5Child3 = new GanttDataSource()
        //     {
        //         TaskId = 27,
        //         TaskName = "Late boot stage: flag leaf sheath swollen",
        //         StartDate = new DateTime(2024, 04, 13),
        //         Duration = 2,
        //         Predecessor = "26"
        //     };
        //     GanttDataSource Record5Child4 = new GanttDataSource()
        //     {
        //         TaskId = 28,
        //         TaskName = "Flag leaf sheath opening",
        //         StartDate = new DateTime(2024, 04, 15),
        //         Duration = 2,
        //         Predecessor = "27"
        //     };
        //     GanttDataSource Record5Child5 = new GanttDataSource()
        //     {
        //         TaskId = 29,
        //         TaskName = "First awns visible (in awned forms only)",
        //         StartDate = new DateTime(2024, 04, 17),
        //         Duration = 2,
        //         Predecessor = "28"
        //     };
        //     Record5.SubTasks.Add(Record5Child1);
        //     Record5.SubTasks.Add(Record5Child2);
        //     Record5.SubTasks.Add(Record5Child3);
        //     Record5.SubTasks.Add(Record5Child4);
        //     Record5.SubTasks.Add(Record5Child5);


        //     GanttDataSource Record6 = new GanttDataSource()
        //     {
        //         TaskId = 30,
        //         TaskName = "Inflorescence emergence, heading",
        //         StartDate = new DateTime(2024, 04, 18),
        //         SubTasks = new List<GanttDataSource>(),
        //     };
        //     GanttDataSource Record6Child1 = new GanttDataSource()
        //     {
        //         TaskId = 31,
        //         TaskName = "Beginning of heading: tip of inflorescence emerged from sheath, first spikelet just visible",
        //         StartDate = new DateTime(2024, 04, 18),
        //         Duration = 0,
        //         Predecessor = "29"
        //     };
        //     GanttDataSource Record6Child2 = new GanttDataSource()
        //     {
        //         TaskId = 32,
        //         TaskName = "20% of inflorescence emerged",
        //         StartDate = new DateTime(2024, 04, 19),
        //         Duration = 3,
        //         Predecessor = "31"
        //     };
        //     GanttDataSource Record6Child3 = new GanttDataSource()
        //     {
        //         TaskId = 33,
        //         TaskName = "40% of inflorescence emerged",
        //         StartDate = new DateTime(2024, 04, 22),
        //         Duration = 2,
        //         Predecessor = "32"
        //     };
        //     GanttDataSource Record6Child4 = new GanttDataSource()
        //     {
        //         TaskId = 34,
        //         TaskName = "Middle of heading: half of inflorescence emerged",
        //         StartDate = new DateTime(2024, 04, 23),
        //         Duration = 0,
        //         Predecessor = "33"
        //     };
        //     GanttDataSource Record6Child5 = new GanttDataSource()
        //     {
        //         TaskId = 35,
        //         TaskName = "60% of inflorescence emerged",
        //         StartDate = new DateTime(2024, 04, 24),
        //         Duration = 2,
        //         Predecessor = "34"
        //     };
        //     GanttDataSource Record6Child6 = new GanttDataSource()
        //     {
        //         TaskId = 36,
        //         TaskName = "80% of inflorescence emerged",
        //         StartDate = new DateTime(2024, 04, 26),
        //         Duration = 3,
        //         Predecessor = "35"
        //     };
        //     GanttDataSource Record6Child7 = new GanttDataSource()
        //     {
        //         TaskId = 37,
        //         TaskName = "End of heading: inflorescence fully emerged",
        //         StartDate = new DateTime(2024, 04, 28),
        //         Duration = 0,
        //         Predecessor = "36"
        //     };
        //     Record6.SubTasks.Add(Record6Child1);
        //     Record6.SubTasks.Add(Record6Child2);
        //     Record6.SubTasks.Add(Record6Child3);
        //     Record6.SubTasks.Add(Record6Child4);
        //     Record6.SubTasks.Add(Record6Child5);
        //     Record6.SubTasks.Add(Record6Child6);
        //     Record6.SubTasks.Add(Record6Child7);

        //     GanttDataSource Record7 = new GanttDataSource()
        //     {
        //         TaskId = 38,
        //         TaskName = "Flowering, anthesis",
        //         StartDate = new DateTime(2024, 04, 28),
        //         SubTasks = new List<GanttDataSource>(),
        //     };
        //     GanttDataSource Record7Child1 = new GanttDataSource()
        //     {
        //         TaskId = 39,
        //         TaskName = "Beginning of flowering: first anthers visible",
        //         StartDate = new DateTime(2024, 04, 28),
        //         Duration = 0,
        //         Predecessor = "37"
        //     };
        //     GanttDataSource Record7Child2 = new GanttDataSource()
        //     {
        //         TaskId = 40,
        //         TaskName = "Full flowering: 50% of anthers mature",
        //         StartDate = new DateTime(2024, 04, 29),
        //         Duration = 5,
        //         Predecessor = "39"
        //     };
        //     GanttDataSource Record7Child3 = new GanttDataSource()
        //     {
        //         TaskId = 41,
        //         TaskName = "Spikelet have completed flowering",
        //         StartDate = new DateTime(2024, 05, 04),
        //         Duration = 5,
        //         Predecessor = "40"
        //     };
        //     GanttDataSource Record7Child4 = new GanttDataSource()
        //     {
        //         TaskId = 42,
        //         TaskName = "End of flowering",
        //         StartDate = new DateTime(2024, 05, 08),
        //         Duration = 0,
        //         Predecessor = "41"
        //     };
        //     Record7.SubTasks.Add(Record7Child1);
        //     Record7.SubTasks.Add(Record7Child2);
        //     Record7.SubTasks.Add(Record7Child3);
        //     Record7.SubTasks.Add(Record7Child4);

        //     GanttDataSource Record8 = new GanttDataSource()
        //     {
        //         TaskId = 43,
        //         TaskName = "Development of fruit",
        //         StartDate = new DateTime(2024, 05, 08),
        //         SubTasks = new List<GanttDataSource>(),
        //     };
        //     GanttDataSource Record8Child1 = new GanttDataSource()
        //     {
        //         TaskId = 44,
        //         TaskName = "Watery ripe: first grains have reached half their final size",
        //         StartDate = new DateTime(2024, 05, 08),
        //         Duration = 0,
        //         Predecessor = "42"
        //     };
        //     GanttDataSource Record8Child2 = new GanttDataSource()
        //     {
        //         TaskId = 45,
        //         TaskName = "Early milk",
        //         StartDate = new DateTime(2024, 05, 09),
        //         Duration = 3,
        //         Predecessor = "44"
        //     };
        //     GanttDataSource Record8Child3 = new GanttDataSource()
        //     {
        //         TaskId = 46,
        //         TaskName = "Medium milk: grain content milky, grains reached final size,still green",
        //         StartDate = new DateTime(2024, 05, 12),
        //         Duration = 3,
        //         Predecessor = "45"
        //     };
        //     GanttDataSource Record8Child4 = new GanttDataSource()
        //     {
        //         TaskId = 47,
        //         TaskName = "Late milk",
        //         StartDate = new DateTime(2024, 05, 15),
        //         Duration = 2,
        //         Predecessor = "46"
        //     };
        //     Record8.SubTasks.Add(Record8Child1);
        //     Record8.SubTasks.Add(Record8Child2);
        //     Record8.SubTasks.Add(Record8Child3);
        //     Record8.SubTasks.Add(Record8Child4);

        //     GanttDataSource Record9 = new GanttDataSource()
        //     {
        //         TaskId = 48,
        //         TaskName = "Ripening",
        //         StartDate = new DateTime(2024, 05, 17),
        //         SubTasks = new List<GanttDataSource>(),
        //     };
        //     GanttDataSource Record9Child1 = new GanttDataSource()
        //     {
        //         TaskId = 49,
        //         TaskName = "Early dough",
        //         StartDate = new DateTime(2024, 05, 17),
        //         Duration = 6,
        //         Predecessor = "47"
        //     };
        //     GanttDataSource Record9Child2 = new GanttDataSource()
        //     {
        //         TaskId = 50,
        //         TaskName = "Soft dough: grain content soft but dry. Fingernail impression not held",
        //         StartDate = new DateTime(2024, 05, 23),
        //         Duration = 2,
        //         Predecessor = "49"
        //     };
        //     GanttDataSource Record9Child3 = new GanttDataSource()
        //     {
        //         TaskId = 51,
        //         TaskName = "Hard dough: grain content solid. Fingernail impression held",
        //         StartDate = new DateTime(2024, 05, 25),
        //         Duration = 2,
        //         Predecessor = "50"
        //     };
        //     GanttDataSource Record9Child4 = new GanttDataSource()
        //     {
        //         TaskId = 52,
        //         TaskName = "Fully ripe: grain hard, difficult to divide with thumbnail",
        //         StartDate = new DateTime(2024, 05, 27),
        //         Duration = 2,
        //         Predecessor = "51"
        //     };
        //     Record9.SubTasks.Add(Record9Child1);
        //     Record9.SubTasks.Add(Record9Child2);
        //     Record9.SubTasks.Add(Record9Child3);
        //     Record9.SubTasks.Add(Record9Child4);
        //     GanttDataSource Record10 = new GanttDataSource()
        //     {
        //         TaskId = 53,
        //         TaskName = "Senescence",
        //         StartDate = new DateTime(2024, 05, 29),
        //         SubTasks = new List<GanttDataSource>(),
        //     };
        //     GanttDataSource Record10Child1 = new GanttDataSource()
        //     {
        //         TaskId = 54,
        //         TaskName = "Over-ripe: grain very hard, cannot be dented by thumbnail",
        //         StartDate = new DateTime(2024, 05, 29),
        //         Duration = 3,
        //         Predecessor = "52"
        //     };
        //     GanttDataSource Record10Child2 = new GanttDataSource()
        //     {
        //         TaskId = 55,
        //         TaskName = "Grains loosening in day-time",
        //         StartDate = new DateTime(2024, 06, 01),
        //         Duration = 1,
        //         Predecessor = "54"
        //     };
        //     GanttDataSource Record10Child3 = new GanttDataSource()
        //     {
        //         TaskId = 56,
        //         TaskName = "Plant dead and collapsing",
        //         StartDate = new DateTime(2024, 06, 02),
        //         Duration = 4,
        //         Predecessor = "55"
        //     };
        //     GanttDataSource Record10Child4 = new GanttDataSource()
        //     {
        //         TaskId = 57,
        //         TaskName = "Harvested product",
        //         StartDate = new DateTime(2024, 06, 06),
        //         Duration = 2,
        //         Predecessor = "56"
        //     };
        //     Record10.SubTasks.Add(Record10Child1);
        //     Record10.SubTasks.Add(Record10Child2);
        //     Record10.SubTasks.Add(Record10Child3);
        //     Record10.SubTasks.Add(Record10Child4);

        //     GanttDataSourceCollection.Add(Record1);
        //     GanttDataSourceCollection.Add(Record2);
        //     GanttDataSourceCollection.Add(Record3);
        //     GanttDataSourceCollection.Add(Record4);
        //     GanttDataSourceCollection.Add(Record5);
        //     GanttDataSourceCollection.Add(Record6);
        //     GanttDataSourceCollection.Add(Record7);
        //     GanttDataSourceCollection.Add(Record8);
        //     GanttDataSourceCollection.Add(Record9);
        //     GanttDataSourceCollection.Add(Record10);
        //     //GanttDataSourceCollection.Add(Record11);
        //     return GanttDataSourceCollection;
        // }
        public static List<GanttResources> TimelineResources()
        {
            List<GanttResources> GanttResourcesCollection = new List<GanttResources>();

            GanttResources Record1 = new GanttResources()
            {
                ResourceId = 1,
                ResourceName = "Project Manager"
            };
            GanttResources Record2 = new GanttResources()
            {
                ResourceId = 2,
                ResourceName = "Software Analyst"
            };
            GanttResources Record3 = new GanttResources()
            {
                ResourceId = 3,
                ResourceName = "Developer"
            };
            GanttResources Record4 = new GanttResources()
            {
                ResourceId = 4,
                ResourceName = "Testing Engineer"
            };
            GanttResourcesCollection.Add(Record1);
            GanttResourcesCollection.Add(Record2);
            GanttResourcesCollection.Add(Record3);
            GanttResourcesCollection.Add(Record4);
            return GanttResourcesCollection;
        }
        public static List<GanttDataSource> TimelineData()
        {
            List<GanttDataSource> GanttDataSourceCollection = new List<GanttDataSource>();

            GanttDataSource Record1 = new GanttDataSource()
            {
                TaskId = 1,
                TaskName = "Project schedule",
                StartDate = new DateTime(2025, 02, 08),
                EndDate = new DateTime(2025, 03, 15),
                SubTasks = new List<GanttDataSource>(),
            };
            GanttDataSource Record1Child1 = new GanttDataSource()
            {
                TaskId = 2,
                TaskName = "Planning",
                StartDate = new DateTime(2025, 02, 08),
                EndDate = new DateTime(2025, 02, 12),
                SubTasks = new List<GanttDataSource>(),
            };
            GanttDataSource Record2Child1 = new GanttDataSource()
            {
                TaskId = 3,
                TaskName = "Plan timeline",
                StartDate = new DateTime(2025, 02, 08),
                EndDate = new DateTime(2025, 02, 12),
                Duration = 5,
                Progress = 100,
                ResourceId = new int[] { 1 }
            };
            GanttDataSource Record2Child2 = new GanttDataSource()
            {
                TaskId = 4,
                TaskName = "Plan budget",
                StartDate = new DateTime(2025, 02, 08),
                EndDate = new DateTime(2025, 02, 12),
                Duration = 5,
                Progress = 100,
                ResourceId = new int[] { 1 }
            };
            GanttDataSource Record2Child3 = new GanttDataSource()
            {
                TaskId = 5,
                TaskName = "Allocate resources",
                StartDate = new DateTime(2025, 02, 08),
                EndDate = new DateTime(2025, 02, 12),
                Duration = 5,
                Progress = 100,
                ResourceId = new int[] { 1 }
            };
            GanttDataSource Record2Child4 = new GanttDataSource()
            {
                TaskId = 6,
                TaskName = "Planning complete",
                StartDate = new DateTime(2025, 02, 10),
                EndDate = new DateTime(2025, 02, 10),
                Duration = 0,
                Progress = 100,
                Predecessor = "3, 4, 5"
            };

            Record1Child1.SubTasks.Add(Record2Child1);
            Record1Child1.SubTasks.Add(Record2Child2);
            Record1Child1.SubTasks.Add(Record2Child3);
            Record1Child1.SubTasks.Add(Record2Child4);

            GanttDataSource Record1Child2 = new GanttDataSource()
            {
                TaskId = 7,
                TaskName = "Design",
                StartDate = new DateTime(2025, 02, 15),
                EndDate = new DateTime(2025, 02, 19),
                SubTasks = new List<GanttDataSource>(),
            };
            GanttDataSource Record7Child1 = new GanttDataSource()
            {
                TaskId = 8,
                TaskName = "Software specification",
                StartDate = new DateTime(2025, 02, 15),
                EndDate = new DateTime(2025, 02, 17),
                Duration = 3,
                Progress = 60,
                Predecessor = "6",
                ResourceId = new int[] { 2 }
            };
            GanttDataSource Record7Child2 = new GanttDataSource()
            {
                TaskId = 9,
                TaskName = "Develop prototype",
                StartDate = new DateTime(2025, 02, 15),
                EndDate = new DateTime(2025, 02, 17),
                Duration = 3,
                Progress = 100,
                Predecessor = "6",
                ResourceId = new int[] { 3 }
            };
            GanttDataSource Record7Child3 = new GanttDataSource()
            {
                TaskId = 10,
                TaskName = "Get approval from customer",
                StartDate = new DateTime(2025, 02, 18),
                EndDate = new DateTime(2025, 02, 19),
                Duration = 2,
                Progress = 100,
                Predecessor = "9",
                ResourceId = new int[] { 1 }
            };
            GanttDataSource Record7Child4 = new GanttDataSource()
            {
                TaskId = 11,
                TaskName = "Design complete",
                StartDate = new DateTime(2025, 02, 17),
                EndDate = new DateTime(2025, 02, 17),
                Duration = 0,
                Predecessor = "10"
            };
            Record1Child2.SubTasks.Add(Record7Child1);
            Record1Child2.SubTasks.Add(Record7Child2);
            Record1Child2.SubTasks.Add(Record7Child3);
            Record1Child2.SubTasks.Add(Record7Child4);

            GanttDataSource Record1Child3 = new GanttDataSource()
            {
                TaskId = 12,
                TaskName = "Implementation phase",
                StartDate = new DateTime(2025, 02, 25),
                EndDate = new DateTime(2025, 03, 05),
                SubTasks = new List<GanttDataSource>(),
            };

            GanttDataSource Record12Child1 = new GanttDataSource()
            {
                TaskId = 13,
                TaskName = "Phase 1",
                StartDate = new DateTime(2025, 02, 25),
                EndDate = new DateTime(2025, 03, 07),
                SubTasks = new List<GanttDataSource>(),
            };

            GanttDataSource Record13Child1 = new GanttDataSource()
            {
                TaskId = 14,
                TaskName = "Implementation module 1",
                StartDate = new DateTime(2025, 02, 25),
                EndDate = new DateTime(2025, 03, 07),
                SubTasks = new List<GanttDataSource>(),
            };
            Record12Child1.SubTasks.Add(Record13Child1);
            GanttDataSource Record14Child1 = new GanttDataSource()
            {
                TaskId = 15,
                TaskName = "Development task 1",
                StartDate = new DateTime(2025, 02, 22),
                EndDate = new DateTime(2025, 02, 24),
                Duration = 3,
                Progress = 50,
                Predecessor = "11",
                ResourceId = new int[] { 3 }
            };
            GanttDataSource Record14Child6 = new GanttDataSource()
            {
                TaskId = 16,
                TaskName = "Development task 2",
                StartDate = new DateTime(2025, 02, 22),
                EndDate = new DateTime(2025, 02, 24),
                Duration = 3,
                Progress = 50,
                Predecessor = "11",
                ResourceId = new int[] { 3 }
            };
            GanttDataSource Record14Child2 = new GanttDataSource()
            {
                TaskId = 17,
                TaskName = "Testing",
                StartDate = new DateTime(2025, 02, 25),
                EndDate = new DateTime(2025, 02, 26),
                Duration = 2,
                Progress = 0,
                Predecessor = "15, 16",
                ResourceId = new int[] { 4 }
            };
            GanttDataSource Record14Child3 = new GanttDataSource()
            {
                TaskId = 18,
                TaskName = "Bug fix",
                StartDate = new DateTime(2025, 03, 01),
                EndDate = new DateTime(2025, 03, 02),
                Duration = 2,
                Progress = 0,
                Predecessor = "17",
                ResourceId = new int[] { 3 }
            };
            GanttDataSource Record14Child4 = new GanttDataSource()
            {
                TaskId = 19,
                TaskName = "Customer review meeting",
                StartDate = new DateTime(2025, 03, 03),
                EndDate = new DateTime(2025, 03, 07),
                Duration = 2,
                Progress = 0,
                Predecessor = "18",
                ResourceId = new int[] { 1 }
            };
            GanttDataSource Record14Child5 = new GanttDataSource()
            {
                TaskId = 20,
                TaskName = "Phase 1 complete",
                StartDate = new DateTime(2025, 03, 05),
                EndDate = new DateTime(2025, 03, 05),
                Duration = 0,
                Predecessor = "19"
            };
            Record13Child1.SubTasks.Add(Record14Child1);
            Record13Child1.SubTasks.Add(Record14Child2);
            Record13Child1.SubTasks.Add(Record14Child3);
            Record13Child1.SubTasks.Add(Record14Child4);
            Record13Child1.SubTasks.Add(Record14Child5);

            GanttDataSource Record12Child2 = new GanttDataSource()
            {
                TaskId = 21,
                TaskName = "Phase 2",
                StartDate = new DateTime(2025, 02, 25),
                EndDate = new DateTime(2025, 03, 05),
                SubTasks = new List<GanttDataSource>(),
            };
            GanttDataSource Record21 = new GanttDataSource()
            {
                TaskId = 22,
                TaskName = "Implementation module 2",
                StartDate = new DateTime(2025, 02, 25),
                EndDate = new DateTime(2025, 03, 05),
                SubTasks = new List<GanttDataSource>(),
            };
            Record12Child2.SubTasks.Add(Record21);

            GanttDataSource Record22 = new GanttDataSource()
            {
                TaskId = 23,
                TaskName = "Development task 1",
                StartDate = new DateTime(2025, 02, 22),
                EndDate = new DateTime(2025, 02, 25),
                Duration = 4,
                Progress = 50,
                ResourceId = new int[] { 3 }
            };
            GanttDataSource Record22Child1 = new GanttDataSource()
            {
                TaskId = 24,
                TaskName = "Development task 2",
                StartDate = new DateTime(2025, 02, 22),
                EndDate = new DateTime(2025, 02, 25),
                Duration = 4,
                Progress = 50,
                ResourceId = new int[] { 3 }
            };
            GanttDataSource Record22Child2 = new GanttDataSource()
            {
                TaskId = 25,
                TaskName = "Testing",
                StartDate = new DateTime(2025, 02, 26),
                EndDate = new DateTime(2025, 03, 01),
                Duration = 2,
                Progress = 0,
                Predecessor = "23, 24",
                ResourceId = new int[] { 4 }
            };
            GanttDataSource Record22Child3 = new GanttDataSource()
            {
                TaskId = 26,
                TaskName = "Bug fix",
                StartDate = new DateTime(2025, 03, 02),
                EndDate = new DateTime(2025, 03, 03),
                Duration = 2,
                Progress = 0,
                Predecessor = "25",
                ResourceId = new int[] { 4 }
            };
            GanttDataSource Record22Child4 = new GanttDataSource()
            {
                TaskId = 27,
                TaskName = "Customer review meeting",
                StartDate = new DateTime(2025, 03, 07),
                EndDate = new DateTime(2025, 03, 09),
                Duration = 2,
                Progress = 0,
                Predecessor = "26",
                ResourceId = new int[] { 1 }
            };
            GanttDataSource Record22Child5 = new GanttDataSource()
            {
                TaskId = 28,
                TaskName = "Phase 2 complete",
                StartDate = new DateTime(2025, 03, 03),
                EndDate = new DateTime(2025, 03, 03),
                Duration = 0,
                Predecessor = "27"
            };
            Record21.SubTasks.Add(Record22Child1);
            Record21.SubTasks.Add(Record22Child2);
            Record21.SubTasks.Add(Record22Child3);
            Record21.SubTasks.Add(Record22Child4);
            Record21.SubTasks.Add(Record22Child5);

            GanttDataSource Record12Child3 = new GanttDataSource()
            {
                TaskId = 29,
                TaskName = "Phase 3",
                StartDate = new DateTime(2025, 02, 25),
                EndDate = new DateTime(2025, 03, 07),
                SubTasks = new List<GanttDataSource>(),
            };
            Record1Child3.SubTasks.Add(Record12Child1);
            Record1Child3.SubTasks.Add(Record12Child2);
            Record1Child3.SubTasks.Add(Record12Child3);

            GanttDataSource Record30 = new GanttDataSource()
            {
                TaskId = 30,
                TaskName = "Implementation module 3",
                StartDate = new DateTime(2025, 02, 25),
                EndDate = new DateTime(2025, 03, 07),
                SubTasks = new List<GanttDataSource>(),
            };
            GanttDataSource Record30Child1 = new GanttDataSource()
            {
                TaskId = 31,
                TaskName = "Development task 1",
                StartDate = new DateTime(2025, 02, 22),
                EndDate = new DateTime(2025, 02, 24),
                Duration = 3,
                Progress = 50,
                ResourceId = new int[] { 3 }
            };
            GanttDataSource Record30Child2 = new GanttDataSource()
            {
                TaskId = 32,
                TaskName = "Development task 2",
                StartDate = new DateTime(2025, 02, 22),
                EndDate = new DateTime(2025, 02, 24),
                Duration = 3,
                Progress = 50,
                ResourceId = new int[] { 3 }
            };
            GanttDataSource Record30Child3 = new GanttDataSource()
            {
                TaskId = 33,
                TaskName = "Testing",
                StartDate = new DateTime(2025, 02, 25),
                EndDate = new DateTime(2025, 02, 26),
                Duration = 2,
                Progress = 0,
                Predecessor = "31, 32",
                ResourceId = new int[] { 4 }
            };
            GanttDataSource Record30Child4 = new GanttDataSource()
            {
                TaskId = 34,
                TaskName = "Bug fix",
                StartDate = new DateTime(2025, 03, 01),
                EndDate = new DateTime(2025, 03, 05),
                Duration = 2,
                Progress = 0,
                Predecessor = "33",
                ResourceId = new int[] { 3 }
            };
            GanttDataSource Record30Child5 = new GanttDataSource()
            {
                TaskId = 35,
                TaskName = "Customer review meeting",
                StartDate = new DateTime(2025, 03, 03),
                EndDate = new DateTime(2025, 03, 04),
                Duration = 2,
                Progress = 0,
                Predecessor = "34",
                ResourceId = new int[] { 1 }
            };
            GanttDataSource Record30Child6 = new GanttDataSource()
            {
                TaskId = 36,
                TaskName = "Phase 3 complete",
                StartDate = new DateTime(2025, 03, 02),
                EndDate = new DateTime(2025, 03, 02),
                Duration = 0,
                Predecessor = "35"
            };

            Record30.SubTasks.Add(Record30Child1);
            Record30.SubTasks.Add(Record30Child2);
            Record30.SubTasks.Add(Record30Child3);
            Record30.SubTasks.Add(Record30Child4);
            Record30.SubTasks.Add(Record30Child5);
            Record30.SubTasks.Add(Record30Child6);

            GanttDataSource Record1Child4 = new GanttDataSource()
            {
                TaskId = 37,
                TaskName = "Integration",
                StartDate = new DateTime(2025, 03, 08),
                EndDate = new DateTime(2025, 03, 10),
                Duration = 3,
                Progress = 0,
                Predecessor = "20, 28, 36",
                ResourceId = new int[] { 3 }
            };
            GanttDataSource Record1Child5 = new GanttDataSource()
            {
                TaskId = 38,
                TaskName = "Final testing",
                StartDate = new DateTime(2025, 03, 11),
                EndDate = new DateTime(2025, 03, 12),
                Duration = 2,
                Progress = 0,
                Predecessor = "37",
                ResourceId = new int[] { 4 }
            };
            GanttDataSource Record1Child6 = new GanttDataSource()
            {
                TaskId = 39,
                TaskName = "Final delivery",
                StartDate = new DateTime(2025, 03, 10),
                EndDate = new DateTime(2025, 03, 10),
                Duration = 0,
                Predecessor = "38",
            };
            Record1.SubTasks.Add(Record1Child1);
            Record1.SubTasks.Add(Record1Child2);
            Record1.SubTasks.Add(Record1Child3);
            GanttDataSourceCollection.Add(Record1);
            GanttDataSourceCollection.Add(Record13Child1);
            GanttDataSourceCollection.Add(Record1Child4);
            GanttDataSourceCollection.Add(Record1Child5);
            GanttDataSourceCollection.Add(Record1Child6);
            return GanttDataSourceCollection;
        }
        public static List<GanttDataSource> BaselineData()
        {
            List<GanttDataSource> GanttDataSourceCollection = new List<GanttDataSource>();

            GanttDataSource Record1 = new GanttDataSource()
            {
                TaskId = 1,
                TaskName = "Planning phase"
            };

            GanttDataSource Record2 = new GanttDataSource()
            {
                TaskId = 2,
                TaskName = "Initiate phase",
                StartDate = new DateTime(2025, 7, 4),
                EndDate = new DateTime(2025, 7, 4),
                Duration = 0,
                BaselineStartDate = new DateTime(2025, 7, 4),
                BaselineEndDate = new DateTime(2025, 7, 4),
                BaselineDuration = 0,
                ParentID = 1
            };

            GanttDataSource Record3 = new GanttDataSource()
            {
                TaskId = 3,
                TaskName = "Create jobcard",
                StartDate = new DateTime(2025, 7, 5),
                EndDate = new DateTime(2025, 7, 5),
                Duration = 1,
                BaselineStartDate = new DateTime(2025, 7, 4),
                BaselineEndDate = new DateTime(2025, 7, 4),
                BaselineDuration = 1,
                ParentID = 1,
                Predecessor = "2FS",
                Progress = 100
            };

            GanttDataSource Record4 = new GanttDataSource()
            {
                TaskId = 4,
                TaskName = "Allot mechanic",
                StartDate = new DateTime(2025, 7, 6),
                EndDate = new DateTime(2025, 7, 8),
                Duration = 3,
                BaselineStartDate = new DateTime(2025, 7, 4),
                BaselineEndDate = new DateTime(2025, 7, 6),
                BaselineDuration = 3,
                ParentID = 1,
                Predecessor = "3FS",
                Progress = 80
            };

            GanttDataSource Record5 = new GanttDataSource()
            {
                TaskId = 5,
                TaskName = "Inspect belt",
                StartDate = new DateTime(2025, 7, 9),
                EndDate = new DateTime(2025, 7, 11),
                Duration = 3,
                BaselineStartDate = new DateTime(2025, 7, 9),
                BaselineEndDate = new DateTime(2025, 7, 11),
                BaselineDuration = 3,
                ParentID = 1,
                Predecessor = "4FS",
                Progress = 50
            };

            GanttDataSource Record6 = new GanttDataSource()
            {
                TaskId = 6,
                TaskName = "Check battery",
                StartDate = new DateTime(2025, 7, 9),
                EndDate = new DateTime(2025, 7, 10),
                Duration = 2,
                BaselineStartDate = new DateTime(2025, 7, 7),
                BaselineEndDate = new DateTime(2025, 7, 8),
                BaselineDuration = 2,
                ParentID = 1,
                Predecessor = "4FS",
                Progress = 55
            };

            GanttDataSource Record7 = new GanttDataSource()
            {
                TaskId = 7,
                TaskName = "Test alternator",
                StartDate = new DateTime(2025, 7, 12),
                EndDate = new DateTime(2025, 7, 14),
                Duration = 3,
                BaselineStartDate = new DateTime(2025, 7, 11),
                BaselineEndDate = new DateTime(2025, 7, 13),
                BaselineDuration = 3,
                ParentID = 1,
                Predecessor = "5FS,6FS",
                Progress = 40
            };

            GanttDataSource Record8 = new GanttDataSource()
            {
                TaskId = 8,
                TaskName = "Inspect cooling",
                StartDate = new DateTime(2025, 7, 15),
                EndDate = new DateTime(2025, 7, 17),
                Duration = 3,
                BaselineStartDate = new DateTime(2025, 7, 12),
                BaselineEndDate = new DateTime(2025, 7, 14),
                BaselineDuration = 3,
                ParentID = 1,
                Predecessor = "7FS",
                Progress = 30
            };

            GanttDataSource Record9 = new GanttDataSource()
            {
                TaskId = 9,
                TaskName = "Phase end",
                StartDate = new DateTime(2025, 7, 20),
                EndDate = new DateTime(2025, 7, 20),
                Duration = 0,
                BaselineStartDate = new DateTime(2025, 7, 14),
                BaselineEndDate = new DateTime(2025, 7, 14),
                BaselineDuration = 0,
                ParentID = 1,
                Predecessor = "8FS"
            };

            GanttDataSource Record10 = new GanttDataSource()
            {
                TaskId = 10,
                TaskName = "Execution phase"
            };

            GanttDataSource Record11 = new GanttDataSource()
            {
                TaskId = 11,
                TaskName = "Initiate phase",
                StartDate = new DateTime(2025, 7, 21),
                EndDate = new DateTime(2025, 7, 21),
                Duration = 0,
                BaselineStartDate = new DateTime(2025, 7, 17),
                BaselineEndDate = new DateTime(2025, 7, 17),
                BaselineDuration = 0,
                ParentID = 10,
                Predecessor = "9FS"
            };

            GanttDataSource Record12 = new GanttDataSource()
            {
                TaskId = 12,
                TaskName = "Change oil",
                StartDate = new DateTime(2025, 7, 22),
                EndDate = new DateTime(2025, 7, 22),
                Duration = 1,
                BaselineStartDate = new DateTime(2025, 7, 16),
                BaselineEndDate = new DateTime(2025, 7, 16),
                BaselineDuration = 1,
                ParentID = 10,
                Predecessor = "11FS",
                Progress = 20
            };

            GanttDataSource Record13 = new GanttDataSource()
            {
                TaskId = 13,
                TaskName = "Replace oilfilter",
                StartDate = new DateTime(2025, 7, 23),
                EndDate = new DateTime(2025, 7, 25),
                Duration = 3,
                BaselineStartDate = new DateTime(2025, 7, 18),
                BaselineEndDate = new DateTime(2025, 7, 20),
                BaselineDuration = 3,
                ParentID = 10,
                Predecessor = "12FS",
                Progress = 15
            };

            GanttDataSource Record14 = new GanttDataSource()
            {
                TaskId = 14,
                TaskName = "Replace airfilter",
                StartDate = new DateTime(2025, 7, 23),
                EndDate = new DateTime(2025, 7, 25),
                Duration = 3,
                BaselineStartDate = new DateTime(2025, 7, 16),
                BaselineEndDate = new DateTime(2025, 7, 18),
                BaselineDuration = 3,
                ParentID = 10,
                Predecessor = "12FS",
                Progress = 15
            };

            GanttDataSource Record15 = new GanttDataSource()
            {
                TaskId = 15,
                TaskName = "Replace fuelfilter",
                StartDate = new DateTime(2025, 7, 26),
                EndDate = new DateTime(2025, 7, 27),
                Duration = 2,
                BaselineStartDate = new DateTime(2025, 7, 21),
                BaselineEndDate = new DateTime(2025, 7, 22),
                BaselineDuration = 2,
                ParentID = 10,
                Predecessor = "13FS,14FS",
                Progress = 10
            };

            GanttDataSource Record16 = new GanttDataSource()
            {
                TaskId = 16,
                TaskName = "Replace cabinfilter",
                StartDate = new DateTime(2025, 7, 26),
                EndDate = new DateTime(2025, 7, 27),
                Duration = 2,
                BaselineStartDate = new DateTime(2025, 7, 19),
                BaselineEndDate = new DateTime(2025, 7, 20),
                BaselineDuration = 2,
                ParentID = 10,
                Predecessor = "13FS,14FS",
                Progress = 10
            };

            GanttDataSource Record17 = new GanttDataSource()
            {
                TaskId = 17,
                TaskName = "Replace sparkplugs",
                StartDate = new DateTime(2025, 7, 28),
                EndDate = new DateTime(2025, 7, 29),
                Duration = 2,
                BaselineStartDate = new DateTime(2025, 7, 23),
                BaselineEndDate = new DateTime(2025, 7, 24),
                BaselineDuration = 2,
                ParentID = 10,
                Predecessor = "15FS,16FS",
                Progress = 5
            };

            GanttDataSource Record18 = new GanttDataSource()
            {
                TaskId = 18,
                TaskName = "Phase end",
                StartDate = new DateTime(2025, 7, 30),
                EndDate = new DateTime(2025, 7, 30),
                Duration = 0,
                BaselineStartDate = new DateTime(2025, 7, 23),
                BaselineEndDate = new DateTime(2025, 7, 23),
                BaselineDuration = 0,
                ParentID = 10,
                Predecessor = "17FS"
            };

            GanttDataSource Record19 = new GanttDataSource()
            {
                TaskId = 19,
                TaskName = "Launch phase"
            };

            GanttDataSource Record20 = new GanttDataSource()
            {
                TaskId = 20,
                TaskName = "Initiate phase",
                StartDate = new DateTime(2025, 7, 31),
                EndDate = new DateTime(2025, 7, 31),
                Duration = 0,
                BaselineStartDate = new DateTime(2025, 7, 24),
                BaselineEndDate = new DateTime(2025, 7, 24),
                BaselineDuration = 0,
                ParentID = 19,
                Predecessor = "18FS"
            };

            GanttDataSource Record21 = new GanttDataSource()
            {
                TaskId = 21,
                TaskName = "Refill fluids",
                StartDate = new DateTime(2025, 8, 1),
                EndDate = new DateTime(2025, 8, 2),
                Duration = 2,
                BaselineStartDate = new DateTime(2025, 7, 25),
                BaselineEndDate = new DateTime(2025, 7, 26),
                BaselineDuration = 2,
                ParentID = 19,
                Predecessor = "20FS",
                Progress = 10
            };

            GanttDataSource Record22 = new GanttDataSource()
            {
                TaskId = 22,
                TaskName = "Check brakes",
                StartDate = new DateTime(2025, 8, 3),
                EndDate = new DateTime(2025, 8, 4),
                Duration = 2,
                BaselineStartDate = new DateTime(2025, 7, 25),
                BaselineEndDate = new DateTime(2025, 7, 26),
                BaselineDuration = 2,
                ParentID = 19,
                Predecessor = "21FS",
                Progress = 5
            };

            GanttDataSource Record23 = new GanttDataSource()
            {
                TaskId = 23,
                TaskName = "Refill steering",
                StartDate = new DateTime(2025, 8, 5),
                EndDate = new DateTime(2025, 8, 6),
                Duration = 2,
                BaselineStartDate = new DateTime(2025, 7, 28),
                BaselineEndDate = new DateTime(2025, 7, 29),
                BaselineDuration = 2,
                ParentID = 19,
                Predecessor = "22FS",
                Progress = 5
            };

            GanttDataSource Record24 = new GanttDataSource()
            {
                TaskId = 24,
                TaskName = "Refill transmission",
                StartDate = new DateTime(2025, 8, 5),
                EndDate = new DateTime(2025, 8, 6),
                Duration = 2,
                BaselineStartDate = new DateTime(2025, 7, 30),
                BaselineEndDate = new DateTime(2025, 7, 31),
                BaselineDuration = 2,
                ParentID = 19,
                Predecessor = "22FS",
                Progress = 5
            };

            GanttDataSource Record25 = new GanttDataSource()
            {
                TaskId = 25,
                TaskName = "Lubricate components",
                StartDate = new DateTime(2025, 8, 7),
                EndDate = new DateTime(2025, 8, 8),
                Duration = 2,
                BaselineStartDate = new DateTime(2025, 7, 31),
                BaselineEndDate = new DateTime(2025, 8, 1),
                BaselineDuration = 2,
                ParentID = 19,
                Predecessor = "23FS,24FS",
                Progress = 0
            };

            GanttDataSource Record26 = new GanttDataSource()
            {
                TaskId = 26,
                TaskName = "Wheel balancing",
                StartDate = new DateTime(2025, 8, 9),
                EndDate = new DateTime(2025, 8, 11),
                Duration = 3,
                BaselineStartDate = new DateTime(2025, 8, 1),
                BaselineEndDate = new DateTime(2025, 8, 3),
                BaselineDuration = 3,
                ParentID = 19,
                Predecessor = "25FS",
                Progress = 0
            };

            GanttDataSource Record27 = new GanttDataSource()
            {
                TaskId = 27,
                TaskName = "Phase end",
                StartDate = new DateTime(2025, 8, 12),
                EndDate = new DateTime(2025, 8, 12),
                Duration = 0,
                BaselineStartDate = new DateTime(2025, 8, 5),
                BaselineEndDate = new DateTime(2025, 8, 5),
                BaselineDuration = 0,
                ParentID = 19,
                Predecessor = "26FS",
                Progress = 0
            };

            GanttDataSourceCollection.Add(Record1);
            GanttDataSourceCollection.Add(Record2);
            GanttDataSourceCollection.Add(Record3);
            GanttDataSourceCollection.Add(Record4);
            GanttDataSourceCollection.Add(Record5);
            GanttDataSourceCollection.Add(Record6);
            GanttDataSourceCollection.Add(Record7);
            GanttDataSourceCollection.Add(Record8);
            GanttDataSourceCollection.Add(Record9);
            GanttDataSourceCollection.Add(Record10);
            GanttDataSourceCollection.Add(Record11);
            GanttDataSourceCollection.Add(Record12);
            GanttDataSourceCollection.Add(Record13);
            GanttDataSourceCollection.Add(Record14);
            GanttDataSourceCollection.Add(Record15);
            GanttDataSourceCollection.Add(Record16);
            GanttDataSourceCollection.Add(Record17);
            GanttDataSourceCollection.Add(Record18);
            GanttDataSourceCollection.Add(Record19);
            GanttDataSourceCollection.Add(Record20);
            GanttDataSourceCollection.Add(Record21);
            GanttDataSourceCollection.Add(Record22);
            GanttDataSourceCollection.Add(Record23);
            GanttDataSourceCollection.Add(Record24);
            GanttDataSourceCollection.Add(Record25);
            GanttDataSourceCollection.Add(Record26);
            GanttDataSourceCollection.Add(Record27);

            return GanttDataSourceCollection;
        }
        
        public static List<GanttDataSource> WorkTimeRange()
        {
            List<GanttDataSource> GanttDataSourceCollection = new List<GanttDataSource>();

            GanttDataSource Record1 = new GanttDataSource()
            {
                TaskId = 1,
                TaskName = "Product concept",
                StartDate = new DateTime(2025, 4, 2),
                EndDate = new DateTime(2025, 4, 21),
                SubTasks = new List<GanttDataSource>()
            };

            GanttDataSource Child11 = new GanttDataSource()
            {
                TaskId = 2,
                TaskName = "Defining the product and its usage",
                StartDate = new DateTime(2025, 4, 2),
                Duration = 3,
                Progress = 30
            };

            GanttDataSource Child12 = new GanttDataSource()
            {
                TaskId = 3,
                TaskName = "Defining target audience",
                StartDate = new DateTime(2025, 4, 2),
                Duration = 3
            };

            GanttDataSource Child13 = new GanttDataSource()
            {
                TaskId = 4,
                TaskName = "Prepare product sketch and notes",
                StartDate = new DateTime(2025, 4, 2),
                Duration = 2,
                Predecessor = "2",
                Progress = 30
            };
            Record1.SubTasks.Add(Child11);
            Record1.SubTasks.Add(Child12);
            Record1.SubTasks.Add(Child13);

            GanttDataSource Record2 = new GanttDataSource()
            {
                TaskId = 5,
                TaskName = "Concept approval",
                StartDate = new DateTime(2025, 4, 2),
                Duration = 0,
                Predecessor = "3,4",
                Indicators = new List<GanttIndicators>()
            {
                new GanttIndicators()
                {
                    date = new DateTime(2025, 4, 10),
                    name = "briefing",
                    tooltip = "Product concept briefing",
                    iconClass = "briefing e-icons"
                }
            }
            };

            GanttDataSource Record3 = new GanttDataSource()
            {
                TaskId = 6,
                TaskName = "Market research",
                StartDate = new DateTime(2025, 4, 2),
                EndDate = new DateTime(2025, 4, 21),
                SubTasks = new List<GanttDataSource>()
            };

            GanttDataSource Record6Child1 = new GanttDataSource()
            {
                TaskId = 7,
                TaskName = "Demand analysis",
                StartDate = new DateTime(2025, 4, 4),
                EndDate = new DateTime(2025, 4, 21),
                SubTasks = new List<GanttDataSource>()
            };

            GanttDataSource Record7Child1 = new GanttDataSource()
            {
                TaskId = 8,
                TaskName = "Customer strength",
                StartDate = new DateTime(2025, 4, 4),
                Duration = 4,
                Predecessor = "5",
                Progress = 30
            };

            GanttDataSource Record7Child2 = new GanttDataSource()
            {
                TaskId = 9,
                TaskName = "Market opportunity analysis",
                StartDate = new DateTime(2025, 4, 4),
                Duration = 4,
                Predecessor = "5"
            };
            Record6Child1.SubTasks.Add(Record7Child1);
            Record6Child1.SubTasks.Add(Record7Child2);

            GanttDataSource Record6Child2 = new GanttDataSource()
            {
                TaskId = 10,
                TaskName = "Competitor analysis",
                StartDate = new DateTime(2025, 4, 4),
                Duration = 4,
                Predecessor = "7,8",
                Progress = 30
            };

            GanttDataSource Record6Child3 = new GanttDataSource()
            {
                TaskId = 11,
                TaskName = "Product strength analsysis",
                StartDate = new DateTime(2025, 4, 4),
                Duration = 4,
                Predecessor = "9"
            };

            GanttDataSource Record6Child4 = new GanttDataSource()
            {
                TaskId = 12,
                TaskName = "Research complete",
                StartDate = new DateTime(2025, 4, 4),
                Duration = 0,
                Predecessor = "10",
                Indicators = new List<GanttIndicators>()
            {
                new GanttIndicators()
                {
                    date = new DateTime(2025, 4, 20),
                    name = "meeting",
                    tooltip = "1st board of directors meeting",
                    iconClass = "meeting e-icons"
                }
            }
            };
            Record3.SubTasks.Add(Record6Child1);
            Record3.SubTasks.Add(Record6Child2);
            Record3.SubTasks.Add(Record6Child3);
            Record3.SubTasks.Add(Record6Child4);

            GanttDataSource Record4 = new GanttDataSource()
            {
                TaskId = 13,
                TaskName = "Product design and development",
                StartDate = new DateTime(2025, 4, 4),
                EndDate = new DateTime(2025, 4, 21),
                SubTasks = new List<GanttDataSource>()
            };

            GanttDataSource Record13Child1 = new GanttDataSource()
            {
                TaskId = 14,
                TaskName = "Functionality design",
                StartDate = new DateTime(2025, 4, 4),
                Duration = 3,
                Progress = 30,
                Predecessor = "12"
            };

            GanttDataSource Record13Child2 = new GanttDataSource()
            {
                TaskId = 15,
                TaskName = "Quality design",
                StartDate = new DateTime(2025, 4, 4),
                Duration = 3,
                Predecessor = "12"
            };

            GanttDataSource Record13Child3 = new GanttDataSource()
            {
                TaskId = 16,
                TaskName = "Define reliability",
                StartDate = new DateTime(2025, 4, 4),
                Duration = 2,
                Progress = 30,
                Predecessor = "15"
            };

            GanttDataSource Record13Child4 = new GanttDataSource()
            {
                TaskId = 17,
                TaskName = "Identifying raw materials",
                StartDate = new DateTime(2025, 4, 4),
                Duration = 2,
                Predecessor = "15"
            };

            GanttDataSource Record13Child5 = new GanttDataSource()
            {
                TaskId = 18,
                TaskName = "Define cost plan",
                StartDate = new DateTime(2025, 4, 4),
                EndDate = new DateTime(2025, 4, 21),
                SubTasks = new List<GanttDataSource>()
            };

            GanttDataSource Record18Child1 = new GanttDataSource()
            {
                TaskId = 19,
                TaskName = "Manufacturing cost",
                StartDate = new DateTime(2025, 4, 4),
                Duration = 2,
                Progress = 30,
                Predecessor = "17"
            };

            GanttDataSource Record18Child2 = new GanttDataSource()
            {
                TaskId = 20,
                TaskName = "Selling cost",
                StartDate = new DateTime(2025, 4, 4),
                Duration = 2,
                Predecessor = "17"
            };
            Record13Child5.SubTasks.Add(Record18Child1);
            Record13Child5.SubTasks.Add(Record18Child2);

            GanttDataSource Record13Child6 = new GanttDataSource()
            {
                TaskId = 21,
                TaskName = "Development of the final design",
                StartDate = new DateTime(2025, 4, 4),
                EndDate = new DateTime(2025, 4, 21),
                SubTasks = new List<GanttDataSource>()
            };

            GanttDataSource Record21Child1 = new GanttDataSource()
            {
                TaskId = 22,
                TaskName = "Defining dimensions and package volume",
                StartDate = new DateTime(2025, 4, 4),
                Duration = 2,
                Progress = 30,
                Predecessor = "19,20"
            };

            GanttDataSource Record21Child2 = new GanttDataSource()
            {
                TaskId = 23,
                TaskName = "Develop design to meet industry standards",
                StartDate = new DateTime(2025, 4, 4),
                Duration = 2,
                Predecessor = "22"
            };

            GanttDataSource Record21Child3 = new GanttDataSource()
            {
                TaskId = 24,
                TaskName = "Include all the details",
                StartDate = new DateTime(2025, 4, 4),
                Duration = 3,
                Predecessor = "23"
            };
            Record13Child6.SubTasks.Add(Record21Child1);
            Record13Child6.SubTasks.Add(Record21Child2);
            Record13Child6.SubTasks.Add(Record21Child3);

            GanttDataSource Record13Child7 = new GanttDataSource()
            {
                TaskId = 25,
                TaskName = "CAD computer-aided design",
                StartDate = new DateTime(2025, 4, 4),
                Duration = 3,
                Progress = 30,
                Predecessor = "24"
            };

            GanttDataSource Record13Child8 = new GanttDataSource()
            {
                TaskId = 26,
                TaskName = "CAM computer-aided manufacturing",
                StartDate = new DateTime(2025, 4, 4),
                Duration = 3,
                Predecessor = "25"
            };

            GanttDataSource Record13Child9 = new GanttDataSource()
            {
                TaskId = 27,
                TaskName = "Design complete",
                StartDate = new DateTime(2025, 4, 4),
                Duration = 0,
                Predecessor = "26",
                Indicators = new List<GanttIndicators>()
            {
                new GanttIndicators()
                {
                    date = new DateTime(2025, 5, 18),
                    name = "meeting",
                    tooltip = "2nd board of directors meeting",
                    iconClass = "meeting e-icons"
                }
            }
            };
            Record4.SubTasks.Add(Record13Child1);
            Record4.SubTasks.Add(Record13Child2);
            Record4.SubTasks.Add(Record13Child3);
            Record4.SubTasks.Add(Record13Child4);
            Record4.SubTasks.Add(Record13Child5);
            Record4.SubTasks.Add(Record13Child6);
            Record4.SubTasks.Add(Record13Child7);
            Record4.SubTasks.Add(Record13Child8);
            Record4.SubTasks.Add(Record13Child9);

            GanttDataSource Record5 = new GanttDataSource()
            {
                TaskId = 28,
                TaskName = "Prototype testing",
                StartDate = new DateTime(2025, 4, 4),
                Duration = 4,
                Progress = 30,
                Predecessor = "27"
            };

            GanttDataSource Record6 = new GanttDataSource()
            {
                TaskId = 29,
                TaskName = "Include feedback",
                StartDate = new DateTime(2025, 4, 4),
                Duration = 4,
                Predecessor = "28ss"
            };

            GanttDataSource Record7 = new GanttDataSource()
            {
                TaskId = 30,
                TaskName = "Manufacturing",
                StartDate = new DateTime(2025, 4, 4),
                Duration = 5,
                Progress = 30,
                Predecessor = "28,29"
            };

            GanttDataSource Record8 = new GanttDataSource()
            {
                TaskId = 31,
                TaskName = "Assembling materials to finished goods",
                StartDate = new DateTime(2025, 4, 4),
                Duration = 5,
                Predecessor = "30"
            };

            GanttDataSource Record9 = new GanttDataSource()
            {
                TaskId = 32,
                TaskName = "Feedback and testing",
                StartDate = new DateTime(2025, 4, 4),
                EndDate = new DateTime(2025, 4, 21),
                SubTasks = new List<GanttDataSource>()
            };

            GanttDataSource Record9Child1 = new GanttDataSource()
            {
                TaskId = 33,
                TaskName = "Internal testing and feedback",
                StartDate = new DateTime(2025, 4, 4),
                Duration = 3,
                Progress = 45,
                Predecessor = "31"
            };

            GanttDataSource Record9Child2 = new GanttDataSource()
            {
                TaskId = 34,
                TaskName = "Customer testing and feedback",
                StartDate = new DateTime(2025, 4, 4),
                Duration = 3,
                Progress = 50,
                Predecessor = "33"
            };
            Record9.SubTasks.Add(Record9Child1);
            Record9.SubTasks.Add(Record9Child2);

            GanttDataSource Record10 = new GanttDataSource()
            {
                TaskId = 35,
                TaskName = "Final product development",
                StartDate = new DateTime(2025, 4, 4),
                EndDate = new DateTime(2025, 4, 21),
                SubTasks = new List<GanttDataSource>()
            };

            GanttDataSource Record10Child1 = new GanttDataSource()
            {
                TaskId = 36,
                TaskName = "Important improvements",
                StartDate = new DateTime(2025, 4, 4),
                Duration = 4,
                Progress = 30,
                Predecessor = "34"
            };

            GanttDataSource Record10Child2 = new GanttDataSource()
            {
                TaskId = 37,
                TaskName = "Address any unforeseen issues",
                StartDate = new DateTime(2025, 4, 4),
                Duration = 4,
                Progress = 30,
                Predecessor = "36ss"
            };
            Record10.SubTasks.Add(Record10Child1);
            Record10.SubTasks.Add(Record10Child2);

            GanttDataSource Record11 = new GanttDataSource()
            {
                TaskId = 38,
                TaskName = "Final product",
                StartDate = new DateTime(2025, 4, 4),
                EndDate = new DateTime(2025, 4, 21),
                SubTasks = new List<GanttDataSource>()
            };

            GanttDataSource Record11Child1 = new GanttDataSource()
            {
                TaskId = 39,
                TaskName = "Branding product",
                StartDate = new DateTime(2025, 4, 4),
                Duration = 4,
                Predecessor = "37"
            };

            GanttDataSource Record11Child2 = new GanttDataSource()
            {
                TaskId = 40,
                TaskName = "Marketing and presales",
                StartDate = new DateTime(2025, 4, 4),
                Duration = 4,
                Progress = 30,
                Predecessor = "39"
            };
            Record11.SubTasks.Add(Record11Child1);
            Record11.SubTasks.Add(Record11Child2);

            GanttDataSourceCollection.Add(Record1);
            GanttDataSourceCollection.Add(Record2);
            GanttDataSourceCollection.Add(Record3);
            GanttDataSourceCollection.Add(Record4);
            GanttDataSourceCollection.Add(Record5);
            GanttDataSourceCollection.Add(Record6);
            GanttDataSourceCollection.Add(Record7);
            GanttDataSourceCollection.Add(Record8);
            GanttDataSourceCollection.Add(Record9);
            GanttDataSourceCollection.Add(Record10);
            GanttDataSourceCollection.Add(Record11);

            return GanttDataSourceCollection;
        }
         public static List<GanttDataSource> LocalData()
    {
        List<GanttDataSource> GanttDataSourceCollection = new List<GanttDataSource>();

        GanttDataSource Record1 = new GanttDataSource()
        {
            TaskId = 1,
            TaskName = "Product concept",
            StartDate = new DateTime(2025, 4, 2),
            EndDate = new DateTime(2025, 4, 8),
            SubTasks = new List<GanttDataSource>()
        };

        GanttDataSource Child11 = new GanttDataSource()
        {
            TaskId = 2,
            TaskName = "Define the product usage",
            StartDate = new DateTime(2025, 4, 2),
            EndDate = new DateTime(2025, 4, 8),
            Duration = 3,
            Progress = 30,
            BaselineStartDate = new DateTime(2025, 4, 2),
            BaselineEndDate = new DateTime(2025, 4, 2)
        };

        GanttDataSource Child12 = new GanttDataSource()
        {
            TaskId = 3,
            TaskName = "Define the target audience",
            StartDate = new DateTime(2025, 4, 2),
            EndDate = new DateTime(2025, 4, 4),
            Duration = 2,
            Progress = 40
        };

        GanttDataSource Child13 = new GanttDataSource()
        {
            TaskId = 4,
            TaskName = "Prepare product sketch and notes",
            StartDate = new DateTime(2025, 4, 5),
            Duration = 4,
            Progress = 30,
            Predecessor = "2"
        };

        GanttDataSource Child14 = new GanttDataSource()
        {
            TaskId = 5,
            TaskName = "Concept approval",
            StartDate = new DateTime(2025, 4, 8),
            EndDate = new DateTime(2025, 4, 8),
            Duration = 0,
            Predecessor = "3,4",
            Indicators = new List<GanttIndicators>()
            {
                new GanttIndicators()
                {
                    date = new DateTime(2025, 4, 15),
                    name = "Design Phase",
                    tooltip = "Design phase completed",
                    iconClass = "okIcon e-icons"
                }
            }
        };
        Record1.SubTasks.Add(Child11);
        Record1.SubTasks.Add(Child12);
        Record1.SubTasks.Add(Child13);
        Record1.SubTasks.Add(Child14);

        GanttDataSource Record2 = new GanttDataSource()
        {
            TaskId = 6,
            TaskName = "Market research",
            StartDate = new DateTime(2025, 4, 9),
            EndDate = new DateTime(2025, 4, 18),
            Progress = 30,
            BaselineStartDate = new DateTime(2025, 4, 9),
            BaselineEndDate = new DateTime(2025, 4, 9),
            SubTasks = new List<GanttDataSource>()
        };

        GanttDataSource Record2Child1 = new GanttDataSource()
        {
            TaskId = 7,
            TaskName = "Demand analysis",
            Progress = 40,
            SubTasks = new List<GanttDataSource>()
        };

        GanttDataSource Record2Child1Sub1 = new GanttDataSource()
        {
            TaskId = 8,
            TaskName = "Customer strength",
            StartDate = new DateTime(2025, 4, 9),
            EndDate = new DateTime(2025, 4, 12),
            Duration = 4,
            Progress = 30,
            Predecessor = "5",
            BaselineStartDate = new DateTime(2025, 4, 12),
            BaselineEndDate = new DateTime(2025, 4, 13)
        };

        GanttDataSource Record2Child1Sub2 = new GanttDataSource()
        {
            TaskId = 9,
            TaskName = "Market opportunity analysis",
            StartDate = new DateTime(2025, 4, 9),
            EndDate = new DateTime(2025, 4, 12),
            Duration = 4,
            Predecessor = "5"
        };
        Record2Child1.SubTasks.Add(Record2Child1Sub1);
        Record2Child1.SubTasks.Add(Record2Child1Sub2);

        GanttDataSource Record2Child2 = new GanttDataSource()
        {
            TaskId = 10,
            TaskName = "Competitor analysis",
            StartDate = new DateTime(2025, 4, 15),
            EndDate = new DateTime(2025, 4, 18),
            Duration = 4,
            Progress = 30,
            Predecessor = "7,8"
        };

        GanttDataSource Record2Child3 = new GanttDataSource()
        {
            TaskId = 11,
            TaskName = "Product strength analysis",
            StartDate = new DateTime(2025, 4, 15),
            EndDate = new DateTime(2025, 4, 18),
            Duration = 4,
            Progress = 40,
            Predecessor = "9"
        };

        GanttDataSource Record2Child4 = new GanttDataSource()
        {
            TaskId = 12,
            TaskName = "Research completed",
            StartDate = new DateTime(2025, 4, 18),
            EndDate = new DateTime(2025, 4, 18),
            Duration = 0,
            Progress = 30,
            Predecessor = "10",
            Indicators = new List<GanttIndicators>()
            {
                new GanttIndicators()
                {
                    date = new DateTime(2025, 4, 27),
                    name = "Research completed",
                    tooltip = "Research completed",
                    iconClass = "description e-icons"
                }
            }
        };
        Record2.SubTasks.Add(Record2Child1);
        Record2.SubTasks.Add(Record2Child2);
        Record2.SubTasks.Add(Record2Child3);
        Record2.SubTasks.Add(Record2Child4);

        GanttDataSource Record3 = new GanttDataSource()
        {
            TaskId = 13,
            TaskName = "Product design and development",
            StartDate = new DateTime(2025, 4, 19),
            EndDate = new DateTime(2025, 5, 16),
            SubTasks = new List<GanttDataSource>()
        };

        GanttDataSource Record3Child1 = new GanttDataSource()
        {
            TaskId = 14,
            TaskName = "Functionality design",
            StartDate = new DateTime(2025, 4, 19),
            EndDate = new DateTime(2025, 4, 23),
            Duration = 4,
            Progress = 30,
            Predecessor = "12"
        };

        GanttDataSource Record3Child2 = new GanttDataSource()
        {
            TaskId = 15,
            TaskName = "Quality design",
            StartDate = new DateTime(2025, 4, 19),
            EndDate = new DateTime(2025, 4, 23),
            Duration = 3,
            Progress = 40,
            Predecessor = "12"
        };

        GanttDataSource Record3Child3 = new GanttDataSource()
        {
            TaskId = 16,
            TaskName = "Define reliability",
            StartDate = new DateTime(2025, 4, 24),
            EndDate = new DateTime(2025, 4, 25),
            Duration = 4,
            Progress = 30,
            Predecessor = "15"
        };

        GanttDataSource Record3Child4 = new GanttDataSource()
        {
            TaskId = 17,
            TaskName = "Identifying raw materials",
            StartDate = new DateTime(2025, 4, 24),
            EndDate = new DateTime(2025, 4, 25),
            Duration = 2,
            Predecessor = "15"
        };

        GanttDataSource Record3Child5 = new GanttDataSource()
        {
            TaskId = 18,
            TaskName = "Define cost plan",
            StartDate = new DateTime(2025, 4, 26),
            EndDate = new DateTime(2025, 4, 29),
            Progress = 30,
            Predecessor = "17",
            SubTasks = new List<GanttDataSource>()
        };

        GanttDataSource Record3Child5Sub1 = new GanttDataSource()
        {
            TaskId = 19,
            TaskName = "Estimate manufacturing cost",
            StartDate = new DateTime(2025, 4, 26),
            EndDate = new DateTime(2025, 4, 29),
            Duration = 3,
            Progress = 40,
            Predecessor = "17"
        };

        GanttDataSource Record3Child5Sub2 = new GanttDataSource()
        {
            TaskId = 20,
            TaskName = "Estimate selling cost",
            StartDate = new DateTime(2025, 4, 26),
            EndDate = new DateTime(2025, 4, 29),
            Duration = 3,
            Progress = 30,
            Predecessor = "17"
        };
        Record3Child5.SubTasks.Add(Record3Child5Sub1);
        Record3Child5.SubTasks.Add(Record3Child5Sub2);

        GanttDataSource Record3Child6 = new GanttDataSource()
        {
            TaskId = 21,
            TaskName = "Development of final design",
            StartDate = new DateTime(2025, 4, 30),
            EndDate = new DateTime(2025, 5, 8),
            SubTasks = new List<GanttDataSource>()
        };

        GanttDataSource Record3Child6Sub1 = new GanttDataSource()
        {
            TaskId = 22,
            TaskName = "Develop dimensions and design",
            StartDate = new DateTime(2025, 4, 30),
            EndDate = new DateTime(2025, 5, 1),
            Duration = 4,
            Progress = 30,
            Predecessor = "19,20"
        };

        GanttDataSource Record3Child6Sub2 = new GanttDataSource()
        {
            TaskId = 23,
            TaskName = "Develop designs to meet industry",
            StartDate = new DateTime(2025, 5, 2),
            EndDate = new DateTime(2025, 5, 3),
            Duration = 3,
            Progress = 40,
            Predecessor = "22"
        };

        GanttDataSource Record3Child6Sub3 = new GanttDataSource()
        {
            TaskId = 24,
            TaskName = "Include all the details",
            StartDate = new DateTime(2025, 5, 6),
            EndDate = new DateTime(2025, 5, 8),
            Duration = 4,
            Progress = 30,
            Predecessor = "23"
        };
        Record3Child6.SubTasks.Add(Record3Child6Sub1);
        Record3Child6.SubTasks.Add(Record3Child6Sub2);
        Record3Child6.SubTasks.Add(Record3Child6Sub3);

        GanttDataSource Record3Child7 = new GanttDataSource()
        {
            TaskId = 25,
            TaskName = "CAD - Computer Aided Design",
            StartDate = new DateTime(2025, 5, 9),
            EndDate = new DateTime(2025, 5, 13),
            Duration = 3,
            Predecessor = "24"
        };

        GanttDataSource Record3Child8 = new GanttDataSource()
        {
            TaskId = 26,
            TaskName = "CAM - Computer Aided Manufacturing",
            StartDate = new DateTime(2025, 5, 14),
            EndDate = new DateTime(2025, 5, 16),
            Duration = 4,
            Progress = 30,
            Predecessor = "25"
        };

        GanttDataSource Record3Child9 = new GanttDataSource()
        {
            TaskId = 27,
            TaskName = "Finalize the design",
            StartDate = new DateTime(2025, 4, 16),
            EndDate = new DateTime(2025, 4, 16),
            Duration = 0,
            Progress = 40,
            Predecessor = "26"
        };
        Record3.SubTasks.Add(Record3Child1);
        Record3.SubTasks.Add(Record3Child2);
        Record3.SubTasks.Add(Record3Child3);
        Record3.SubTasks.Add(Record3Child4);
        Record3.SubTasks.Add(Record3Child5);
        Record3.SubTasks.Add(Record3Child6);
        Record3.SubTasks.Add(Record3Child7);
        Record3.SubTasks.Add(Record3Child8);
        Record3.SubTasks.Add(Record3Child9);

        GanttDataSource Record4 = new GanttDataSource()
        {
            TaskId = 28,
            TaskName = "Prototype testing",
            StartDate = new DateTime(2025, 5, 17),
            EndDate = new DateTime(2025, 5, 22),
            Duration = 4,
            Progress = 30,
            Predecessor = "27"
        };

        GanttDataSource Record5 = new GanttDataSource()
        {
            TaskId = 29,
            TaskName = "Include feedback",
            StartDate = new DateTime(2025, 5, 17),
            EndDate = new DateTime(2025, 5, 22),
            Duration = 4,
            Predecessor = "28ss",
            Indicators = new List<GanttIndicators>()
            {
                new GanttIndicators()
                {
                    date = new DateTime(2025, 6, 7),
                    name = "Production phase",
                    tooltip = "Production phase completed",
                    iconClass = "okIcon e-icons"
                }
            }
        };

        GanttDataSource Record6 = new GanttDataSource()
        {
            TaskId = 30,
            TaskName = "Manufacturing",
            StartDate = new DateTime(2025, 5, 23),
            EndDate = new DateTime(2025, 5, 29),
            Duration = 5,
            Progress = 30,
            Predecessor = "28,29"
        };

        GanttDataSource Record7 = new GanttDataSource()
        {
            TaskId = 31,
            TaskName = "Assembling material into finished goods",
            StartDate = new DateTime(2025, 5, 30),
            EndDate = new DateTime(2025, 6, 5),
            Duration = 5,
            Progress = 40,
            Predecessor = "30"
        };

        GanttDataSource Record8 = new GanttDataSource()
        {
            TaskId = 32,
            TaskName = "Final product development",
            StartDate = new DateTime(2025, 6, 6),
            EndDate = new DateTime(2025, 6, 13),
            Progress = 30,
            SubTasks = new List<GanttDataSource>()
        };

        GanttDataSource Record8Child1 = new GanttDataSource()
        {
            TaskId = 33,
            TaskName = "Important improvement",
            StartDate = new DateTime(2025, 6, 6),
            EndDate = new DateTime(2025, 6, 10),
            Duration = 3,
            Predecessor = "31"
        };

        GanttDataSource Record8Child2 = new GanttDataSource()
        {
            TaskId = 34,
            TaskName = "Customer testing and feedback",
            StartDate = new DateTime(2025, 6, 11),
            EndDate = new DateTime(2025, 6, 13),
            Duration = 4,
            Progress = 30,
            Predecessor = "33"
        };
        Record8.SubTasks.Add(Record8Child1);
        Record8.SubTasks.Add(Record8Child2);

        GanttDataSource Record9 = new GanttDataSource()
        {
            TaskId = 35,
            TaskName = "Final product development",
            StartDate = new DateTime(2025, 6, 14),
            EndDate = new DateTime(2025, 6, 19),
            Progress = 40,
            SubTasks = new List<GanttDataSource>()
        };

        GanttDataSource Record9Child1 = new GanttDataSource()
        {
            TaskId = 36,
            TaskName = "Important improvement",
            StartDate = new DateTime(2025, 6, 14),
            EndDate = new DateTime(2025, 6, 19),
            Duration = 4,
            Progress = 30,
            Predecessor = "34"
        };

        GanttDataSource Record9Child2 = new GanttDataSource()
        {
            TaskId = 37,
            TaskName = "Address any unforeseen issues",
            StartDate = new DateTime(2025, 6, 14),
            EndDate = new DateTime(2025, 6, 19),
            Duration = 4,
            Progress = 30,
            Predecessor = "36ss",
            Indicators = new List<GanttIndicators>()
            {
                new GanttIndicators()
                {
                    date = new DateTime(2025, 7, 5),
                    name = "Sales and marketing",
                    tooltip = "Sales and marketing",
                    iconClass = "description e-icons"
                }
            }
        };
        Record9.SubTasks.Add(Record9Child1);
        Record9.SubTasks.Add(Record9Child2);

        GanttDataSource Record10 = new GanttDataSource()
        {
            TaskId = 38,
            TaskName = "Finalize the product",
            StartDate = new DateTime(2025, 6, 20),
            EndDate = new DateTime(2025, 7, 1),
            Progress = 40,
            SubTasks = new List<GanttDataSource>()
        };

        GanttDataSource Record10Child1 = new GanttDataSource()
        {
            TaskId = 39,
            TaskName = "Branding the product",
            StartDate = new DateTime(2025, 6, 20),
            EndDate = new DateTime(2025, 6, 25),
            Duration = 4,
            Progress = 30,
            Predecessor = "37"
        };

        GanttDataSource Record10Child2 = new GanttDataSource()
        {
            TaskId = 40,
            TaskName = "Marketing and presales",
            StartDate = new DateTime(2025, 6, 26),
            EndDate = new DateTime(2025, 7, 1),
            Duration = 4,
            Predecessor = "39"
        };
        Record10.SubTasks.Add(Record10Child1);
        Record10.SubTasks.Add(Record10Child2);

        GanttDataSourceCollection.Add(Record1);
        GanttDataSourceCollection.Add(Record2);
        GanttDataSourceCollection.Add(Record3);
        GanttDataSourceCollection.Add(Record4);
        GanttDataSourceCollection.Add(Record5);
        GanttDataSourceCollection.Add(Record6);
        GanttDataSourceCollection.Add(Record7);
        GanttDataSourceCollection.Add(Record8);
        GanttDataSourceCollection.Add(Record9);
        GanttDataSourceCollection.Add(Record10);

        return GanttDataSourceCollection;
    }
        public static List<GanttDataSource> CriticalPathData()
        {
            List<GanttDataSource> GanttDataSourceCollection = new List<GanttDataSource>();

            GanttDataSource Record1 = new GanttDataSource()
            {
                TaskId = 1,
                TaskName = "Planning and permits",
                StartDate = new DateTime(2025, 3, 3),
                EndDate = new DateTime(2025, 4, 1),
                Duration = 20,
                Progress = 100
            };

            GanttDataSource Record2 = new GanttDataSource()
            {
                TaskId = 2,
                TaskName = "Site evaluation",
                StartDate = new DateTime(2025, 4, 2),
                EndDate = new DateTime(2025, 4, 4),
                Duration = 2,
                Progress = 100,
                ParentID = 1
            };

            GanttDataSource Record3 = new GanttDataSource()
            {
                TaskId = 3,
                TaskName = "Obtain permits",
                StartDate = new DateTime(2025, 4, 7),
                EndDate = new DateTime(2025, 4, 9),
                Duration = 3,
                Progress = 100,
                ParentID = 1,
                Predecessor = "2"
            };

            GanttDataSource Record4 = new GanttDataSource()
            {
                TaskId = 4,
                TaskName = "Site preparation",
                StartDate = new DateTime(2025, 4, 14),
                EndDate = new DateTime(2025, 4, 18),
                Duration = 5,
                Progress = 100
            };

            GanttDataSource Record5 = new GanttDataSource()
            {
                TaskId = 5,
                TaskName = "Grading and excavation",
                StartDate = new DateTime(2025, 4, 15),
                EndDate = new DateTime(2025, 4, 17),
                Duration = 3,
                Progress = 80,
                ParentID = 4,
                Predecessor = "3"
            };

            GanttDataSource Record6 = new GanttDataSource()
            {
                TaskId = 6,
                TaskName = "Foundation and basement",
                StartDate = new DateTime(2025, 4, 22),
                EndDate = new DateTime(2025, 4, 28),
                Duration = 5,
                Progress = 100,
                ParentID = 4
            };

            GanttDataSource Record7 = new GanttDataSource()
            {
                TaskId = 7,
                TaskName = "Basement walls",
                StartDate = new DateTime(2025, 4, 28),
                EndDate = new DateTime(2025, 4, 30),
                Duration = 3,
                Progress = 50,
                ParentID = 6,
                Predecessor = "5"
            };

            GanttDataSource Record8 = new GanttDataSource()
            {
                TaskId = 8,
                TaskName = "Framing",
                StartDate = new DateTime(2025, 5, 1),
                EndDate = new DateTime(2025, 5, 7),
                Duration = 5,
                Progress = 0
            };

            GanttDataSource Record9 = new GanttDataSource()
            {
                TaskId = 9,
                TaskName = "Frame floors",
                StartDate = new DateTime(2025, 5, 1),
                EndDate = new DateTime(2025, 5, 2),
                Duration = 2,
                Progress = 0,
                ParentID = 8,
                Predecessor = "7"
            };

            GanttDataSource Record10 = new GanttDataSource()
            {
                TaskId = 10,
                TaskName = "Install trusses",
                StartDate = new DateTime(2025, 5, 7),
                EndDate = new DateTime(2025, 5, 8),
                Duration = 2,
                Progress = 0,
                ParentID = 8,
                Predecessor = "9"
            };

            GanttDataSource Record11 = new GanttDataSource()
            {
                TaskId = 11,
                TaskName = "Roofing",
                StartDate = new DateTime(2025, 5, 9),
                EndDate = new DateTime(2025, 5, 13),
                Duration = 3,
                Progress = 0,
                Predecessor = "10"
            };

            GanttDataSource Record12 = new GanttDataSource()
            {
                TaskId = 12,
                TaskName = "Mechanical, Electrical, Plumbing",
                StartDate = new DateTime(2025, 5, 14),
                EndDate = new DateTime(2025, 5, 24),
                Duration = 9,
                Progress = 0
            };

            GanttDataSource Record13 = new GanttDataSource()
            {
                TaskId = 13,
                TaskName = "HVAC installation",
                StartDate = new DateTime(2025, 5, 14),
                EndDate = new DateTime(2025, 5, 16),
                Duration = 3,
                Progress = 0,
                ParentID = 12,
                Predecessor = "11"
            };

            GanttDataSource Record14 = new GanttDataSource()
            {
                TaskId = 14,
                TaskName = "Electrical installation",
                StartDate = new DateTime(2025, 5, 22),
                EndDate = new DateTime(2025, 5, 24),
                Duration = 3,
                Progress = 0,
                ParentID = 12,
                Predecessor = "13"
            };

            GanttDataSource Record15 = new GanttDataSource()
            {
                TaskId = 15,
                TaskName = "Interior finishing",
                StartDate = new DateTime(2025, 5, 26),
                EndDate = new DateTime(2025, 6, 17),
                Duration = 15,
                Progress = 0,
                Predecessor = "14"
            };

            GanttDataSource Record16 = new GanttDataSource()
            {
                TaskId = 16,
                TaskName = "Insulation and drywall",
                StartDate = new DateTime(2025, 5, 26),
                EndDate = new DateTime(2025, 5, 30),
                Duration = 5,
                Progress = 0,
                ParentID = 15,
                Predecessor = "14"
            };

            GanttDataSource Record17 = new GanttDataSource()
            {
                TaskId = 17,
                TaskName = "Final fixture installation",
                StartDate = new DateTime(2025, 6, 13),
                EndDate = new DateTime(2025, 6, 15),
                Duration = 3,
                Progress = 0,
                ParentID = 15,
                Predecessor = "16"
            };

            GanttDataSource Record18 = new GanttDataSource()
            {
                TaskId = 18,
                TaskName = "Final inspection",
                StartDate = new DateTime(2025, 6, 26),
                EndDate = new DateTime(2025, 6, 30),
                Duration = 3,
                Progress = 0,
                Predecessor = "17"
            };

            GanttDataSource Record19 = new GanttDataSource()
            {
                TaskId = 19,
                TaskName = "Client handover",
                StartDate = new DateTime(2025, 7, 11),
                EndDate = new DateTime(2025, 7, 12),
                Duration = 2,
                Progress = 0,
                Predecessor = "18"
            };

            GanttDataSource Record20 = new GanttDataSource()
            {
                TaskId = 20,
                TaskName = "Celebrate project completion",
                StartDate = new DateTime(2025, 8, 7),
                EndDate = new DateTime(2025, 8, 9),
                Duration = 3,
                Progress = 0,
                Predecessor = "19"
            };

            GanttDataSourceCollection.Add(Record1);
            GanttDataSourceCollection.Add(Record2);
            GanttDataSourceCollection.Add(Record3);
            GanttDataSourceCollection.Add(Record4);
            GanttDataSourceCollection.Add(Record5);
            GanttDataSourceCollection.Add(Record6);
            GanttDataSourceCollection.Add(Record7);
            GanttDataSourceCollection.Add(Record8);
            GanttDataSourceCollection.Add(Record9);
            GanttDataSourceCollection.Add(Record10);
            GanttDataSourceCollection.Add(Record11);
            GanttDataSourceCollection.Add(Record12);
            GanttDataSourceCollection.Add(Record13);
            GanttDataSourceCollection.Add(Record14);
            GanttDataSourceCollection.Add(Record15);
            GanttDataSourceCollection.Add(Record16);
            GanttDataSourceCollection.Add(Record17);
            GanttDataSourceCollection.Add(Record18);
            GanttDataSourceCollection.Add(Record19);
            GanttDataSourceCollection.Add(Record20);

            return GanttDataSourceCollection;
        }
        public static List<TaskbarData> TaskbarTemplateData()
        {
            List<TaskbarData> GanttDataSourceCollection = new List<TaskbarData>();

            TaskbarData Record2 = new TaskbarData()
            {
                TaskId = 1,
                TaskName = "Oscar moments",
                StartDate = new DateTime(2025, 03, 05, 18, 0, 0),
                EndDate = new DateTime(2025, 03, 05, 18, 15, 0),
                Winner = "",
                Performance = "90th Academy awards kicks-off and Jimmy kimmel hosts the show"
            };
            TaskbarData Record3 = new TaskbarData()
            {
                TaskId = 2,
                TaskName = "Actor in a supporting role",
                StartDate = new DateTime(2025, 03, 05, 18, 16, 0),
                EndDate = new DateTime(2025, 03, 05, 18, 25, 0),
                Predecessor = "1",
                Winner = "Sam Rockwell",
                Movie = "Three Billboards Outside Ebbing, Missouri."
            };
            TaskbarData Record4 = new TaskbarData()
            {
                TaskId = 3,
                TaskName = "Hair and makeup",
                StartDate = new DateTime(2025, 03, 05, 18, 26, 0),
                EndDate = new DateTime(2025, 03, 05, 18, 32, 0),
                Predecessor = "2",
                Movie = "Darkest Hour"
            };
            TaskbarData Record5 = new TaskbarData()
            {
                TaskId = 4,
                TaskName = "Costume design",
                StartDate = new DateTime(2025, 03, 05, 18, 33, 0),
                EndDate = new DateTime(2025, 03, 05, 18, 40, 0),
                Predecessor = "3",
                Winner = "Mark Bridges",
                Movie = "Phantom Thread"
            };
            TaskbarData Record6 = new TaskbarData()
            {
                TaskId = 5,
                TaskName = "Documentary feature",
                StartDate = new DateTime(2025, 03, 05, 18, 41, 0),
                EndDate = new DateTime(2025, 03, 05, 18, 58, 0),
                Predecessor = "4",
                Winner = "Bryan Fogel",
                Movie = "Icarus"
            };
            TaskbarData Record7 = new TaskbarData()
            {
                TaskId = 6,
                TaskName = "Best sound editing and sound mixing",
                StartDate = new DateTime(2025, 03, 05, 18, 59, 0),
                EndDate = new DateTime(2025, 03, 05, 19, 10, 0),
                Predecessor = "5",
                Winner = "Richard King and Alex Gibson",
                Movie = "Dunkirk"
            };
            TaskbarData Record8 = new TaskbarData()
            {
                TaskId = 7,
                TaskName = "Production design",
                StartDate = new DateTime(2025, 03, 05, 19, 11, 0),
                EndDate = new DateTime(2025, 03, 05, 19, 15, 0),
                Predecessor = "6",
                Movie = "The Shape of Water"
            };
            TaskbarData Record9 = new TaskbarData()
            {
                TaskId = 8,
                TaskName = "Oscar performance",
                StartDate = new DateTime(2025, 03, 05, 19, 16, 0),
                EndDate = new DateTime(2025, 03, 05, 19, 23, 0),
                Predecessor = "7",
                Performance = "Second performance of the night is 'Remember Me' from Coco",
            };
            TaskbarData Record10 = new TaskbarData()
            {
                TaskId = 9,
                TaskName = "Best foreign language film goes",
                StartDate = new DateTime(2025, 03, 05, 19, 24, 0),
                EndDate = new DateTime(2025, 03, 05, 19, 29, 0),
                Predecessor = "8",
                Movie = "A Fantastic Woman"
            };
            TaskbarData Record11 = new TaskbarData()
            {
                TaskId = 10,
                TaskName = "Best supporting actress",
                StartDate = new DateTime(2025, 03, 05, 19, 30, 0),
                EndDate = new DateTime(2025, 03, 05, 19, 35, 0),
                Predecessor = "9",
                Winner = "Allison Janney",
                Movie = "I, Tonya"
            };
            TaskbarData Record12 = new TaskbarData()
            {
                TaskId = 11,
                TaskName = "Best animated short",
                StartDate = new DateTime(2025, 03, 05, 19, 36, 0),
                EndDate = new DateTime(2025, 03, 05, 19, 45, 0),
                Predecessor = "10",
                Winner = "Kobe Bryant",
                Movie = "Dear Basketball"
            };
            TaskbarData Record13 = new TaskbarData()
            {
                TaskId = 12,
                TaskName = "Award for best animated feature.",
                StartDate = new DateTime(2025, 03, 05, 19, 46, 0),
                EndDate = new DateTime(2025, 03, 05, 19, 52, 0),
                Predecessor = "11",
                Movie = "Coco"
            };
            TaskbarData Record14 = new TaskbarData()
            {
                TaskId = 13,
                TaskName = "Best visual effects.",
                StartDate = new DateTime(2025, 03, 05, 19, 53, 0),
                EndDate = new DateTime(2025, 03, 05, 19, 56, 0),
                Predecessor = "12",
                Movie = "Blade Runner 2049"
            };
            TaskbarData Record15 = new TaskbarData()
            {
                TaskId = 14,
                TaskName = "Achievement in film editing",
                StartDate = new DateTime(2025, 03, 05, 19, 57, 0),
                EndDate = new DateTime(2025, 03, 05, 19, 59, 0),
                Predecessor = "13",
                Movie = "Dunkirk",
            };
            TaskbarData Record16 = new TaskbarData()
            {
                TaskId = 15,
                TaskName = "Oscar moments",
                StartDate = new DateTime(2025, 03, 05, 20, 0, 0),
                EndDate = new DateTime(2025, 03, 05, 20, 09, 0),
                Predecessor = "14",
                Performance = "Jimmy Kimmel surprises moviegoers along with celebrities"
            };
            TaskbarData Record17 = new TaskbarData()
            {
                TaskId = 16,
                TaskName = "Best documentary short",
                StartDate = new DateTime(2025, 03, 05, 20, 10, 0),
                EndDate = new DateTime(2025, 03, 05, 20, 12, 0),
                Predecessor = "15",
                Movie = "Heaven is a traffic jam on the 405"
            };
            TaskbarData Record18 = new TaskbarData()
            {
                TaskId = 17,
                TaskName = "Best live action short film",
                StartDate = new DateTime(2025, 03, 05, 20, 13, 0),
                EndDate = new DateTime(2025, 03, 05, 20, 15, 0),
                Predecessor = "16",
                Movie = "The Silent Child"
            };
            TaskbarData Record19 = new TaskbarData()
            {
                TaskId = 18,
                TaskName = "Oscar performance",
                StartDate = new DateTime(2025, 03, 05, 20, 0, 0),
                EndDate = new DateTime(2025, 03, 05, 20, 09, 0),
                Predecessor = "17",
                Performance = "Jimmy Kimmel surprCommon and Andra Day performs 'Stand Up for Something' by 'Marshall'"
            };
            TaskbarData Record20 = new TaskbarData()
            {
                TaskId = 19,
                TaskName = "Oscar moments",
                StartDate = new DateTime(2025, 03, 05, 20, 26, 0),
                EndDate = new DateTime(2025, 03, 05, 20, 29, 0),
                Predecessor = "18",
                Performance = "The oscars are showcasing the #MeToo and #TimesUp movements with a montage and interviews with actors and filmmakers"
            };
            TaskbarData Record21 = new TaskbarData()
            {
                TaskId = 20,
                TaskName = "Oscar for best adapted screenplay",
                StartDate = new DateTime(2025, 03, 05, 20, 30, 0),
                EndDate = new DateTime(2025, 03, 05, 20, 35, 0),
                Predecessor = "19",
                Winner = "James Ivory",
                Movie = "Call Me By Your Name"
            };
            TaskbarData Record22 = new TaskbarData()
            {
                TaskId = 21,
                TaskName = "Oscar for best original screenplay",
                StartDate = new DateTime(2025, 03, 05, 20, 36, 0),
                EndDate = new DateTime(2025, 03, 05, 20, 44, 0),
                Predecessor = "20",
                Winner = "Jordan Peele",
                Movie = "Get Out"
            };
            TaskbarData Record23 = new TaskbarData()
            {
                TaskId = 22,
                TaskName = "Oscar moments",
                StartDate = new DateTime(2025, 03, 05, 20, 40, 0),
                EndDate = new DateTime(2025, 03, 05, 20, 45, 0),
                Predecessor = "21",
                Performance = "Who’s trending on Twitter at the Oscars? Actors Timothée Chalamet, Chadwick Boseman,Tom Holland, Lupita Nyong’o and Adam Rippon."
            };
            TaskbarData Record24 = new TaskbarData()
            {
                TaskId = 23,
                TaskName = "Best cinematography",
                StartDate = new DateTime(2025, 03, 05, 20, 46, 0),
                EndDate = new DateTime(2025, 03, 05, 20, 48, 0),
                Predecessor = "22",
                Winner = "Roger A. Deakins",
                Movie = "Blade Runner 2049"
            };

            TaskbarData Record25 = new TaskbarData()
            {
                TaskId = 24,
                TaskName = "Oscar performance",
                StartDate = new DateTime(2025, 03, 05, 20, 49, 0),
                EndDate = new DateTime(2025, 03, 05, 20, 54, 0),
                Predecessor = "23",
                Performance = "Keala Settle performs the nominated song 'This is Me' from 'The Greatest Showman'."
            };
            TaskbarData Record26 = new TaskbarData()
            {
                TaskId = 25,
                TaskName = "Best original score",
                StartDate = new DateTime(2025, 03, 05, 20, 55, 0),
                EndDate = new DateTime(2025, 03, 05, 20, 59, 0),
                Predecessor = "24",
                Movie = "The Shape of Water"
            };
            TaskbarData Record27 = new TaskbarData()
            {
                TaskId = 26,
                TaskName = "Award for original song",
                StartDate = new DateTime(2025, 03, 05, 21, 0, 0),
                EndDate = new DateTime(2025, 03, 05, 21, 07, 0),
                Predecessor = "25",
                Winner = "Remember Me",
                Movie = "Coco"
            };
            TaskbarData Record28 = new TaskbarData()
            {
                TaskId = 27,
                TaskName = "Oscar moments",
                StartDate = new DateTime(2025, 03, 05, 21, 05, 0),
                EndDate = new DateTime(2025, 03, 05, 21, 11, 0),
                Predecessor = "26",
                Performance = "Time to pay tribute to those in the cinema world we lost last year"
            };
            TaskbarData Record29 = new TaskbarData()
            {
                TaskId = 28,
                TaskName = "Oscar for best director",
                StartDate = new DateTime(2025, 03, 05, 21, 12, 0),
                EndDate = new DateTime(2025, 03, 05, 21, 19, 0),
                Predecessor = "27",
                Winner = "Guillermo del Toro",
                Movie = "The Shape of Water"
            };
            TaskbarData Record30 = new TaskbarData()
            {
                TaskId = 29,
                TaskName = "Best actor in a leading role",
                StartDate = new DateTime(2025, 03, 05, 21, 20, 0),
                EndDate = new DateTime(2025, 03, 05, 21, 29, 0),
                Predecessor = "28",
                Winner = "Gary Oldman",
                Movie = "The Shape of Water"
            };
            TaskbarData Record31 = new TaskbarData()
            {
                TaskId = 30,
                TaskName = "Best leading actress",
                StartDate = new DateTime(2025, 03, 05, 21, 30, 0),
                EndDate = new DateTime(2025, 03, 05, 21, 44, 0),
                Predecessor = "29",
                Winner = "Frances McDormand",
                Movie = "Three Billboards Outside Ebbing, Missouri"
            };
            TaskbarData Record32 = new TaskbarData()
            {
                TaskId = 31,
                TaskName = "Oscar for best picture.",
                StartDate = new DateTime(2025, 03, 05, 21, 20, 0),
                EndDate = new DateTime(2025, 03, 05, 21, 29, 0),
                Predecessor = "30",
                Movie = "The Shape of Water"
            };
            TaskbarData Record33 = new TaskbarData()
            {
                TaskId = 32,
                TaskName = "90th Academy awards wind-up",
                StartDate = new DateTime(2025, 03, 05, 21, 30, 0),
                EndDate = new DateTime(2025, 03, 05, 21, 30, 0),
                Predecessor = "31",
                Duration = 0,
                Performance = "90th Academy awards wind-up"
            };


            GanttDataSourceCollection.Add(Record2);
            GanttDataSourceCollection.Add(Record3);
            GanttDataSourceCollection.Add(Record4);
            GanttDataSourceCollection.Add(Record5);
            GanttDataSourceCollection.Add(Record6);
            GanttDataSourceCollection.Add(Record7);
            GanttDataSourceCollection.Add(Record8);
            GanttDataSourceCollection.Add(Record9);
            GanttDataSourceCollection.Add(Record10);
            GanttDataSourceCollection.Add(Record11);
            GanttDataSourceCollection.Add(Record12);
            GanttDataSourceCollection.Add(Record13);
            GanttDataSourceCollection.Add(Record14);
            GanttDataSourceCollection.Add(Record15);
            GanttDataSourceCollection.Add(Record16);
            GanttDataSourceCollection.Add(Record17);
            GanttDataSourceCollection.Add(Record18);
            GanttDataSourceCollection.Add(Record19);
            GanttDataSourceCollection.Add(Record20);
            GanttDataSourceCollection.Add(Record21);
            GanttDataSourceCollection.Add(Record22);
            GanttDataSourceCollection.Add(Record23);
            GanttDataSourceCollection.Add(Record24);
            GanttDataSourceCollection.Add(Record25);
            GanttDataSourceCollection.Add(Record26);
            GanttDataSourceCollection.Add(Record27);
            GanttDataSourceCollection.Add(Record28);
            GanttDataSourceCollection.Add(Record29);
            GanttDataSourceCollection.Add(Record30);
            GanttDataSourceCollection.Add(Record31);
            GanttDataSourceCollection.Add(Record32);
            GanttDataSourceCollection.Add(Record33);
            return GanttDataSourceCollection;
        }
        public static List<GanttDataSource> FilteredData()
        {
            List<GanttDataSource> GanttDataSourceCollection = new List<GanttDataSource>();
            GanttDataSource Record1 = new GanttDataSource()
            {
                TaskId = 1,
                TaskName = "Launch and flight to lunar orbit",
                StartDate = new DateTime(2025, 07, 16),
                SubTasks = new List<GanttDataSource>(),
            };
            GanttDataSource Record1Child1 = new GanttDataSource()
            {
                TaskId = 2,
                TaskName = "Apollo 11 blasts off from launch pad",
                StartDate = new DateTime(2025, 07, 16, 3, 32, 0),
                EndDate = new DateTime(2025, 07, 16, 3, 32, 0),
                Duration = 0
            };
            GanttDataSource Record1Child2 = new GanttDataSource()
            {
                TaskId = 3,
                TaskName = "Entry to earth’s orbit",
                StartDate = new DateTime(2025, 07, 16, 3, 32, 0),
                EndDate = new DateTime(2025, 07, 16, 3, 44, 0),
                Predecessor = "2"
            };
            GanttDataSource Record1Child3 = new GanttDataSource()
            {
                TaskId = 4,
                TaskName = "Travelling in earth’s orbit",
                StartDate = new DateTime(2025, 07, 16, 3, 44, 0),
                EndDate = new DateTime(2025, 07, 16, 4, 22, 13),
                Predecessor = "3"
            };
            GanttDataSource Record1Child4 = new GanttDataSource()
            {
                TaskId = 5,
                TaskName = "Trajectory change toward the Moon",
                StartDate = new DateTime(2025, 07, 16, 4, 22, 13),
                EndDate = new DateTime(2025, 07, 16, 4, 52, 0),
                Predecessor = "4"
            };
            GanttDataSource Record1Child5 = new GanttDataSource()
            {
                TaskId = 6,
                TaskName = "extraction maneuver performed",
                StartDate = new DateTime(2025, 07, 16, 4, 52, 0),
                EndDate = new DateTime(2025, 07, 16, 4, 52, 0),
                Predecessor = "5"
            };
            GanttDataSource Record1Child6 = new GanttDataSource()
            {
                TaskId = 7,
                TaskName = "Travelling toward moon and entering into lunar orbit",
                StartDate = new DateTime(2025, 07, 16, 4, 52, 0),
                EndDate = new DateTime(2025, 07, 16, 16, 21, 50),
                Predecessor = "6"
            };
            GanttDataSource Record1Child7 = new GanttDataSource()
            {
                TaskId = 8,
                TaskName = "Midcourse correction, sharpening the course and testing the engine",
                StartDate = new DateTime(2025, 07, 16, 23, 22, 0),
                EndDate = new DateTime(2025, 07, 17, 5, 21, 50)
            };
            GanttDataSource Record1Child8 = new GanttDataSource()
            {
                TaskId = 9,
                TaskName = "Reached half the distance spanning between earth and moon",
                StartDate = new DateTime(2025, 07, 17, 5, 22, 0),
                EndDate = new DateTime(2025, 07, 17, 08, 0, 50)
            };
            GanttDataSource Record1Child9 = new GanttDataSource()
            {
                TaskId = 10,
                TaskName = "Reached 3/4th distance spanning between earth and moon",
                StartDate = new DateTime(2025, 07, 17, 20, 02, 0),
                EndDate = new DateTime(2025, 07, 18, 16, 21, 50)
            };
            GanttDataSource Record1Child10 = new GanttDataSource()
            {
                TaskId = 11,
                TaskName = "Reached distance 45000 miles from moon",
                StartDate = new DateTime(2025, 07, 18, 23, 20, 0),
                EndDate = new DateTime(2025, 07, 19, 17, 21, 0)
            };

            Record1.SubTasks.Add(Record1Child1);
            Record1.SubTasks.Add(Record1Child2);
            Record1.SubTasks.Add(Record1Child3);
            Record1.SubTasks.Add(Record1Child4);
            Record1.SubTasks.Add(Record1Child5);
            Record1.SubTasks.Add(Record1Child6);
            Record1.SubTasks.Add(Record1Child7);
            Record1.SubTasks.Add(Record1Child8);
            Record1.SubTasks.Add(Record1Child9);
            Record1.SubTasks.Add(Record1Child10);

            GanttDataSource Record2 = new GanttDataSource()
            {
                TaskId = 12,
                TaskName = "Lunar descent",
                StartDate = new DateTime(2025, 07, 19, 17, 21, 50),
                SubTasks = new List<GanttDataSource>(),
            };
            GanttDataSource Record2Child1 = new GanttDataSource()
            {
                TaskId = 13,
                TaskName = "Lunar orbiting (30 orbits)",
                StartDate = new DateTime(2025, 07, 19, 17, 21, 50),
                EndDate = new DateTime(2025, 07, 20, 12, 52, 0),
                Predecessor = "11"
            };
            GanttDataSource Record2Child2 = new GanttDataSource()
            {
                TaskId = 14,
                TaskName = "Landing site identified",
                StartDate = new DateTime(2025, 07, 20, 12, 52, 0),
                EndDate = new DateTime(2025, 07, 20, 12, 52, 0),
                Predecessor = "13"
            };
            GanttDataSource Record2Child3 = new GanttDataSource()
            {
                TaskId = 15,
                TaskName = "Eagle separated from Columbia",
                StartDate = new DateTime(2025, 07, 20, 17, 44, 0),
                EndDate = new DateTime(2025, 07, 20, 17, 44, 0)
            };
            GanttDataSource Record2Child4 = new GanttDataSource()
            {
                TaskId = 16,
                TaskName = "Eagle’s decent to Moon",
                StartDate = new DateTime(2025, 07, 20, 17, 44, 0),
                EndDate = new DateTime(2025, 07, 20, 20, 16, 40)
            };

            Record2.SubTasks.Add(Record2Child1);
            Record2.SubTasks.Add(Record2Child2);
            Record2.SubTasks.Add(Record2Child3);
            Record2.SubTasks.Add(Record2Child4);

            GanttDataSource Record3 = new GanttDataSource()
            {
                TaskId = 17,
                TaskName = "Landing",
                StartDate = new DateTime(2025, 07, 20, 20, 17, 40),
                SubTasks = new List<GanttDataSource>(),
            };
            GanttDataSource Record3Child1 = new GanttDataSource()
            {
                TaskId = 18,
                TaskName = "Eagle’s touch down",
                StartDate = new DateTime(2025, 07, 20, 20, 17, 40),
                EndDate = new DateTime(2025, 07, 20, 20, 17, 40)
            };
            GanttDataSource Record3Child2 = new GanttDataSource()
            {
                TaskId = 19,
                TaskName = "Radio communication and Performing post landing checklist",
                StartDate = new DateTime(2025, 07, 20, 20, 17, 40),
                EndDate = new DateTime(2025, 07, 20, 23, 43, 0)
            };
            GanttDataSource Record3Child3 = new GanttDataSource()
            {
                TaskId = 20,
                TaskName = "Preparations for EVA (Extra Vehicular Activity)",
                StartDate = new DateTime(2025, 07, 20, 23, 43, 0),
                EndDate = new DateTime(2025, 07, 21, 2, 39, 33)
            };
            GanttDataSource Record3Child4 = new GanttDataSource()
            {
                TaskId = 21,
                TaskName = "Hatch open and climbing down the moon",
                StartDate = new DateTime(2025, 07, 21, 2, 39, 33),
                EndDate = new DateTime(2025, 07, 21, 2, 56, 15)
            };
            GanttDataSource Record3Child5 = new GanttDataSource()
            {
                TaskId = 22,
                TaskName = "Armstrong stepped down on the moon",
                StartDate = new DateTime(2025, 07, 21, 2, 56, 15),
                EndDate = new DateTime(2025, 07, 21, 3, 11, 0)
            };
            Record3.SubTasks.Add(Record3Child1);
            Record3.SubTasks.Add(Record3Child2);
            Record3.SubTasks.Add(Record3Child3);
            Record3.SubTasks.Add(Record3Child4);
            Record3.SubTasks.Add(Record3Child5);

            GanttDataSource Record4 = new GanttDataSource()
            {
                TaskId = 23,
                TaskName = "Lunar surface operations",
                StartDate = new DateTime(2025, 07, 21, 2, 56, 15),
                SubTasks = new List<GanttDataSource>(),
            };
            GanttDataSource Record4Child1 = new GanttDataSource()
            {
                TaskId = 24,
                TaskName = "Soil sample collections",
                StartDate = new DateTime(2025, 07, 21, 2, 56, 15),
                EndDate = new DateTime(2025, 07, 21, 3, 11, 0)
            };
            GanttDataSource Record4Child2 = new GanttDataSource()
            {
                TaskId = 25,
                TaskName = "Aldrin joined Armstrong",
                StartDate = new DateTime(2025, 07, 21, 3, 11, 0),
                EndDate = new DateTime(2025, 07, 21, 3, 41, 0)
            };
            GanttDataSource Record4Child3 = new GanttDataSource()
            {
                TaskId = 26,
                TaskName = "planted the Lunar Flag Assembly",
                StartDate = new DateTime(2025, 07, 21, 3, 41, 0),
                EndDate = new DateTime(2025, 07, 21, 3, 46, 0)
            };
            GanttDataSource Record4Child4 = new GanttDataSource()
            {
                TaskId = 27,
                TaskName = "President Richard Nixon’s telephone-radio transmission",
                StartDate = new DateTime(2025, 07, 21, 3, 48, 0),
                EndDate = new DateTime(2025, 07, 21, 3, 51, 0)
            };
            GanttDataSource Record4Child5 = new GanttDataSource()
            {
                TaskId = 28,
                TaskName = "Collect rock samples, photos and other mission controls",
                StartDate = new DateTime(2025, 07, 21, 3, 52, 0),
                EndDate = new DateTime(2025, 07, 21, 4, 50, 0)
            };
            Record4.SubTasks.Add(Record4Child1);
            Record4.SubTasks.Add(Record4Child2);
            Record4.SubTasks.Add(Record4Child3);
            Record4.SubTasks.Add(Record4Child4);
            Record4.SubTasks.Add(Record4Child5);
            GanttDataSource Record5 = new GanttDataSource()
            {
                TaskId = 29,
                TaskName = "Lunar ascent",
                StartDate = new DateTime(2025, 07, 21, 4, 51, 0),
                SubTasks = new List<GanttDataSource>(),
            };
            GanttDataSource Record5Child1 = new GanttDataSource()
            {
                TaskId = 30,
                TaskName = "Climbing the eagle to ascent",
                StartDate = new DateTime(2025, 07, 21, 4, 51, 0),
                EndDate = new DateTime(2025, 07, 21, 5, 0, 0)
            };
            GanttDataSource Record5Child2 = new GanttDataSource()
            {
                TaskId = 31,
                TaskName = "Hatch closing",
                StartDate = new DateTime(2025, 07, 21, 5, 1, 0),
                EndDate = new DateTime(2025, 07, 21, 5, 1, 0)
            };
            GanttDataSource Record5Child3 = new GanttDataSource()
            {
                TaskId = 32,
                TaskName = "Final housekeeping",
                StartDate = new DateTime(2025, 07, 21, 5, 2, 0),
                EndDate = new DateTime(2025, 07, 21, 8, 0, 0)
            };
            GanttDataSource Record5Child4 = new GanttDataSource()
            {
                TaskId = 33,
                TaskName = "Resting of astronauts",
                StartDate = new DateTime(2025, 07, 21, 8, 0, 0),
                EndDate = new DateTime(2025, 07, 21, 15, 0, 0)
            };
            GanttDataSource Record5Child5 = new GanttDataSource()
            {
                TaskId = 34,
                TaskName = "Preparation for lift off and Ascent engine started",
                StartDate = new DateTime(2025, 07, 21, 15, 0, 0),
                EndDate = new DateTime(2025, 07, 21, 17, 54, 0)
            };
            GanttDataSource Record5Child6 = new GanttDataSource()
            {
                TaskId = 35,
                TaskName = "Eagle lifted off",
                StartDate = new DateTime(2025, 07, 21, 17, 54, 0),
                EndDate = new DateTime(2025, 07, 21, 21, 23, 0)
            };
            GanttDataSource Record5Child7 = new GanttDataSource()
            {
                TaskId = 36,
                TaskName = "Eagle’s travel toward Columbia",
                StartDate = new DateTime(2025, 07, 21, 21, 24, 0),
                EndDate = new DateTime(2025, 07, 21, 21, 35, 0)
            };
            Record5.SubTasks.Add(Record5Child1);
            Record5.SubTasks.Add(Record5Child2);
            Record5.SubTasks.Add(Record5Child3);
            Record5.SubTasks.Add(Record5Child4);
            Record5.SubTasks.Add(Record5Child5);
            Record5.SubTasks.Add(Record5Child6);
            Record5.SubTasks.Add(Record5Child7);

            GanttDataSource Record6 = new GanttDataSource()
            {
                TaskId = 37,
                TaskName = "Return",
                StartDate = new DateTime(2025, 07, 21, 21, 24, 0),
                SubTasks = new List<GanttDataSource>(),
            };
            GanttDataSource Record6Child1 = new GanttDataSource()
            {
                TaskId = 38,
                TaskName = "Eagle docked with Columbia",
                StartDate = new DateTime(2025, 07, 16, 21, 24, 0),
                EndDate = new DateTime(2025, 07, 16, 21, 35, 0)
            };
            GanttDataSource Record6Child2 = new GanttDataSource()
            {
                TaskId = 39,
                TaskName = "Eagle’s ascent stage jettisoned into lunar orbit",
                StartDate = new DateTime(2025, 07, 21, 21, 35, 0),
                EndDate = new DateTime(2025, 07, 21, 23, 41, 0)
            };
            Record6.SubTasks.Add(Record6Child1);
            Record6.SubTasks.Add(Record6Child2);
            GanttDataSource Record7 = new GanttDataSource()
            {
                TaskId = 40,
                TaskName = "Decent toward earth  and splashdown",
                StartDate = new DateTime(2025, 07, 21),
                SubTasks = new List<GanttDataSource>(),
            };
            GanttDataSource Record7Child1 = new GanttDataSource()
            {
                TaskId = 41,
                TaskName = "Spacecraft reaches 1/4th distance spanning between moon and earth",
                StartDate = new DateTime(2025, 07, 21, 23, 50, 0),
                EndDate = new DateTime(2025, 07, 22, 16, 40, 0)
            };
            GanttDataSource Record7Child2 = new GanttDataSource()
            {
                TaskId = 42,
                TaskName = "Spacecraft travels to midway point of journey",
                StartDate = new DateTime(2025, 07, 22, 16, 0, 0),
                EndDate = new DateTime(2025, 07, 23, 16, 0, 0)
            };
            GanttDataSource Record7Child3 = new GanttDataSource()
            {
                TaskId = 43,
                TaskName = "Spacecraft travels to 3/4th point of journey",
                StartDate = new DateTime(2025, 07, 23, 16, 40, 0),
                EndDate = new DateTime(2025, 07, 24, 10, 0, 0)
            };
            GanttDataSource Record7Child4 = new GanttDataSource()
            {
                TaskId = 44,
                TaskName = "Crew prepares for splashdown",
                StartDate = new DateTime(2025, 07, 24, 11, 47, 0),
                EndDate = new DateTime(2025, 07, 24, 16, 20, 0)
            };
            GanttDataSource Record7Child5 = new GanttDataSource()
            {
                TaskId = 45,
                TaskName = "Command and service modules separates",
                StartDate = new DateTime(2025, 07, 24, 16, 20, 0),
                EndDate = new DateTime(2025, 07, 24, 16, 35, 0)
            };
            GanttDataSource Record7Child6 = new GanttDataSource()
            {
                TaskId = 46,
                TaskName = "Command module re-enters the Earth’s atmosphere",
                StartDate = new DateTime(2025, 07, 24, 16, 35, 0),
                EndDate = new DateTime(2025, 07, 24, 16, 50, 0)
            };
            GanttDataSource Record7Child7 = new GanttDataSource()
            {
                TaskId = 47,
                TaskName = "Spacecraft splashes near USS hornet",
                StartDate = new DateTime(2025, 07, 24, 16, 51, 0),
                EndDate = new DateTime(2025, 07, 24, 16, 51, 0)
            };

            Record7.SubTasks.Add(Record7Child1);
            Record7.SubTasks.Add(Record7Child2);
            Record7.SubTasks.Add(Record7Child3);
            Record7.SubTasks.Add(Record7Child4);
            Record7.SubTasks.Add(Record7Child5);
            Record7.SubTasks.Add(Record7Child6);
            Record7.SubTasks.Add(Record7Child7);

            GanttDataSourceCollection.Add(Record1);
            GanttDataSourceCollection.Add(Record2);
            GanttDataSourceCollection.Add(Record3);
            GanttDataSourceCollection.Add(Record4);
            GanttDataSourceCollection.Add(Record5);
            GanttDataSourceCollection.Add(Record6);
            GanttDataSourceCollection.Add(Record7);
            return GanttDataSourceCollection;
        }
        public static List<GanttDataSource> UnscheduledData()
        {
            List<GanttDataSource> ganttData = new List<GanttDataSource>();

            GanttDataSource record1 = new GanttDataSource()
            {
                TaskId = 1,
                TaskName = "Task 1",
                StartDate = new DateTime(2025, 01, 03),
                EndDate = new DateTime(2025, 01, 08),
                Duration = 5,
                TaskType = ""
            };
            GanttDataSource record2 = new GanttDataSource()
            {
                TaskId = 2,
                TaskName = "Task 2",
                Duration = 5,
                TaskType = "Task with duration only"
            };
            GanttDataSource record3 = new GanttDataSource()
            {
                TaskId = 3,
                TaskName = "Task 3",
                StartDate = new DateTime(2025, 01, 03),
                TaskType = "Task with start date only"
            };
            GanttDataSource record4 = new GanttDataSource()
            {
                TaskId = 4,
                TaskName = "Task 4",
                EndDate = new DateTime(2025, 01, 08),
                TaskType = "Task with end date only"
            };
            GanttDataSource record5 = new GanttDataSource()
            {
                TaskId = 5,
                TaskName = "Task 5",
                StartDate = new DateTime(2025, 01, 09),
                Duration = 4,
                TaskType = ""
            };
            GanttDataSource record6 = new GanttDataSource()
            {
                TaskId = 6,
                TaskName = "Task 6",
                Duration = 3,
                TaskType = "Task with duration only"
            };
            GanttDataSource record7 = new GanttDataSource()
            {
                TaskId = 7,
                TaskName = "Task 7",
                StartDate = new DateTime(2025, 01, 14),
                TaskType = "Task with start date only"
            };
            GanttDataSource record8 = new GanttDataSource()
            {
                TaskId = 8,
                TaskName = "Task 8",
                EndDate = new DateTime(2025, 01, 17),
                Duration = 3,
                TaskType = "Task with end date only"
            };
            GanttDataSource record9 = new GanttDataSource()
            {
                TaskId = 9,
                TaskName = "Task 9",
                StartDate = new DateTime(2025, 01, 18),
                Duration = 5,
                TaskType = ""
            };
            GanttDataSource record10 = new GanttDataSource()
            {
                TaskId = 10,
                TaskName = "Task 10",
                Duration = 4,
                TaskType = "Task with duration only"
            };
            GanttDataSource record11 = new GanttDataSource()
            {
                TaskId = 11,
                TaskName = "Task 11",
                StartDate = new DateTime(2025, 01, 24),
                TaskType = "Task with start date only"
            };
            GanttDataSource record12 = new GanttDataSource()
            {
                TaskId = 12,
                TaskName = "Task 12",
                EndDate = new DateTime(2025, 01, 30),
                Duration = 6,
                TaskType = "Task with end date only"
            };
            GanttDataSource record13 = new GanttDataSource()
            {
                TaskId = 13,
                TaskName = "Task 13",
                StartDate = new DateTime(2025, 01, 31),
                Duration = 4,
                TaskType = ""
            };
            GanttDataSource record14 = new GanttDataSource()
            {
                TaskId = 14,
                TaskName = "Task 14",
                Duration = 5,
                TaskType = "Task with duration only"
            };
            GanttDataSource record15 = new GanttDataSource()
            {
                TaskId = 15,
                TaskName = "Task 15",
                StartDate = new DateTime(2025, 02, 05),
                TaskType = "Task with start date only"
            };

            ganttData.Add(record1);
            ganttData.Add(record2);
            ganttData.Add(record3);
            ganttData.Add(record4);
            ganttData.Add(record5);
            ganttData.Add(record6);
            ganttData.Add(record7);
            ganttData.Add(record8);
            ganttData.Add(record9);
            ganttData.Add(record10);
            ganttData.Add(record11);
            ganttData.Add(record12);
            ganttData.Add(record13);
            ganttData.Add(record14);
            ganttData.Add(record15);

            return ganttData;
        }

        public static List<GanttDataSource> SelfData()
        {
            List<GanttDataSource> GanttDataSourceCollection = new List<GanttDataSource>();

            GanttDataSource Record1 = new GanttDataSource()
            {
                TaskId = 1,
                TaskName = "Project schedule",
                StartDate = new DateTime(2025, 02, 04),
                EndDate = new DateTime(2025, 03, 10)
            };
            GanttDataSource Record2 = new GanttDataSource()
            {
                TaskId = 2,
                TaskName = "Planning",
                StartDate = new DateTime(2025, 02, 04),
                EndDate = new DateTime(2025, 02, 10),
                ParentID = 1
            };
            GanttDataSource Record3 = new GanttDataSource()
            {
                TaskId = 3,
                TaskName = "Plan timeline",
                StartDate = new DateTime(2025, 02, 04),
                EndDate = new DateTime(2025, 02, 10),
                Duration = 6,
                Progress = 60,
                ParentID = 2
            };
            GanttDataSource Record4 = new GanttDataSource()
            {
                TaskId = 4,
                TaskName = "Plan budget",
                StartDate = new DateTime(2025, 02, 04),
                EndDate = new DateTime(2025, 02, 10),
                Duration = 6,
                Progress = 90,
                ParentID = 2
            };
            GanttDataSource Record5 = new GanttDataSource()
            {
                TaskId = 5,
                TaskName = "Allocate resources",
                StartDate = new DateTime(2025, 02, 04),
                EndDate = new DateTime(2025, 02, 10),
                Duration = 6,
                Progress = 75,
                ParentID = 2
            };
            GanttDataSource Record6 = new GanttDataSource()
            {
                TaskId = 6,
                TaskName = "Planning complete",
                StartDate = new DateTime(2025, 02, 06),
                EndDate = new DateTime(2025, 02, 10),
                Duration = 0,
                Predecessor = "3FS,4FS,5FS",
                ParentID = 2
            };
            GanttDataSource Record7 = new GanttDataSource()
            {
                TaskId = 7,
                TaskName = "Design",
                StartDate = new DateTime(2025, 02, 13),
                EndDate = new DateTime(2025, 02, 17),
                ParentID = 1
            };
            GanttDataSource Record8 = new GanttDataSource()
            {
                TaskId = 8,
                TaskName = "Software specification",
                StartDate = new DateTime(2025, 02, 13),
                EndDate = new DateTime(2025, 02, 15),
                Duration = 3,
                Progress = 60,
                Predecessor = "6FS",
                ParentID = 7
            };
            GanttDataSource Record9 = new GanttDataSource()
            {
                TaskId = 9,
                TaskName = "Develop prototype",
                StartDate = new DateTime(2025, 02, 13),
                EndDate = new DateTime(2025, 02, 15),
                Duration = 3,
                Progress = 100,
                Predecessor = "6FS",
                ParentID = 7
            };
            GanttDataSource Record10 = new GanttDataSource()
            {
                TaskId = 10,
                TaskName = "Get approval from customer",
                StartDate = new DateTime(2025, 02, 16),
                EndDate = new DateTime(2025, 02, 17),
                Duration = 2,
                Progress = 100,
                Predecessor = "9FS",
                ParentID = 7
            };
            GanttDataSource Record11 = new GanttDataSource()
            {
                TaskId = 11,
                TaskName = "Design complete",
                StartDate = new DateTime(2025, 02, 17),
                EndDate = new DateTime(2025, 02, 17),
                Duration = 0,
                Predecessor = "10FS",
                ParentID = 7
            };
            GanttDataSource Record12 = new GanttDataSource()
            {
                TaskId = 12,
                TaskName = "Implementation",
                StartDate = new DateTime(2025, 02, 18),
                EndDate = new DateTime(2025, 02, 25),
                ParentID = 1
            };
            GanttDataSource Record13 = new GanttDataSource()
            {
                TaskId = 13,
                TaskName = "Develop core modules",
                StartDate = new DateTime(2025, 02, 18),
                EndDate = new DateTime(2025, 02, 22),
                Duration = 5,
                Progress = 80,
                Predecessor = "11FS",
                ParentID = 12
            };
            GanttDataSource Record14 = new GanttDataSource()
            {
                TaskId = 14,
                TaskName = "Integrate modules",
                StartDate = new DateTime(2025, 02, 19),
                EndDate = new DateTime(2025, 02, 23),
                Duration = 5,
                Progress = 70,
                Predecessor = "13FS",
                ParentID = 12
            };
            GanttDataSource Record15 = new GanttDataSource()
            {
                TaskId = 15,
                TaskName = "Implementation complete",
                StartDate = new DateTime(2025, 02, 25),
                EndDate = new DateTime(2025, 02, 25),
                Duration = 0,
                Predecessor = "14FS",
                ParentID = 12
            };
            GanttDataSource Record16 = new GanttDataSource()
            {
                TaskId = 16,
                TaskName = "Testing",
                StartDate = new DateTime(2025, 02, 26),
                EndDate = new DateTime(2025, 03, 02),
                ParentID = 1
            };
            GanttDataSource Record17 = new GanttDataSource()
            {
                TaskId = 17,
                TaskName = "Unit testing",
                StartDate = new DateTime(2025, 02, 26),
                EndDate = new DateTime(2025, 02, 28),
                Duration = 3,
                Progress = 50,
                Predecessor = "15FS",
                ParentID = 16
            };
            GanttDataSource Record18 = new GanttDataSource()
            {
                TaskId = 18,
                TaskName = "Integration testing",
                StartDate = new DateTime(2025, 02, 27),
                EndDate = new DateTime(2025, 03, 01),
                Duration = 4,
                Progress = 40,
                Predecessor = "17FS",
                ParentID = 16
            };
            GanttDataSource Record19 = new GanttDataSource()
            {
                TaskId = 19,
                TaskName = "Test report",
                StartDate = new DateTime(2025, 03, 02),
                EndDate = new DateTime(2025, 03, 02),
                Duration = 0,
                Predecessor = "18FS",
                ParentID = 16
            };
            GanttDataSource Record20 = new GanttDataSource()
            {
                TaskId = 20,
                TaskName = "Deployment",
                StartDate = new DateTime(2025, 03, 03),
                EndDate = new DateTime(2025, 03, 06),
                ParentID = 1
            };
            GanttDataSource Record21 = new GanttDataSource()
            {
                TaskId = 21,
                TaskName = "Configure environment",
                StartDate = new DateTime(2025, 03, 03),
                EndDate = new DateTime(2025, 03, 04),
                Duration = 2,
                Progress = 30,
                Predecessor = "19FS",
                ParentID = 20
            };
            GanttDataSource Record22 = new GanttDataSource()
            {
                TaskId = 22,
                TaskName = "Deploy application",
                StartDate = new DateTime(2025, 03, 04),
                EndDate = new DateTime(2025, 03, 05),
                Duration = 2,
                Progress = 20,
                Predecessor = "21FS",
                ParentID = 20
            };
            GanttDataSource Record23 = new GanttDataSource()
            {
                TaskId = 23,
                TaskName = "Deployment verification",
                StartDate = new DateTime(2025, 03, 06),
                EndDate = new DateTime(2025, 03, 06),
                Duration = 0,
                Predecessor = "22FS",
                ParentID = 20
            };
            GanttDataSource Record24 = new GanttDataSource()
            {
                TaskId = 24,
                TaskName = "Client review",
                StartDate = new DateTime(2025, 03, 07),
                EndDate = new DateTime(2025, 03, 09),
                Duration = 3,
                Progress = 10,
                Predecessor = "23FS",
                ParentID = 1
            };
            GanttDataSource Record25 = new GanttDataSource()
            {
                TaskId = 25,
                TaskName = "Project handover",
                StartDate = new DateTime(2025, 03, 10),
                EndDate = new DateTime(2025, 03, 10),
                Duration = 0,
                Predecessor = "24FS",
                ParentID = 1
            };

            GanttDataSourceCollection.Add(Record1);
            GanttDataSourceCollection.Add(Record2);
            GanttDataSourceCollection.Add(Record3);
            GanttDataSourceCollection.Add(Record4);
            GanttDataSourceCollection.Add(Record5);
            GanttDataSourceCollection.Add(Record6);
            GanttDataSourceCollection.Add(Record7);
            GanttDataSourceCollection.Add(Record8);
            GanttDataSourceCollection.Add(Record9);
            GanttDataSourceCollection.Add(Record10);
            GanttDataSourceCollection.Add(Record11);
            GanttDataSourceCollection.Add(Record12);
            GanttDataSourceCollection.Add(Record13);
            GanttDataSourceCollection.Add(Record14);
            GanttDataSourceCollection.Add(Record15);
            GanttDataSourceCollection.Add(Record16);
            GanttDataSourceCollection.Add(Record17);
            GanttDataSourceCollection.Add(Record18);
            GanttDataSourceCollection.Add(Record19);
            GanttDataSourceCollection.Add(Record20);
            GanttDataSourceCollection.Add(Record21);
            GanttDataSourceCollection.Add(Record22);
            GanttDataSourceCollection.Add(Record23);
            GanttDataSourceCollection.Add(Record24);
            GanttDataSourceCollection.Add(Record25);

            return GanttDataSourceCollection;
        }

        public static List<GanttDataSource> TempData()
        {
            List<GanttDataSource> GanttDataSourceCollection = new List<GanttDataSource>();

            GanttDataSource Record1 = new GanttDataSource()
            {
                TaskId = 1,
                TaskName = "Product concept",
                StartDate = new DateTime(2025, 04, 02),
                EndDate = new DateTime(2025, 04, 29),
                ParentID = 0
            };
            GanttDataSource Record2 = new GanttDataSource()
            {
                TaskId = 2,
                TaskName = "Defining the product and its usage",
                StartDate = new DateTime(2025, 04, 02),
                Duration = 3,
                Progress = 30,
                ParentID = 1,
            };
            GanttDataSource Record3 = new GanttDataSource()
            {
                TaskId = 3,
                TaskName = "Defining target audience",
                StartDate = new DateTime(2025, 04, 02),
                ParentID = 1,
                Duration = 3
            };
            GanttDataSource Record4 = new GanttDataSource()
            {
                TaskId = 4,
                TaskName = "Prepare product sketch and notes",
                StartDate = new DateTime(2025, 04, 05),
                Duration = 2,
                ParentID = 1,
                Predecessor = "2",
                Progress = 30
            };
            GanttDataSource Record5 = new GanttDataSource()
            {
                TaskId = 5,
                TaskName = "Concept approval",
                StartDate = new DateTime(2025, 04, 08),
                ParentID = 0,
                Duration = 0,
                Predecessor = "3,4"
            };
            GanttDataSource Record6 = new GanttDataSource()
            {
                TaskId = 6,
                TaskName = "Market research",
                StartDate = new DateTime(2025, 04, 02),
                ParentID = 0,
                EndDate = new DateTime(2025, 04, 21),
            };
            GanttDataSource Record7 = new GanttDataSource()
            {
                TaskId = 7,
                TaskName = "Demand analysis",
                StartDate = new DateTime(2025, 04, 04),
                EndDate = new DateTime(2025, 04, 21),
                ParentID = 6,
            };
            GanttDataSource Record8 = new GanttDataSource()
            {
                TaskId = 8,
                TaskName = "Customer strength",
                StartDate = new DateTime(2025, 04, 09),
                Duration = 4,
                Predecessor = "5",
                ParentID = 7,
                Progress = 30
            };
            GanttDataSource Record9 = new GanttDataSource()
            {
                TaskId = 9,
                TaskName = "Market opportunity analysis",
                StartDate = new DateTime(2025, 04, 9),
                Duration = 4,
                ParentID = 7,
                Predecessor = "5"
            };
            GanttDataSource Record10 = new GanttDataSource()
            {
                TaskId = 10,
                TaskName = "Competitor analysis",
                StartDate = new DateTime(2025, 04, 15),
                Duration = 4,
                Predecessor = "7, 8",
                ParentID = 6,
                Progress = 30
            };
            GanttDataSource Record11 = new GanttDataSource()
            {
                TaskId = 11,
                TaskName = "Product strength analsysis",
                StartDate = new DateTime(2025, 04, 15),
                Duration = 4,
                ParentID = 6,
                Predecessor = "9"
            };
            GanttDataSource Record12 = new GanttDataSource()
            {
                TaskId = 12,
                TaskName = "Research complete",
                StartDate = new DateTime(2025, 04, 18),
                Duration = 0,
                ParentID = 6,
                Predecessor = "10"
            };
            GanttDataSource Record13 = new GanttDataSource()
            {
                TaskId = 13,
                TaskName = "Product design and development",
                StartDate = new DateTime(2025, 04, 04),
                ParentID = 0,
                EndDate = new DateTime(2025, 04, 21),
            };
            GanttDataSource Record14 = new GanttDataSource()
            {
                TaskId = 14,
                TaskName = "Functionality design",
                StartDate = new DateTime(2025, 04, 19),
                Duration = 3,
                ParentID = 13,
                Progress = 30,
                Predecessor = "12"
            };
            GanttDataSource Record15 = new GanttDataSource()
            {
                TaskId = 15,
                TaskName = "Quality design",
                StartDate = new DateTime(2025, 04, 19),
                Duration = 3,
                ParentID = 13,
                Predecessor = "12"
            };
            GanttDataSource Record16 = new GanttDataSource()
            {
                TaskId = 16,
                TaskName = "Define reliability",
                StartDate = new DateTime(2025, 04, 24),
                Duration = 2,
                Progress = 30,
                ParentID = 13,
                Predecessor = "15"
            };
            GanttDataSource Record17 = new GanttDataSource()
            {
                TaskId = 17,
                TaskName = "Identifying raw materials",
                StartDate = new DateTime(2025, 04, 24),
                Duration = 2,
                ParentID = 13,
                Predecessor = "15"
            };
            GanttDataSource Record18 = new GanttDataSource()
            {
                TaskId = 18,
                TaskName = "Define cost plan",
                StartDate = new DateTime(2025, 04, 04),
                ParentID = 13,
                EndDate = new DateTime(2025, 04, 21),
            };
            GanttDataSource Record19 = new GanttDataSource()
            {
                TaskId = 19,
                TaskName = "Manufacturing cost",
                StartDate = new DateTime(2025, 04, 26),
                Duration = 2,
                Progress = 30,
                ParentID = 18,
                Predecessor = "17"
            };
            GanttDataSource Record20 = new GanttDataSource()
            {
                TaskId = 20,
                TaskName = "Selling cost",
                StartDate = new DateTime(2025, 04, 26),
                Duration = 2,
                ParentID = 18,
                Predecessor = "17"
            };
            GanttDataSource Record21 = new GanttDataSource()
            {
                TaskId = 21,
                TaskName = "Development of the final design",
                StartDate = new DateTime(2025, 04, 30),
                ParentID = 13,
                EndDate = new DateTime(2025, 04, 21),
            };
            GanttDataSource Record22 = new GanttDataSource()
            {
                TaskId = 22,
                TaskName = "Defining dimensions and package volume",
                StartDate = new DateTime(2025, 04, 30),
                Duration = 2,
                ParentID = 21,
                Progress = 30,
                Predecessor = "19,20"
            };
            GanttDataSource Record23 = new GanttDataSource()
            {
                TaskId = 23,
                TaskName = "Develop design to meet industry standards",
                StartDate = new DateTime(2025, 05, 02),
                Duration = 2,
                ParentID = 21,
                Predecessor = "22"
            };
            GanttDataSource Record24 = new GanttDataSource()
            {
                TaskId = 24,
                TaskName = "Include all the details",
                StartDate = new DateTime(2025, 05, 06),
                Duration = 3,
                ParentID = 21,
                Predecessor = "23"
            };
            GanttDataSource Record25 = new GanttDataSource()
            {
                TaskId = 25,
                TaskName = "CAD computer-aided design",
                StartDate = new DateTime(2025, 05, 09),
                Duration = 3,
                ParentID = 13,
                Progress = 30,
                Predecessor = "24"
            };
            GanttDataSource Record26 = new GanttDataSource()
            {
                TaskId = 26,
                TaskName = "CAM computer-aided manufacturing",
                StartDate = new DateTime(2025, 05, 14),
                Duration = 3,
                ParentID = 13,
                Predecessor = "25"
            };
            GanttDataSource Record27 = new GanttDataSource()
            {
                TaskId = 27,
                TaskName = "Design complete",
                StartDate = new DateTime(2025, 05, 16),
                Duration = 0,
                ParentID = 13,
                Predecessor = "26"
            };
            GanttDataSource Record28 = new GanttDataSource()
            {
                TaskId = 28,
                TaskName = "Prototype testing",
                StartDate = new DateTime(2025, 05, 17),
                Duration = 4,
                Progress = 30,
                ParentID = 0,
                Predecessor = "27"
            };
            GanttDataSource Record29 = new GanttDataSource()
            {
                TaskId = 29,
                TaskName = "Include feedback",
                StartDate = new DateTime(2025, 05, 17),
                Duration = 4,
                ParentID = 0,
                Predecessor = "28ss"
            };
            GanttDataSource Record30 = new GanttDataSource()
            {
                TaskId = 30,
                TaskName = "Manufacturing",
                StartDate = new DateTime(2025, 05, 23),
                Duration = 5,
                Progress = 30,
                ParentID = 0,
                Predecessor = "28,29"
            };
            GanttDataSource Record31 = new GanttDataSource()
            {
                TaskId = 31,
                TaskName = "Assembling materials to finsihed goods",
                StartDate = new DateTime(2025, 05, 30),
                Duration = 5,
                ParentID = 0,
                Predecessor = "30"
            };
            GanttDataSource Record32 = new GanttDataSource()
            {
                TaskId = 32,
                TaskName = "Feedback and testing",
                StartDate = new DateTime(2025, 05, 04),
                ParentID = 0,
                EndDate = new DateTime(2025, 05, 21),
            };
            GanttDataSource Record33 = new GanttDataSource()
            {
                TaskId = 33,
                TaskName = "Internal testing and feedback",
                StartDate = new DateTime(2025, 06, 06),
                Duration = 3,
                ParentID = 32,
                Progress = 45,
                Predecessor = "31"
            };
            GanttDataSource Record34 = new GanttDataSource()
            {
                TaskId = 34,
                TaskName = "Customer testing and feedback",
                StartDate = new DateTime(2025, 06, 11),
                Duration = 3,
                ParentID = 32,
                Progress = 50,
                Predecessor = "33"
            };
            GanttDataSource Record35 = new GanttDataSource()
            {
                TaskId = 35,
                TaskName = "Final product development",
                StartDate = new DateTime(2025, 06, 06),
                ParentID = 0,
                EndDate = new DateTime(2025, 06, 06),
            };
            GanttDataSource Record36 = new GanttDataSource()
            {
                TaskId = 36,
                TaskName = "Important improvements",
                StartDate = new DateTime(2025, 06, 14),
                Duration = 4,
                Progress = 30,
                ParentID = 35,
                Predecessor = "34"
            };
            GanttDataSource Record37 = new GanttDataSource()
            {
                TaskId = 37,
                TaskName = "Address any unforeseen issues",
                StartDate = new DateTime(2025, 06, 14),
                Duration = 4,
                Progress = 30,
                ParentID = 35,
                Predecessor = "36ss"
            };
            GanttDataSource Record38 = new GanttDataSource()
            {
                TaskId = 38,
                TaskName = "Final product",
                StartDate = new DateTime(2025, 06, 06),
                ParentID = 0,
                EndDate = new DateTime(2025, 06, 06),
            };
            GanttDataSource Record39 = new GanttDataSource()
            {
                TaskId = 39,
                TaskName = "Branding product",
                StartDate = new DateTime(2025, 06, 20),
                Duration = 4,
                ParentID = 38,
                Predecessor = "37"
            };
            GanttDataSource Record40 = new GanttDataSource()
            {
                TaskId = 40,
                TaskName = "Marketing and presales",
                StartDate = new DateTime(2025, 06, 26),
                Duration = 4,
                Progress = 30,
                ParentID = 38,
                Predecessor = "39"
            };
            GanttDataSourceCollection.Add(Record1);
            GanttDataSourceCollection.Add(Record2);
            GanttDataSourceCollection.Add(Record3);
            GanttDataSourceCollection.Add(Record4);
            GanttDataSourceCollection.Add(Record5);
            GanttDataSourceCollection.Add(Record6);
            GanttDataSourceCollection.Add(Record7);
            GanttDataSourceCollection.Add(Record8);
            GanttDataSourceCollection.Add(Record9);
            GanttDataSourceCollection.Add(Record10);
            GanttDataSourceCollection.Add(Record11);
            GanttDataSourceCollection.Add(Record12);
            GanttDataSourceCollection.Add(Record13);
            GanttDataSourceCollection.Add(Record14);
            GanttDataSourceCollection.Add(Record15);
            GanttDataSourceCollection.Add(Record16);
            GanttDataSourceCollection.Add(Record17);
            GanttDataSourceCollection.Add(Record18);
            GanttDataSourceCollection.Add(Record19);
            GanttDataSourceCollection.Add(Record20);
            GanttDataSourceCollection.Add(Record21);
            GanttDataSourceCollection.Add(Record22);
            GanttDataSourceCollection.Add(Record23);
            GanttDataSourceCollection.Add(Record24);
            GanttDataSourceCollection.Add(Record25);
            GanttDataSourceCollection.Add(Record26);
            GanttDataSourceCollection.Add(Record27);
            GanttDataSourceCollection.Add(Record28);
            GanttDataSourceCollection.Add(Record29);
            GanttDataSourceCollection.Add(Record30);
            GanttDataSourceCollection.Add(Record31);
            GanttDataSourceCollection.Add(Record32);
            GanttDataSourceCollection.Add(Record33);
            GanttDataSourceCollection.Add(Record34);
            GanttDataSourceCollection.Add(Record35);
            GanttDataSourceCollection.Add(Record36);
            GanttDataSourceCollection.Add(Record37);
            GanttDataSourceCollection.Add(Record38);
            GanttDataSourceCollection.Add(Record39);
            GanttDataSourceCollection.Add(Record40);
            return GanttDataSourceCollection;
        }

        public static List<GanttDataSource> VirtualData()
        {
            List<GanttDataSource> list = new List<GanttDataSource>();
            for (var i = 0; i < 50; i++)
            {
                var x = list.Count + 1;
                list.Add(new GanttDataSource()
                {
                    TaskId = x,
                    TaskName = "Project " + (i + 1)
                });
                for (var j = 0; j < TempData().ToList().Count; j++)
                {
                    list.Add(new GanttDataSource()
                    {
                        TaskId = TempData()[j].TaskId + x,
                        TaskName = TempData()[j].TaskName,
                        StartDate = TempData()[j].StartDate,
                        Duration = TempData()[j].Duration,
                        Progress = TempData()[j].Progress,
                        ParentID = TempData()[j].ParentID + x
                    });
                }
            }
            return list;
        }
        public static List<GanttDataSource> UndoRedoData()
        {
            List<GanttDataSource> GanttDataSourceCollection = new List<GanttDataSource>();

            GanttDataSource Record1 = new GanttDataSource()
            {
                TaskId = 1,
                TaskName = "Project planning",
                StartDate = new DateTime(2025, 7, 1),
                EndDate = new DateTime(2025, 7, 10),
                SubTasks = new List<GanttDataSource>()
            };

            GanttDataSource Child11 = new GanttDataSource()
            {
                TaskId = 2,
                TaskName = "Requirement analysis",
                StartDate = new DateTime(2025, 7, 1),
                Duration = 2,
                Progress = 50
            };

            GanttDataSource Child12 = new GanttDataSource()
            {
                TaskId = 3,
                TaskName = "Feasibility study",
                StartDate = new DateTime(2025, 7, 3),
                Duration = 2,
                Predecessor = "2"
            };

            GanttDataSource Child13 = new GanttDataSource()
            {
                TaskId = 4,
                TaskName = "Approval",
                StartDate = new DateTime(2025, 7, 5),
                Duration = 1,
                Predecessor = "3",
                Indicators = new List<GanttIndicators>()
            {
                new GanttIndicators()
                {
                    date = new DateTime(2025, 7, 6),
                    name = "Planning Approved",
                    tooltip = "Planning phase approved",
                    iconClass = "e-icons e-check"
                }
            }
            };
            Record1.SubTasks.Add(Child11);
            Record1.SubTasks.Add(Child12);
            Record1.SubTasks.Add(Child13);

            GanttDataSource Record2 = new GanttDataSource()
            {
                TaskId = 5,
                TaskName = "Design phase",
                StartDate = new DateTime(2025, 7, 4),
                EndDate = new DateTime(2025, 7, 13),
                SubTasks = new List<GanttDataSource>()
            };

            GanttDataSource Child21 = new GanttDataSource()
            {
                TaskId = 6,
                TaskName = "UI design",
                StartDate = new DateTime(2025, 7, 4),
                Duration = 3,
                Progress = 40
            };

            GanttDataSource Child22 = new GanttDataSource()
            {
                TaskId = 7,
                TaskName = "UX design",
                StartDate = new DateTime(2025, 7, 7),
                Duration = 2,
                Predecessor = "6"
            };

            GanttDataSource Child23 = new GanttDataSource()
            {
                TaskId = 8,
                TaskName = "Design review",
                StartDate = new DateTime(2025, 7, 9),
                Duration = 1,
                Predecessor = "7"
            };

            GanttDataSource Child24 = new GanttDataSource()
            {
                TaskId = 9,
                TaskName = "Design finalization",
                StartDate = new DateTime(2025, 7, 10),
                Duration = 1,
                Predecessor = "8",
                Indicators = new List<GanttIndicators>()
            {
                new GanttIndicators()
                {
                    date = new DateTime(2025, 7, 10),
                    name = "Design Final",
                    tooltip = "Design finalized",
                    iconClass = "e-icons e-calendar"
                }
            }
            };
            Record2.SubTasks.Add(Child21);
            Record2.SubTasks.Add(Child22);
            Record2.SubTasks.Add(Child23);
            Record2.SubTasks.Add(Child24);

            GanttDataSource Record3 = new GanttDataSource()
            {
                TaskId = 10,
                TaskName = "Development phase",
                StartDate = new DateTime(2025, 7, 14),
                EndDate = new DateTime(2025, 8, 3),
                SubTasks = new List<GanttDataSource>()
            };

            GanttDataSource Child31 = new GanttDataSource()
            {
                TaskId = 11,
                TaskName = "Frontend development",
                StartDate = new DateTime(2025, 7, 14),
                Duration = 5,
                Progress = 30
            };

            GanttDataSource Child32 = new GanttDataSource()
            {
                TaskId = 12,
                TaskName = "Backend development",
                StartDate = new DateTime(2025, 7, 19),
                Duration = 5,
                Predecessor = "11"
            };

            GanttDataSource Child33 = new GanttDataSource()
            {
                TaskId = 13,
                TaskName = "API integration",
                StartDate = new DateTime(2025, 7, 24),
                Duration = 3,
                Predecessor = "12"
            };

            GanttDataSource Child34 = new GanttDataSource()
            {
                TaskId = 14,
                TaskName = "Unit testing",
                StartDate = new DateTime(2025, 7, 27),
                Duration = 2,
                Predecessor = "13"
            };

            GanttDataSource Child35 = new GanttDataSource()
            {
                TaskId = 15,
                TaskName = "Development complete",
                StartDate = new DateTime(2025, 7, 29),
                Duration = 0,
                Predecessor = "14",
                Indicators = new List<GanttIndicators>()
            {
                new GanttIndicators()
                {
                    date = new DateTime(2025, 7, 29),
                    name = "Dev Done",
                    tooltip = "Development completed",
                    iconClass = "e-icons e-flag"
                }
            }
            };
            Record3.SubTasks.Add(Child31);
            Record3.SubTasks.Add(Child32);
            Record3.SubTasks.Add(Child33);
            Record3.SubTasks.Add(Child34);
            Record3.SubTasks.Add(Child35);

            GanttDataSource Record4 = new GanttDataSource()
            {
                TaskId = 16,
                TaskName = "Testing phase",
                StartDate = new DateTime(2025, 8, 4),
                EndDate = new DateTime(2025, 8, 12),
                SubTasks = new List<GanttDataSource>()
            };

            GanttDataSource Child41 = new GanttDataSource()
            {
                TaskId = 17,
                TaskName = "System testing",
                StartDate = new DateTime(2025, 8, 4),
                Duration = 3,
                Progress = 20
            };

            GanttDataSource Child42 = new GanttDataSource()
            {
                TaskId = 18,
                TaskName = "Bug fixing",
                StartDate = new DateTime(2025, 8, 7),
                Duration = 2,
                Predecessor = "17"
            };

            GanttDataSource Child43 = new GanttDataSource()
            {
                TaskId = 19,
                TaskName = "Regression testing",
                StartDate = new DateTime(2025, 8, 9),
                Duration = 2,
                Predecessor = "18"
            };

            GanttDataSource Child44 = new GanttDataSource()
            {
                TaskId = 20,
                TaskName = "Testing complete",
                StartDate = new DateTime(2025, 8, 11),
                Duration = 0,
                Predecessor = "19",
                Indicators = new List<GanttIndicators>()
            {
                new GanttIndicators()
                {
                    date = new DateTime(2025, 8, 11),
                    name = "Testing done",
                    tooltip = "Testing completed",
                    iconClass = "e-icons e-check"
                }
            }
            };
            Record4.SubTasks.Add(Child41);
            Record4.SubTasks.Add(Child42);
            Record4.SubTasks.Add(Child43);
            Record4.SubTasks.Add(Child44);

            GanttDataSource Record5 = new GanttDataSource()
            {
                TaskId = 21,
                TaskName = "Deployment phase",
                StartDate = new DateTime(2025, 8, 13),
                EndDate = new DateTime(2025, 8, 17),
                SubTasks = new List<GanttDataSource>()
            };

            GanttDataSource Child51 = new GanttDataSource()
            {
                TaskId = 22,
                TaskName = "Deployment preparation",
                StartDate = new DateTime(2025, 8, 13),
                Duration = 2,
                Progress = 10
            };

            GanttDataSource Child52 = new GanttDataSource()
            {
                TaskId = 23,
                TaskName = "Production deployment",
                StartDate = new DateTime(2025, 8, 15),
                Duration = 1,
                Predecessor = "22"
            };

            GanttDataSource Child53 = new GanttDataSource()
            {
                TaskId = 24,
                TaskName = "Post deployment testing",
                StartDate = new DateTime(2025, 8, 16),
                Duration = 1,
                Predecessor = "23"
            };

            GanttDataSource Child54 = new GanttDataSource()
            {
                TaskId = 25,
                TaskName = "Deployment complete",
                StartDate = new DateTime(2025, 8, 17),
                Duration = 0,
                Predecessor = "24",
                Indicators = new List<GanttIndicators>()
            {
                new GanttIndicators()
                {
                    date = new DateTime(2025, 8, 17),
                    name = "Deployed",
                    tooltip = "Deployment completed",
                    iconClass = "e-icons e-flag"
                }
            }
            };
            Record5.SubTasks.Add(Child51);
            Record5.SubTasks.Add(Child52);
            Record5.SubTasks.Add(Child53);
            Record5.SubTasks.Add(Child54);

            GanttDataSource Record6 = new GanttDataSource()
            {
                TaskId = 26,
                TaskName = "Project closure",
                StartDate = new DateTime(2025, 8, 18),
                EndDate = new DateTime(2025, 8, 22),
                SubTasks = new List<GanttDataSource>()
            };

            GanttDataSource Child61 = new GanttDataSource()
            {
                TaskId = 27,
                TaskName = "Documentation",
                StartDate = new DateTime(2025, 8, 18),
                Duration = 2,
                Progress = 0
            };

            GanttDataSource Child62 = new GanttDataSource()
            {
                TaskId = 28,
                TaskName = "Client handover",
                StartDate = new DateTime(2025, 8, 20),
                Duration = 1,
                Predecessor = "27"
            };

            GanttDataSource Child63 = new GanttDataSource()
            {
                TaskId = 29,
                TaskName = "Feedback collection",
                StartDate = new DateTime(2025, 8, 21),
                Duration = 1,
                Predecessor = "28"
            };

            GanttDataSource Child64 = new GanttDataSource()
            {
                TaskId = 30,
                TaskName = "Closure complete",
                StartDate = new DateTime(2025, 8, 22),
                Duration = 0,
                Predecessor = "29",
                Indicators = new List<GanttIndicators>()
            {
                new GanttIndicators()
                {
                    date = new DateTime(2025, 8, 22),
                    name = "Closed",
                    tooltip = "Project closed",
                    iconClass = "e-icons e-check"
                }
            }
            };
            Record6.SubTasks.Add(Child61);
            Record6.SubTasks.Add(Child62);
            Record6.SubTasks.Add(Child63);
            Record6.SubTasks.Add(Child64);

            GanttDataSourceCollection.Add(Record1);
            GanttDataSourceCollection.Add(Record2);
            GanttDataSourceCollection.Add(Record3);
            GanttDataSourceCollection.Add(Record4);
            GanttDataSourceCollection.Add(Record5);
            GanttDataSourceCollection.Add(Record6);

            return GanttDataSourceCollection;
        }
        public static List<GanttDataSource> LabelData()
        {
            List<GanttDataSource> GanttDataSourceCollection = new List<GanttDataSource>();

            GanttDataSource Record1 = new GanttDataSource()
            {
                TaskId = 1,
                TaskName = " Project initiation",
                StartDate = new DateTime(2025, 04, 02),
                EndDate = new DateTime(2025, 04, 21),
                SubTasks = new List<GanttDataSource>(),
            };
            GanttDataSource Record1Child1 = new GanttDataSource()
            {
                TaskId = 2,
                TaskName = " Identify site location",
                StartDate = new DateTime(2025, 04, 02),
                Duration = 0,
                Progress = 30,
                ResourceId = new int[] { 1 },
                Notes = " Measure the total property area alloted for construction",
                BaselineStartDate = new DateTime(2025, 04, 02),
                BaselineEndDate = new DateTime(2025, 04, 02)
            };
            GanttDataSource Record1Child2 = new GanttDataSource()
            {
                TaskId = 3,
                TaskName = " Perform soil test",
                StartDate = new DateTime(2025, 04, 02),
                Duration = 4,
                Predecessor = "2",
                ResourceId = new int[] { 2, 3, 5 },
                Notes = " Obtain an engineered soil test of lot where construction is planned.From an engineer or company specializing in soil testing",
                BaselineStartDate = new DateTime(2025, 04, 01),
                BaselineEndDate = new DateTime(2025, 04, 04)
            };
            GanttDataSource Record1Child3 = new GanttDataSource()
            {
                TaskId = 4,
                TaskName = " Soil test approval",
                StartDate = new DateTime(2025, 04, 02),
                Duration = 0,
                Progress = 30,
                Predecessor = "3",
                BaselineStartDate = new DateTime(2025, 04, 06),
                BaselineEndDate = new DateTime(2025, 04, 06)
            };
            Record1.SubTasks.Add(Record1Child1);
            Record1.SubTasks.Add(Record1Child2);
            Record1.SubTasks.Add(Record1Child3);

            GanttDataSource Record2 = new GanttDataSource()
            {
                TaskId = 5,
                TaskName = " Project estimation",
                StartDate = new DateTime(2025, 04, 02),
                EndDate = new DateTime(2025, 04, 21),
                SubTasks = new List<GanttDataSource>(),
            };
            GanttDataSource Record2Child1 = new GanttDataSource()
            {
                TaskId = 6,
                TaskName = " Develop floor plan for estimation",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 3,
                Progress = 30,
                Predecessor = "4",
                ResourceId = new int[] { 4 },
                Notes = " Develop floor plans and obtain a materials list for estimations",
                BaselineStartDate = new DateTime(2025, 04, 05),
                BaselineEndDate = new DateTime(2025, 04, 07)
            };
            GanttDataSource Record2Child2 = new GanttDataSource()
            {
                TaskId = 7,
                TaskName = " List materials",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 3,
                Predecessor = "6",
                ResourceId = new int[] { 4, 8 },
                Notes = "",
                BaselineStartDate = new DateTime(2025, 04, 09),
                BaselineEndDate = new DateTime(2025, 04, 12)
            };
            GanttDataSource Record2Child3 = new GanttDataSource()
            {
                TaskId = 8,
                TaskName = " Estimation approval",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 0,
                Predecessor = "7",
                ResourceId = new int[] { 12, 5 },
                Notes = "",
                BaselineStartDate = new DateTime(2025, 04, 16),
                BaselineEndDate = new DateTime(2025, 04, 16)
            };
            Record2.SubTasks.Add(Record2Child1);
            Record2.SubTasks.Add(Record2Child2);
            Record2.SubTasks.Add(Record2Child3);

            GanttDataSource Record3 = new GanttDataSource()
            {
                TaskId = 9,
                TaskName = " Sign contract",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 1,
                Predecessor = "8",
                Progress = 30,
                ResourceId = new int[] { 12 },
                Notes = " If required obtain approval from HOA (homeowners association) or ARC (architectural review committee)",
                BaselineStartDate = new DateTime(2025, 04, 16),
                BaselineEndDate = new DateTime(2025, 04, 17)
            };

            GanttDataSource Record4 = new GanttDataSource()
            {
                TaskId = 10,
                TaskName = " Project approval and kick off",
                StartDate = new DateTime(2025, 04, 04),
                EndDate = new DateTime(2025, 04, 21),
                Duration = 0,
                Predecessor = "9",
                BaselineStartDate = new DateTime(2025, 04, 17),
                BaselineEndDate = new DateTime(2025, 04, 17)
            };

            GanttDataSource Record5 = new GanttDataSource()
            {
                TaskId = 11,
                TaskName = " Site work",
                StartDate = new DateTime(2025, 04, 04),
                EndDate = new DateTime(2025, 04, 21),
                SubTasks = new List<GanttDataSource>(),
            };
            GanttDataSource Record5Child1 = new GanttDataSource()
            {
                TaskId = 12,
                TaskName = " Clear the building site",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 2,
                Progress = 30,
                Predecessor = "9",
                Notes = " Clear the building site (demolition of existing home if necessary)",
                BaselineStartDate = new DateTime(2025, 04, 16),
                BaselineEndDate = new DateTime(2025, 04, 18)
            };
            GanttDataSource Record5Child2 = new GanttDataSource()
            {
                TaskId = 13,
                TaskName = " Install temporary power service",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 2,
                Predecessor = "12",
                Notes = "",
                BaselineStartDate = new DateTime(2025, 04, 17),
                BaselineEndDate = new DateTime(2025, 04, 19)
            };
            Record5.SubTasks.Add(Record5Child1);
            Record5.SubTasks.Add(Record5Child2);

            GanttDataSource Record6 = new GanttDataSource()
            {
                TaskId = 14,
                TaskName = " Foundation",
                StartDate = new DateTime(2025, 04, 05),
                EndDate = new DateTime(2025, 04, 12),
                SubTasks = new List<GanttDataSource>(),
            };
            GanttDataSource Record6Child1 = new GanttDataSource()
            {
                TaskId = 15,
                TaskName = " Excavate for foundations",
                StartDate = new DateTime(2025, 04, 05),
                Duration = 2,
                Progress = 0,
                Predecessor = "13",
                ResourceId = new int[] { 4, 6 },
                Notes = " Excavate the ground for foundation laying",
                BaselineStartDate = new DateTime(2025, 04, 05),
                BaselineEndDate = new DateTime(2025, 04, 07)
            };
            GanttDataSource Record6Child2 = new GanttDataSource()
            {
                TaskId = 16,
                TaskName = " Pour concrete",
                StartDate = new DateTime(2025, 04, 07),
                Duration = 2,
                Progress = 0,
                Predecessor = "15",
                ResourceId = new int[] { 5 },
                Notes = "",
                BaselineStartDate = new DateTime(2025, 04, 07),
                BaselineEndDate = new DateTime(2025, 04, 09)
            };
            GanttDataSource Record6Child3 = new GanttDataSource()
            {
                TaskId = 17,
                TaskName = " Foundation inspection",
                StartDate = new DateTime(2025, 04, 10),
                Duration = 0,
                Predecessor = "16",
                ResourceId = new int[] { 6 },
                Notes = " Inspect foundation for compliance",
                BaselineStartDate = new DateTime(2025, 04, 10),
                BaselineEndDate = new DateTime(2025, 04, 10)
            };
            Record6.SubTasks.Add(Record6Child1);
            Record6.SubTasks.Add(Record6Child2);
            Record6.SubTasks.Add(Record6Child3);

            GanttDataSource Record7 = new GanttDataSource()
            {
                TaskId = 18,
                TaskName = " Framing",
                StartDate = new DateTime(2025, 04, 13),
                EndDate = new DateTime(2025, 04, 20),
                SubTasks = new List<GanttDataSource>(),
            };
            GanttDataSource Record7Child1 = new GanttDataSource()
            {
                TaskId = 19,
                TaskName = " Frame walls",
                StartDate = new DateTime(2025, 04, 13),
                Duration = 3,
                Progress = 0,
                Predecessor = "17",
                ResourceId = new int[] { 7, 8 },
                Notes = " Construct load-bearing wall structures",
                BaselineStartDate = new DateTime(2025, 04, 13),
                BaselineEndDate = new DateTime(2025, 04, 16)
            };
            GanttDataSource Record7Child2 = new GanttDataSource()
            {
                TaskId = 20,
                TaskName = " Install roof trusses",
                StartDate = new DateTime(2025, 04, 16),
                Duration = 2,
                Progress = 0,
                Predecessor = "19",
                ResourceId = new int[] { 9 },
                Notes = "",
                BaselineStartDate = new DateTime(2025, 04, 16),
                BaselineEndDate = new DateTime(2025, 04, 18)
            };
            GanttDataSource Record7Child3 = new GanttDataSource()
            {
                TaskId = 21,
                TaskName = " Framing inspection",
                StartDate = new DateTime(2025, 04, 19),
                Duration = 0,
                Predecessor = "20",
                ResourceId = new int[] { 10 },
                Notes = " Inspect framing for structural integrity",
                BaselineStartDate = new DateTime(2025, 04, 19),
                BaselineEndDate = new DateTime(2025, 04, 19)
            };
            Record7.SubTasks.Add(Record7Child1);
            Record7.SubTasks.Add(Record7Child2);
            Record7.SubTasks.Add(Record7Child3);

            GanttDataSource Record8 = new GanttDataSource()
            {
                TaskId = 22,
                TaskName = " Roofing",
                StartDate = new DateTime(2025, 04, 21),
                EndDate = new DateTime(2025, 04, 25),
                SubTasks = new List<GanttDataSource>(),
            };
            GanttDataSource Record8Child1 = new GanttDataSource()
            {
                TaskId = 23,
                TaskName = " Install roof sheathing",
                StartDate = new DateTime(2025, 04, 21),
                Duration = 2,
                Progress = 0,
                Predecessor = "21",
                ResourceId = new int[] { 11, 12 },
                Notes = " Install roof sheathing materials",
                BaselineStartDate = new DateTime(2025, 04, 21),
                BaselineEndDate = new DateTime(2025, 04, 23)
            };
            GanttDataSource Record8Child2 = new GanttDataSource()
            {
                TaskId = 24,
                TaskName = " Lay roofing material",
                StartDate = new DateTime(2025, 04, 23),
                Duration = 2,
                Progress = 0,
                Predecessor = "23",
                ResourceId = new int[] { 1 },
                Notes = "",
                BaselineStartDate = new DateTime(2025, 04, 23),
                BaselineEndDate = new DateTime(2025, 04, 25)
            };
            Record8.SubTasks.Add(Record8Child1);
            Record8.SubTasks.Add(Record8Child2);

            GanttDataSource Record9 = new GanttDataSource()
            {
                TaskId = 25,
                TaskName = " Exterior finishing",
                StartDate = new DateTime(2025, 04, 22),
                EndDate = new DateTime(2025, 04, 28),
                SubTasks = new List<GanttDataSource>(),
            };
            GanttDataSource Record9Child1 = new GanttDataSource()
            {
                TaskId = 26,
                TaskName = " Install siding",
                StartDate = new DateTime(2025, 04, 22),
                Duration = 3,
                Progress = 0,
                Predecessor = "24",
                ResourceId = new int[] { 2, 3 },
                Notes = " Install exterior siding materials",
                BaselineStartDate = new DateTime(2025, 04, 22),
                BaselineEndDate = new DateTime(2025, 04, 25)
            };
            GanttDataSource Record9Child2 = new GanttDataSource()
            {
                TaskId = 27,
                TaskName = " Exterior painting",
                StartDate = new DateTime(2025, 04, 25),
                Duration = 2,
                Progress = 0,
                Predecessor = "26",
                ResourceId = new int[] { 4 },
                Notes = "",
                BaselineStartDate = new DateTime(2025, 04, 25),
                BaselineEndDate = new DateTime(2025, 04, 27)
            };
            Record9.SubTasks.Add(Record9Child1);
            Record9.SubTasks.Add(Record9Child2);

            GanttDataSource Record10 = new GanttDataSource()
            {
                TaskId = 28,
                TaskName = " Plumbing installation",
                StartDate = new DateTime(2025, 04, 26),
                Duration = 3,
                Progress = 0,
                Predecessor = "27",
                ResourceId = new int[] { 5, 6 },
                Notes = " Install plumbing systems and fixtures",
                BaselineStartDate = new DateTime(2025, 04, 26),
                BaselineEndDate = new DateTime(2025, 04, 29)
            };

            GanttDataSource Record11 = new GanttDataSource()
            {
                TaskId = 29,
                TaskName = " Electrical installation",
                StartDate = new DateTime(2025, 04, 27),
                Duration = 3,
                Progress = 0,
                Predecessor = "28",
                ResourceId = new int[] { 7 },
                Notes = " Install electrical wiring and systems",
                BaselineStartDate = new DateTime(2025, 04, 27),
                BaselineEndDate = new DateTime(2025, 04, 30)
            };

            GanttDataSource Record12 = new GanttDataSource()
            {
                TaskId = 30,
                TaskName = " Final inspection",
                StartDate = new DateTime(2025, 04, 30),
                Duration = 0,
                Progress = 0,
                Predecessor = "29",
                ResourceId = new int[] { 8 },
                Notes = " Conduct final inspection for project completion",
                BaselineStartDate = new DateTime(2025, 04, 30),
                BaselineEndDate = new DateTime(2025, 04, 30)
            };

            GanttDataSourceCollection.Add(Record1);
            GanttDataSourceCollection.Add(Record2);
            GanttDataSourceCollection.Add(Record3);
            GanttDataSourceCollection.Add(Record4);
            GanttDataSourceCollection.Add(Record5);
            GanttDataSourceCollection.Add(Record6);
            GanttDataSourceCollection.Add(Record7);
            GanttDataSourceCollection.Add(Record8);
            GanttDataSourceCollection.Add(Record9);
            GanttDataSourceCollection.Add(Record10);
            GanttDataSourceCollection.Add(Record11);
            GanttDataSourceCollection.Add(Record12);

            return GanttDataSourceCollection;
        }

        public static List<GanttDataSource> TooltipData()
        {
            List<GanttDataSource> GanttDataSourceCollection = new List<GanttDataSource>();

            GanttDataSource Record1 = new GanttDataSource()
            {
                TaskId = 1,
                TaskName = "Project initiation",
                StartDate = new DateTime(2025, 04, 02),
                EndDate = new DateTime(2025, 04, 21),
                SubTasks = new List<GanttDataSource>(),
            };
            GanttDataSource Record1Child1 = new GanttDataSource()
            {
                TaskId = 2,
                TaskName = "Identify site location",
                StartDate = new DateTime(2025, 04, 02),
                Duration = 0,
                Progress = 30,
                ResourceId = new int[] { 1 },
                Notes = "Measure the total property area alloted for construction",
                BaselineStartDate = new DateTime(2025, 04, 02),
                BaselineEndDate = new DateTime(2025, 04, 02)
            };
            GanttDataSource Record1Child2 = new GanttDataSource()
            {
                TaskId = 3,
                TaskName = "Perform soil test",
                StartDate = new DateTime(2025, 04, 02),
                Duration = 4,
                Predecessor = "2",
                ResourceId = new int[] { 2 },
                Notes = "Obtain an engineered soil test of lot where construction is planned.From an engineer or company specializing in soil testing",
                BaselineStartDate = new DateTime(2025, 04, 01),
                BaselineEndDate = new DateTime(2025, 04, 04)
            };
            GanttDataSource Record1Child3 = new GanttDataSource()
            {
                TaskId = 4,
                TaskName = "Soil test approval",
                StartDate = new DateTime(2025, 04, 02),
                Duration = 0,
                Progress = 30,
                Predecessor = "3",
                BaselineStartDate = new DateTime(2025, 04, 06),
                BaselineEndDate = new DateTime(2025, 04, 06)
            };
            Record1.SubTasks.Add(Record1Child1);
            Record1.SubTasks.Add(Record1Child2);
            Record1.SubTasks.Add(Record1Child3);

            GanttDataSource Record2 = new GanttDataSource()
            {
                TaskId = 5,
                TaskName = "Project estimation",
                StartDate = new DateTime(2025, 04, 02),
                EndDate = new DateTime(2025, 04, 21),
                SubTasks = new List<GanttDataSource>(),
            };
            GanttDataSource Record2Child1 = new GanttDataSource()
            {
                TaskId = 6,
                TaskName = "Develop floor plan for estimation",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 3,
                Progress = 30,
                Predecessor = "4",
                ResourceId = new int[] { 4 },
                Notes = "Develop floor plans and obtain a materials list for estimations",
                BaselineStartDate = new DateTime(2025, 04, 05),
                BaselineEndDate = new DateTime(2025, 04, 07)
            };
            GanttDataSource Record2Child2 = new GanttDataSource()
            {
                TaskId = 7,
                TaskName = "List materials",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 3,
                Predecessor = "6",
                ResourceId = new int[] { 4 },
                Notes = "",
                BaselineStartDate = new DateTime(2025, 04, 09),
                BaselineEndDate = new DateTime(2025, 04, 12)
            };
            GanttDataSource Record2Child3 = new GanttDataSource()
            {
                TaskId = 8,
                TaskName = "Estimation approval",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 0,
                Predecessor = "7",
                ResourceId = new int[] { 12 },
                Notes = "",
                BaselineStartDate = new DateTime(2025, 04, 16),
                BaselineEndDate = new DateTime(2025, 04, 16)
            };
            Record2.SubTasks.Add(Record2Child1);
            Record2.SubTasks.Add(Record2Child2);
            Record2.SubTasks.Add(Record2Child3);

            GanttDataSource Record3 = new GanttDataSource()
            {
                TaskId = 9,
                TaskName = "Sign contract",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 1,
                Predecessor = "8",
                Progress = 30,
                ResourceId = new int[] { 12 },
                Notes = "If required obtain approval from HOA (homeowners association) or ARC (architectural review committee)",
                BaselineStartDate = new DateTime(2025, 04, 16),
                BaselineEndDate = new DateTime(2025, 04, 17)
            };

            GanttDataSource Record4 = new GanttDataSource()
            {
                TaskId = 10,
                TaskName = "Project approval and kick off",
                StartDate = new DateTime(2025, 04, 04),
                EndDate = new DateTime(2025, 04, 21),
                Duration = 0,
                Predecessor = "9",
                BaselineStartDate = new DateTime(2025, 04, 17),
                BaselineEndDate = new DateTime(2025, 04, 17)
            };

            GanttDataSource Record5 = new GanttDataSource()
            {
                TaskId = 11,
                TaskName = "Site work",
                StartDate = new DateTime(2025, 04, 04),
                EndDate = new DateTime(2025, 04, 21),
                SubTasks = new List<GanttDataSource>(),
            };
            GanttDataSource Record5Child1 = new GanttDataSource()
            {
                TaskId = 12,
                TaskName = "Clear the building site",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 2,
                Progress = 30,
                Predecessor = "9",
                Notes = "Clear the building site (demolition of existing home if necessary)",
                BaselineStartDate = new DateTime(2025, 04, 16),
                BaselineEndDate = new DateTime(2025, 04, 18)
            };
            GanttDataSource Record5Child2 = new GanttDataSource()
            {
                TaskId = 13,
                TaskName = "Install temporary power service",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 2,
                Predecessor = "12",
                Notes = "",
                BaselineStartDate = new DateTime(2025, 04, 17),
                BaselineEndDate = new DateTime(2025, 04, 19)
            };
            Record5.SubTasks.Add(Record5Child1);
            Record5.SubTasks.Add(Record5Child2);

            GanttDataSourceCollection.Add(Record1);
            GanttDataSourceCollection.Add(Record2);
            GanttDataSourceCollection.Add(Record3);
            GanttDataSourceCollection.Add(Record4);
            GanttDataSourceCollection.Add(Record5);

            return GanttDataSourceCollection;
        }

        public static List<ResourceGroupCollection> GetResourceGroup()
        {
            List<ResourceGroupCollection> GanttResourcesCollection = new List<ResourceGroupCollection>();

            ResourceGroupCollection Record1 = new ResourceGroupCollection()
            {
                ResourceId = 1,
                ResourceName = "Martin Tamer",
                ResourceGroup = "Planning Team",
                IsExpand = "false"
            };
            ResourceGroupCollection Record2 = new ResourceGroupCollection()
            {
                ResourceId = 2,
                ResourceName = "Rose Fuller",
                ResourceGroup = "Testing Team",
                IsExpand = "true"
            };
            ResourceGroupCollection Record3 = new ResourceGroupCollection()
            {
                ResourceId = 3,
                ResourceName = "Margaret Buchanan",
                ResourceGroup = "Approval Team",
                IsExpand = "false"
            };
            ResourceGroupCollection Record4 = new ResourceGroupCollection()
            {
                ResourceId = 4,
                ResourceName = "Fuller King",
                ResourceGroup = "Development Team",
                IsExpand = "true"
            };
            ResourceGroupCollection Record5 = new ResourceGroupCollection()
            {
                ResourceId = 5,
                ResourceName = "Davolio Fuller",
                ResourceGroup = "Approval Team",
                IsExpand = "false"
            };
            ResourceGroupCollection Record6 = new ResourceGroupCollection()
            {
                ResourceId = 6,
                ResourceName = "Van Jack",
                ResourceGroup = "Development Team"
            };
            GanttResourcesCollection.Add(Record1);
            GanttResourcesCollection.Add(Record2);
            GanttResourcesCollection.Add(Record3);
            GanttResourcesCollection.Add(Record4);
            GanttResourcesCollection.Add(Record5);
            GanttResourcesCollection.Add(Record6);
            return GanttResourcesCollection;
        }
        public static List<GanttResources> GetResources()
        {
            List<GanttResources> GanttResourcesCollection = new List<GanttResources>();

            GanttResources Record1 = new GanttResources()
            {
                ResourceId = 1,
                ResourceName = "Martin Tamer"
            };
            GanttResources Record2 = new GanttResources()
            {
                ResourceId = 2,
                ResourceName = "Rose Fuller"
            };
            GanttResources Record3 = new GanttResources()
            {
                ResourceId = 3,
                ResourceName = "Margaret Buchanan"
            };
            GanttResources Record4 = new GanttResources()
            {
                ResourceId = 4,
                ResourceName = "Fuller King"
            };
            GanttResources Record5 = new GanttResources()
            {
                ResourceId = 5,
                ResourceName = "Davolio Fuller"
            };
            GanttResources Record6 = new GanttResources()
            {
                ResourceId = 6,
                ResourceName = "Van Jack"
            };
            GanttResources Record7 = new GanttResources()
            {
                ResourceId = 7,
                ResourceName = "Fuller Buchanan"
            };
            GanttResources Record8 = new GanttResources()
            {
                ResourceId = 8,
                ResourceName = "Jack Davolio"
            };
            GanttResources Record9 = new GanttResources()
            {
                ResourceId = 9,
                ResourceName = "Tamer Vinet"
            };
            GanttResources Record10 = new GanttResources()
            {
                ResourceId = 10,
                ResourceName = "Vinet Fuller"
            };
            GanttResources Record11 = new GanttResources()
            {
                ResourceId = 11,
                ResourceName = "Bergs Anton"
            };
            GanttResources Record12 = new GanttResources()
            {
                ResourceId = 12,
                ResourceName = "Construction Supervisor"
            };
            GanttResourcesCollection.Add(Record1);
            GanttResourcesCollection.Add(Record2);
            GanttResourcesCollection.Add(Record3);
            GanttResourcesCollection.Add(Record4);
            GanttResourcesCollection.Add(Record5);
            GanttResourcesCollection.Add(Record6);
            GanttResourcesCollection.Add(Record7);
            GanttResourcesCollection.Add(Record8);
            GanttResourcesCollection.Add(Record9);
            GanttResourcesCollection.Add(Record10);
            GanttResourcesCollection.Add(Record11);
            GanttResourcesCollection.Add(Record12);
            return GanttResourcesCollection;
        }
        public static List<GanttResources> GetResourceAllocation()
        {
            List<GanttResources> GanttResourcesCollection = new List<GanttResources>();

            GanttResources Record1 = new GanttResources()
            {
                ResourceId = 1,
                ResourceName = "Rose Fuller"
            };
            GanttResources Record2 = new GanttResources()
            {
                ResourceId = 2,
                ResourceName = "Fuller King"
            };
            GanttResources Record3 = new GanttResources()
            {
                ResourceId = 3,
                ResourceName = "Tamer Vinet"
            };
            GanttResources Record4 = new GanttResources()
            {
                ResourceId = 4,
                ResourceName = "Van Jack"
            };
            GanttResources Record5 = new GanttResources()
            {
                ResourceId = 5,
                ResourceName = "Bergs Anton"
            };
            GanttResourcesCollection.Add(Record1);
            GanttResourcesCollection.Add(Record2);
            GanttResourcesCollection.Add(Record3);
            GanttResourcesCollection.Add(Record4);
            GanttResourcesCollection.Add(Record5);
            return GanttResourcesCollection;
        }
        public static List<GanttDataSource> ResourceData()
        {
            List<GanttDataSource> GanttResourceSampleCollection = new List<GanttDataSource>();

            GanttDataSource Record1 = new GanttDataSource()
            {
                TaskId = 1,
                TaskName = "Project initiation",
                StartDate = new DateTime(2025, 03, 29),
                EndDate = new DateTime(2025, 04, 21),
                SubTasks = new List<GanttDataSource>(),
            };
            GanttDataSource Record1Child1 = new GanttDataSource()
            {
                TaskId = 2,
                TaskName = "Identify site location",
                StartDate = new DateTime(2025, 03, 29),
                Duration = 2,
                Progress = 30,
                Work = 16,
                Resources = new List<ResourceModel>
                {
                   new ResourceModel { ResourceId = 4 }
                }
            };
            GanttDataSource Record1Child2 = new GanttDataSource()
            {
                TaskId = 3,
                TaskName = "Perform soil test",
                StartDate = new DateTime(2025, 03, 29),
                Duration = 4,
                Work = 32,
                Resources = new List<ResourceModel>
                {
                    new ResourceModel { ResourceId = 1 }
                }
            };
            GanttDataSource Record1Child3 = new GanttDataSource()
            {
                TaskId = 4,
                TaskName = "Soil test approval",
                StartDate = new DateTime(2025, 03, 29),
                Duration = 2,
                Progress = 30,
                Work = 16,
                Resources = new List<ResourceModel>
                {
                   new ResourceModel { ResourceId = 2 }
                }
            };
            Record1.SubTasks.Add(Record1Child1);
            Record1.SubTasks.Add(Record1Child2);
            Record1.SubTasks.Add(Record1Child3);

            GanttDataSource Record2 = new GanttDataSource()
            {
                TaskId = 5,
                TaskName = "Project estimation",
                StartDate = new DateTime(2025, 03, 29),
                EndDate = new DateTime(2025, 04, 21),
                SubTasks = new List<GanttDataSource>(),
            };
            GanttDataSource Record2Child1 = new GanttDataSource()
            {
                TaskId = 6,
                TaskName = "Develop floor plan for estimation",
                StartDate = new DateTime(2025, 03, 29),
                Duration = 3,
                Progress = 30,
                Work = 30,
                Resources = new List<ResourceModel>
                {
                   new ResourceModel { ResourceId = 3 }
                }
            };
            GanttDataSource Record2Child2 = new GanttDataSource()
            {
                TaskId = 7,
                TaskName = "List materials",
                StartDate = new DateTime(2025, 04, 01),
                Duration = 3,
                Work = 48,
                Resources = new List<ResourceModel>
                {
                 new ResourceModel{ ResourceId = 2 }
                }
            };
            GanttDataSource Record2Child3 = new GanttDataSource()
            {
                TaskId = 8,
                TaskName = "Estimation approval",
                StartDate = new DateTime(2025, 04, 01),
                Duration = 2,
                Work = 60,
                Resources = new List<ResourceModel>
                {
                   new ResourceModel { ResourceId = 4 }
                }
            };
            Record2.SubTasks.Add(Record2Child1);
            Record2.SubTasks.Add(Record2Child2);
            Record2.SubTasks.Add(Record2Child3);

            GanttDataSource Record3 = new GanttDataSource()
            {
                TaskId = 9,
                TaskName = "Sign contract",
                StartDate = new DateTime(2025, 04, 01),
                Duration = 2,
                Predecessor = "8",
                Progress = 30,
                Resources = new List<ResourceModel>
                {
                   new ResourceModel { ResourceId = 5 }
            }
            };
            GanttResourceSampleCollection.Add(Record1);
            GanttResourceSampleCollection.Add(Record2);
            GanttResourceSampleCollection.Add(Record3);
            return GanttResourceSampleCollection;
        }

        public static List<GanttDataSource> WBSData()
        {
            List<GanttDataSource> GanttDataSourceCollection = new List<GanttDataSource>();

            List<GanttIndicators> Indicators = new List<GanttIndicators>();
            GanttDataSource Record1 = new GanttDataSource()
            {
                TaskId = 1,
                TaskName = "Product concept",
                StartDate = new DateTime(2025, 04, 02),
                EndDate = new DateTime(2025, 04, 21)
            };
            GanttDataSource Record2 = new GanttDataSource()
            {
                TaskId = 2,
                TaskName = "Defining the product and its usage",
                StartDate = new DateTime(2025, 04, 02),
                Duration = 3,
                Progress = 30,
                ParentID = 1
            };
            GanttDataSource Record3 = new GanttDataSource()
            {
                TaskId = 3,
                TaskName = "Defining target audience",
                StartDate = new DateTime(2025, 04, 02),
                Duration = 3,
                ParentID = 1
            };
            GanttDataSource Record4 = new GanttDataSource()
            {
                TaskId = 4,
                TaskName = "Prepare product sketch and notes",
                StartDate = new DateTime(2025, 04, 02),
                Duration = 2,
                Progress = 30,
                Predecessor = "2FS+1",
                ParentID = 1
            };
            GanttDataSource Record5 = new GanttDataSource()
            {
                TaskId = 5,
                TaskName = "Manufacturing cost",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 2,
                Progress = 30,
                ParentID = 4
            };
            GanttDataSource Record6 = new GanttDataSource()
            {
                TaskId = 6,
                TaskName = "Selling cost",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 2,
                ParentID = 4
            };
            GanttDataSource Record7 = new GanttDataSource()
            {
                TaskId = 7,
                TaskName = "Selling Items",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 2,
                ParentID = 6
            };
            GanttDataSource Record8 = new GanttDataSource()
            {
                TaskId = 8,
                TaskName = "Market research",
                StartDate = new DateTime(2025, 04, 02),
                EndDate = new DateTime(2025, 04, 21)
            };
            GanttDataSource Record9 = new GanttDataSource()
            {
                TaskId = 9,
                TaskName = "Demand analysis",
                StartDate = new DateTime(2025, 04, 04),
                EndDate = new DateTime(2025, 04, 21),
                ParentID = 8
            };
            GanttDataSource Record10 = new GanttDataSource()
            {
                TaskId = 10,
                TaskName = "Customer strength",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 4,
                Progress = 30,
                Predecessor = "5",
                ParentID = 9
            };
            GanttDataSource Record11 = new GanttDataSource()
            {
                TaskId = 11,
                TaskName = "Market opportunity analysis",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 4,
                Predecessor = "5",
                ParentID = 9
            };
            GanttDataSource Record12 = new GanttDataSource()
            {
                TaskId = 12,
                TaskName = "Competitor analysis",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 4,
                Predecessor = "7, 8",
                Progress = 30,
                ParentID = 8
            };
            GanttDataSource Record13 = new GanttDataSource()
            {
                TaskId = 13,
                TaskName = "Product strength analysis",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 4,
                Predecessor = "9",
                ParentID = 8
            };
            GanttDataSource Record14 = new GanttDataSource()
            {
                TaskId = 14,
                TaskName = "Research complete",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 0,
                Predecessor = "10",
                ParentID = 8,
                Indicators = new List<GanttIndicators>()
                 {
                 new GanttIndicators()
                 {
                 date = new DateTime(2025, 04, 27),
                 name = "Research completed",
                 tooltip = "Research completed",
                 iconClass = "description e-icons"
                 }
                 }
            };
            GanttDataSource Record15 = new GanttDataSource()
            {
                TaskId = 15,
                TaskName = "Product design and development",
                StartDate = new DateTime(2025, 04, 04),
                EndDate = new DateTime(2025, 04, 21)
            };
            GanttDataSource Record16 = new GanttDataSource()
            {
                TaskId = 16,
                TaskName = "Functionality design",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 3,
                Progress = 30,
                Predecessor = "12",
                ParentID = 15
            };
            GanttDataSource Record17 = new GanttDataSource()
            {
                TaskId = 17,
                TaskName = "Quality design",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 3,
                Predecessor = "12",
                ParentID = 15
            };
            GanttDataSource Record18 = new GanttDataSource()
            {
                TaskId = 18,
                TaskName = "Define reliability",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 2,
                Progress = 30,
                Predecessor = "15",
                ParentID = 15
            };
            GanttDataSource Record19 = new GanttDataSource()
            {
                TaskId = 19,
                TaskName = "Identifying raw materials",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 2,
                Predecessor = "14",
                ParentID = 15
            };
            GanttDataSource Record20 = new GanttDataSource()
            {
                TaskId = 20,
                TaskName = "Define cost plan",
                StartDate = new DateTime(2025, 04, 04),
                EndDate = new DateTime(2025, 04, 21),
                ParentID = 15
            };
            GanttDataSource Record21 = new GanttDataSource()
            {
                TaskId = 21,
                TaskName = "Manufacturing cost",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 2,
                Progress = 30,
                Predecessor = "17",
                ParentID = 20
            };
            GanttDataSource Record22 = new GanttDataSource()
            {
                TaskId = 22,
                TaskName = "Selling cost",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 2,
                Predecessor = "17",
                ParentID = 20
            };
            GanttDataSource Record23 = new GanttDataSource()
            {
                TaskId = 23,
                TaskName = "Development of the final design",
                StartDate = new DateTime(2025, 04, 04),
                EndDate = new DateTime(2025, 04, 21),
                ParentID = 15
            };
            GanttDataSource Record24 = new GanttDataSource()
            {
                TaskId = 24,
                TaskName = "Defining dimensions and package volume",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 2,
                Predecessor = "19, 20",
                Progress = 30,
                ParentID = 23
            };
            GanttDataSource Record25 = new GanttDataSource()
            {
                TaskId = 25,
                TaskName = "Develop design to meet industry standards",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 2,
                Predecessor = "22",
                ParentID = 23
            };
            GanttDataSource Record26 = new GanttDataSource()
            {
                TaskId = 26,
                TaskName = "Include all the details",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 3,
                Predecessor = "23",
                ParentID = 23
            };
            GanttDataSource Record27 = new GanttDataSource()
            {
                TaskId = 27,
                TaskName = "CAD computer-aided design",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 3,
                Progress = 30,
                Predecessor = "24",
                ParentID = 15
            };
            GanttDataSource Record28 = new GanttDataSource()
            {
                TaskId = 28,
                TaskName = "CAM computer-aided manufacturing",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 3,
                Predecessor = "25",
                ParentID = 15
            };
            GanttDataSource Record29 = new GanttDataSource()
            {
                TaskId = 29,
                TaskName = "Design complete",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 0,
                Predecessor = "26",
                ParentID = 15
            };
            GanttDataSource Record30 = new GanttDataSource()
            {
                TaskId = 30,
                TaskName = "Prototype testing",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 4,
                Progress = 30,
                Predecessor = "27"
            };
            GanttDataSource Record31 = new GanttDataSource()
            {
                TaskId = 31,
                TaskName = "Include feedback",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 4,
                Predecessor = "28",
                Indicators = new List<GanttIndicators>()
                 {
                 new GanttIndicators()
                 {
                 date = new DateTime(2025, 05, 31),
                 name = "Production phase",
                 tooltip = "Production phase completed",
                 iconClass = "okIcon e-icons"
                 }
                 }
            };
            GanttDataSource Record32 = new GanttDataSource()
            {
                TaskId = 32,
                TaskName = "Manufacturing",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 5,
                Progress = 30,
                Predecessor = "28,29"
            };
            GanttDataSource Record33 = new GanttDataSource()
            {
                TaskId = 33,
                TaskName = "Assembling materials to finished goods",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 5,
                Predecessor = "30"
            };
            GanttDataSource Record34 = new GanttDataSource()
            {
                TaskId = 34,
                TaskName = "Feedback and testing",
                StartDate = new DateTime(2025, 04, 04),
                EndDate = new DateTime(2025, 04, 21)
            };
            GanttDataSource Record35 = new GanttDataSource()
            {
                TaskId = 35,
                TaskName = "Internal testing and feedback",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 3,
                Progress = 45,
                Predecessor = "31",
                ParentID = 34
            };
            GanttDataSource Record36 = new GanttDataSource()
            {
                TaskId = 36,
                TaskName = "Customer testing and feedback",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 3,
                Progress = 50,
                Predecessor = "33",
                ParentID = 34
            };
            GanttDataSource Record37 = new GanttDataSource()
            {
                TaskId = 37,
                TaskName = "Final product development",
                StartDate = new DateTime(2025, 04, 04),
                EndDate = new DateTime(2025, 04, 21)
            };
            GanttDataSource Record38 = new GanttDataSource()
            {
                TaskId = 38,
                TaskName = "Important improvements",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 4,
                Progress = 30,
                Predecessor = "34",
                ParentID = 37
            };
            GanttDataSource Record39 = new GanttDataSource()
            {
                TaskId = 39,
                TaskName = "Address any unforeseen issues",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 4,
                Progress = 30,
                Predecessor = "36",
                ParentID = 37,
                Indicators = new List<GanttIndicators>()
    {
         new GanttIndicators()
         {
         date = new DateTime(2025, 05, 27),
         name = "Final review",
         tooltip = "Final review completed",
         iconClass = "description e-icons"
         }
 }
            };


            GanttDataSourceCollection.Add(Record1);
            GanttDataSourceCollection.Add(Record2);
            GanttDataSourceCollection.Add(Record3);
            GanttDataSourceCollection.Add(Record4);
            GanttDataSourceCollection.Add(Record5);
            GanttDataSourceCollection.Add(Record6);
            GanttDataSourceCollection.Add(Record7);
            GanttDataSourceCollection.Add(Record8);
            GanttDataSourceCollection.Add(Record9);
            GanttDataSourceCollection.Add(Record10);
            GanttDataSourceCollection.Add(Record11);
            GanttDataSourceCollection.Add(Record12);
            GanttDataSourceCollection.Add(Record13);
            GanttDataSourceCollection.Add(Record14);
            GanttDataSourceCollection.Add(Record15);
            GanttDataSourceCollection.Add(Record16);
            GanttDataSourceCollection.Add(Record17);
            GanttDataSourceCollection.Add(Record18);
            GanttDataSourceCollection.Add(Record19);
            GanttDataSourceCollection.Add(Record20);
            GanttDataSourceCollection.Add(Record21);
            GanttDataSourceCollection.Add(Record22);
            GanttDataSourceCollection.Add(Record23);
            GanttDataSourceCollection.Add(Record24);
            GanttDataSourceCollection.Add(Record25);
            GanttDataSourceCollection.Add(Record26);
            GanttDataSourceCollection.Add(Record27);
            GanttDataSourceCollection.Add(Record28);
            GanttDataSourceCollection.Add(Record29);
            GanttDataSourceCollection.Add(Record30);
            GanttDataSourceCollection.Add(Record31);
            GanttDataSourceCollection.Add(Record32);
            GanttDataSourceCollection.Add(Record33);
            GanttDataSourceCollection.Add(Record34);
            GanttDataSourceCollection.Add(Record35);
            GanttDataSourceCollection.Add(Record36);
            GanttDataSourceCollection.Add(Record37);
            GanttDataSourceCollection.Add(Record38);
            GanttDataSourceCollection.Add(Record39);

            return GanttDataSourceCollection;
        }

        public static List<GanttDataSource> SerialNumberData()
        {
            List<GanttDataSource> GanttDataSourceCollection = new List<GanttDataSource>();

            GanttDataSource Record1 = new GanttDataSource()
            {
                TaskId = 1,
                TaskName = "Product concept",
                StartDate = new DateTime(2025, 04, 02),
                EndDate = new DateTime(2025, 04, 21)
            };

            GanttDataSource Record2 = new GanttDataSource()
            {
                TaskId = 2,
                TaskName = "Defining the product and its usage",
                StartDate = new DateTime(2025, 04, 02),
                Duration = 3,
                Progress = 30,
                ParentID = 1
            };

            GanttDataSource Record3 = new GanttDataSource()
            {
                TaskId = 3,
                TaskName = "Defining target audience",
                StartDate = new DateTime(2025, 04, 02),
                Duration = 3,
                ParentID = 1
            };

            GanttDataSource Record4 = new GanttDataSource()
            {
                TaskId = 4,
                TaskName = "Prepare product sketch and notes",
                StartDate = new DateTime(2025, 04, 02),
                Duration = 2,
                Progress = 30,
                Predecessor = "2FS+1",
                ParentID = 1
            };

            GanttDataSource Record5 = new GanttDataSource()
            {
                TaskId = 5,
                TaskName = "Manufacturing cost",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 2,
                Progress = 30,
                ParentID = 4
            };

            GanttDataSource Record6 = new GanttDataSource()
            {
                TaskId = 6,
                TaskName = "Selling cost",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 2,
                ParentID = 4
            };

            GanttDataSource Record7 = new GanttDataSource()
            {
                TaskId = 7,
                TaskName = "Selling items",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 2,
                ParentID = 6
            };

            GanttDataSource Record8 = new GanttDataSource()
            {
                TaskId = 8,
                TaskName = "Market research",
                StartDate = new DateTime(2025, 04, 02),
                EndDate = new DateTime(2025, 04, 21)
            };

            GanttDataSource Record9 = new GanttDataSource()
            {
                TaskId = 9,
                TaskName = "Demand analysis",
                StartDate = new DateTime(2025, 04, 04),
                EndDate = new DateTime(2025, 04, 21),
                ParentID = 8
            };

            GanttDataSource Record10 = new GanttDataSource()
            {
                TaskId = 10,
                TaskName = "Customer strength",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 4,
                Progress = 30,
                ParentID = 9
            };

            GanttDataSource Record11 = new GanttDataSource()
            {
                TaskId = 11,
                TaskName = "Market opportunity analysis",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 4,
                ParentID = 9
            };

            GanttDataSource Record12 = new GanttDataSource()
            {
                TaskId = 12,
                TaskName = "Competitor analysis",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 4,
                Progress = 30,
                ParentID = 8
            };

            GanttDataSource Record13 = new GanttDataSource()
            {
                TaskId = 13,
                TaskName = "Product strength analsysis",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 4,
                ParentID = 8
            };

            GanttDataSource Record14 = new GanttDataSource()
            {
                TaskId = 14,
                TaskName = "Research complete",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 0,
                ParentID = 8,
                Indicators = new List<GanttIndicators>()
                {
                    new GanttIndicators()
                    {
                        date = new DateTime(2025, 04, 27),
                        name = "Research completed",
                        tooltip = "Research completed",
                        iconClass = "description e-icons"
                    }
                }
            };

            GanttDataSource Record15 = new GanttDataSource()
            {
                TaskId = 15,
                TaskName = "Product design and development",
                StartDate = new DateTime(2025, 04, 04),
                EndDate = new DateTime(2025, 04, 21)
            };

            GanttDataSource Record16 = new GanttDataSource()
            {
                TaskId = 16,
                TaskName = "Functionality design",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 3,
                Progress = 30,
                Predecessor = "12",
                ParentID = 15
            };

            GanttDataSource Record17 = new GanttDataSource()
            {
                TaskId = 17,
                TaskName = "Quality design",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 3,
                ParentID = 15
            };

            GanttDataSource Record18 = new GanttDataSource()
            {
                TaskId = 18,
                TaskName = "Define reliability",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 2,
                Progress = 30,
                Predecessor = "15",
                ParentID = 15
            };

            GanttDataSource Record19 = new GanttDataSource()
            {
                TaskId = 19,
                TaskName = "Identifying raw materials",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 2,
                ParentID = 15
            };

            GanttDataSource Record20 = new GanttDataSource()
            {
                TaskId = 20,
                TaskName = "Define cost plan",
                StartDate = new DateTime(2025, 04, 04),
                EndDate = new DateTime(2025, 04, 21),
                ParentID = 15
            };

            GanttDataSource Record21 = new GanttDataSource()
            {
                TaskId = 21,
                TaskName = "Manufacturing cost",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 2,
                Progress = 30,
                Predecessor = "17",
                ParentID = 20
            };

            GanttDataSource Record22 = new GanttDataSource()
            {
                TaskId = 22,
                TaskName = "Selling cost",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 2,
                ParentID = 20
            };

            GanttDataSource Record23 = new GanttDataSource()
            {
                TaskId = 23,
                TaskName = "Development of the final design",
                StartDate = new DateTime(2025, 04, 04),
                EndDate = new DateTime(2025, 04, 21),
                ParentID = 15
            };

            GanttDataSource Record24 = new GanttDataSource()
            {
                TaskId = 24,
                TaskName = "Defining dimensions and package volume",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 2,
                Predecessor = "19",
                Progress = 30,
                ParentID = 23
            };

            GanttDataSource Record25 = new GanttDataSource()
            {
                TaskId = 25,
                TaskName = "Develop design to meet industry standards",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 2,
                ParentID = 23
            };

            GanttDataSource Record26 = new GanttDataSource()
            {
                TaskId = 26,
                TaskName = "Include all the details",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 3,
                ParentID = 23
            };

            GanttDataSource Record27 = new GanttDataSource()
            {
                TaskId = 27,
                TaskName = "CAD computer-aided design",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 3,
                Progress = 30,
                ParentID = 15
            };

            GanttDataSource Record28 = new GanttDataSource()
            {
                TaskId = 28,
                TaskName = "CAM computer-aided manufacturing",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 3,
                Predecessor = "25",
                ParentID = 15
            };

            GanttDataSource Record29 = new GanttDataSource()
            {
                TaskId = 29,
                TaskName = "Design complete",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 0,
                ParentID = 15
            };

            GanttDataSource Record30 = new GanttDataSource()
            {
                TaskId = 30,
                TaskName = "Prototype testing",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 4,
                Progress = 30,
                Predecessor = "27"
            };

            GanttDataSourceCollection.Add(Record1);
            GanttDataSourceCollection.Add(Record2);
            GanttDataSourceCollection.Add(Record3);
            GanttDataSourceCollection.Add(Record4);
            GanttDataSourceCollection.Add(Record5);
            GanttDataSourceCollection.Add(Record6);
            GanttDataSourceCollection.Add(Record7);
            GanttDataSourceCollection.Add(Record8);
            GanttDataSourceCollection.Add(Record9);
            GanttDataSourceCollection.Add(Record10);
            GanttDataSourceCollection.Add(Record11);
            GanttDataSourceCollection.Add(Record12);
            GanttDataSourceCollection.Add(Record13);
            GanttDataSourceCollection.Add(Record14);
            GanttDataSourceCollection.Add(Record15);
            GanttDataSourceCollection.Add(Record16);
            GanttDataSourceCollection.Add(Record17);
            GanttDataSourceCollection.Add(Record18);
            GanttDataSourceCollection.Add(Record19);
            GanttDataSourceCollection.Add(Record20);
            GanttDataSourceCollection.Add(Record21);
            GanttDataSourceCollection.Add(Record22);
            GanttDataSourceCollection.Add(Record23);
            GanttDataSourceCollection.Add(Record24);
            GanttDataSourceCollection.Add(Record25);
            GanttDataSourceCollection.Add(Record26);
            GanttDataSourceCollection.Add(Record27);
            GanttDataSourceCollection.Add(Record28);
            GanttDataSourceCollection.Add(Record29);
            GanttDataSourceCollection.Add(Record30);

            return GanttDataSourceCollection;
        }

        public static List<GanttDataSource> hierarchyCheckboxData()
        {
            List<GanttDataSource> GanttDataSourceCollection = new List<GanttDataSource>();

            GanttDataSource Record1 = new GanttDataSource()
            {
                TaskId = 1,
                TaskName = "Project Planning",
                StartDate = new DateTime(2025, 04, 01),
                EndDate = new DateTime(2025, 04, 10),
                Duration = 8,
                Progress = 80
            };

            GanttDataSource Record2 = new GanttDataSource()
            {
                TaskId = 2,
                TaskName = "Requirement Analysis",
                ParentID = 1,
                StartDate = new DateTime(2025, 04, 01),
                EndDate = new DateTime(2025, 04, 03),
                Duration = 3,
                Progress = 100
            };

            GanttDataSource Record3 = new GanttDataSource()
            {
                TaskId = 3,
                TaskName = "Business Requirements",
                ParentID = 2,
                StartDate = new DateTime(2025, 04, 01),
                EndDate = new DateTime(2025, 04, 02),
                Duration = 2,
                Progress = 100
            };

            GanttDataSource Record4 = new GanttDataSource()
            {
                TaskId = 4,
                TaskName = "Technical Requirements",
                ParentID = 2,
                StartDate = new DateTime(2025, 04, 02),
                EndDate = new DateTime(2025, 04, 03),
                Duration = 2,
                Progress = 90,
                Predecessor = "3"
            };

            GanttDataSource Record5 = new GanttDataSource()
            {
                TaskId = 5,
                TaskName = "Scope Definition",
                ParentID = 1,
                StartDate = new DateTime(2025, 04, 04),
                EndDate = new DateTime(2025, 04, 06),
                Duration = 3,
                Progress = 80
            };

            GanttDataSource Record6 = new GanttDataSource()
            {
                TaskId = 6,
                TaskName = "Project Approval",
                ParentID = 1,
                StartDate = new DateTime(2025, 04, 07),
                EndDate = new DateTime(2025, 04, 10),
                Duration = 4,
                Progress = 70,
                Predecessor = "5"
            };

            GanttDataSource Record7 = new GanttDataSource()
            {
                TaskId = 7,
                TaskName = "Design Phase",
                StartDate = new DateTime(2025, 04, 11),
                EndDate = new DateTime(2025, 04, 20),
                Duration = 8,
                Progress = 65,
                Predecessor = "6"
            };

            GanttDataSource Record8 = new GanttDataSource()
            {
                TaskId = 8,
                TaskName = "UI Design",
                ParentID = 7,
                StartDate = new DateTime(2025, 04, 11),
                EndDate = new DateTime(2025, 04, 14),
                Duration = 4,
                Progress = 70
            };

            GanttDataSource Record9 = new GanttDataSource()
            {
                TaskId = 9,
                TaskName = "Wireframe Creation",
                ParentID = 8,
                StartDate = new DateTime(2025, 04, 11),
                EndDate = new DateTime(2025, 04, 12),
                Duration = 2,
                Progress = 100
            };

            GanttDataSource Record10 = new GanttDataSource()
            {
                TaskId = 10,
                TaskName = "Prototype Design",
                ParentID = 9,
                StartDate = new DateTime(2025, 04, 13),
                EndDate = new DateTime(2025, 04, 14),
                Duration = 2,
                Progress = 60,
                Predecessor = "9"
            };

            GanttDataSource Record11 = new GanttDataSource()
            {
                TaskId = 11,
                TaskName = "Database Design",
                ParentID = 9,
                StartDate = new DateTime(2025, 04, 15),
                EndDate = new DateTime(2025, 04, 17),
                Duration = 3,
                Progress = 50,
                Predecessor = "10"
            };

            GanttDataSource Record12 = new GanttDataSource()
            {
                TaskId = 12,
                TaskName = "Schema Review",
                ParentID = 9,
                StartDate = new DateTime(2025, 04, 18),
                EndDate = new DateTime(2025, 04, 20),
                Duration = 3,
                Progress = 40,
                Predecessor = "11"
            };

            GanttDataSource Record13 = new GanttDataSource()
            {
                TaskId = 13,
                TaskName = "Development Phase",
                StartDate = new DateTime(2025, 04, 21),
                EndDate = new DateTime(2025, 05, 10),
                Duration = 15,
                Progress = 55,
                Predecessor = "12"
            };

            GanttDataSource Record14 = new GanttDataSource()
            {
                TaskId = 14,
                TaskName = "Frontend Development",
                ParentID = 13,
                StartDate = new DateTime(2025, 04, 21),
                EndDate = new DateTime(2025, 04, 28),
                Duration = 6,
                Progress = 70
            };

            GanttDataSource Record15 = new GanttDataSource()
            {
                TaskId = 15,
                TaskName = "Grid Module",
                ParentID = 14,
                StartDate = new DateTime(2025, 04, 21),
                EndDate = new DateTime(2025, 04, 24),
                Duration = 4,
                Progress = 100
            };

            GanttDataSource Record16 = new GanttDataSource()
            {
                TaskId = 16,
                TaskName = "Hierarchy Checkbox Module",
                ParentID = 14,
                StartDate = new DateTime(2025, 04, 25),
                EndDate = new DateTime(2025, 04, 28),
                Duration = 4,
                Progress = 60,
                Predecessor = "15"
            };

            GanttDataSource Record17 = new GanttDataSource()
            {
                TaskId = 17,
                TaskName = "Backend Development",
                ParentID = 13,
                StartDate = new DateTime(2025, 04, 21),
                EndDate = new DateTime(2025, 04, 30),
                Duration = 8,
                Progress = 50
            };

            GanttDataSource Record18 = new GanttDataSource()
            {
                TaskId = 18,
                TaskName = "API Development",
                ParentID = 17,
                StartDate = new DateTime(2025, 04, 21),
                EndDate = new DateTime(2025, 04, 25),
                Duration = 5,
                Progress = 70
            };

            GanttDataSource Record19 = new GanttDataSource()
            {
                TaskId = 19,
                TaskName = "Authentication Service",
                ParentID = 17,
                StartDate = new DateTime(2025, 04, 26),
                EndDate = new DateTime(2025, 04, 30),
                Duration = 5,
                Progress = 40,
                Predecessor = "18"
            };

            GanttDataSource Record20 = new GanttDataSource()
            {
                TaskId = 20,
                TaskName = "Testing Phase",
                StartDate = new DateTime(2025, 05, 01),
                EndDate = new DateTime(2025, 05, 15),
                Duration = 10,
                Progress = 45,
                Predecessor = "19"
            };

            GanttDataSource Record21 = new GanttDataSource()
            {
                TaskId = 21,
                TaskName = "Unit Testing",
                ParentID = 20,
                StartDate = new DateTime(2025, 05, 01),
                EndDate = new DateTime(2025, 05, 05),
                Duration = 5,
                Progress = 60
            };

            GanttDataSource Record22 = new GanttDataSource()
            {
                TaskId = 22,
                TaskName = "Frontend Unit Testing",
                ParentID = 21,
                StartDate = new DateTime(2025, 05, 01),
                EndDate = new DateTime(2025, 05, 02),
                Duration = 2,
                Progress = 90
            };

            GanttDataSource Record23 = new GanttDataSource()
            {
                TaskId = 23,
                TaskName = "Backend Unit Testing",
                ParentID = 21,
                StartDate = new DateTime(2025, 05, 03),
                EndDate = new DateTime(2025, 05, 05),
                Duration = 3,
                Progress = 75,
                Predecessor = "22"
            };

            GanttDataSource Record24 = new GanttDataSource()
            {
                TaskId = 24,
                TaskName = "Integration Testing",
                ParentID = 20,
                StartDate = new DateTime(2025, 05, 06),
                EndDate = new DateTime(2025, 05, 10),
                Duration = 5,
                Progress = 40
            };

            GanttDataSource Record25 = new GanttDataSource()
            {
                TaskId = 25,
                TaskName = "User Acceptance Testing",
                ParentID = 20,
                StartDate = new DateTime(2025, 05, 11),
                EndDate = new DateTime(2025, 05, 15),
                Duration = 5,
                Progress = 30,
                Predecessor = "24"
            };

            GanttDataSource Record26 = new GanttDataSource()
            {
                TaskId = 26,
                TaskName = "Deployment Phase",
                StartDate = new DateTime(2025, 05, 16),
                EndDate = new DateTime(2025, 05, 25),
                Duration = 8,
                Progress = 20,
                Predecessor = "25"
            };

            GanttDataSource Record27 = new GanttDataSource()
            {
                TaskId = 27,
                TaskName = "Staging Deployment",
                ParentID = 26,
                StartDate = new DateTime(2025, 05, 16),
                EndDate = new DateTime(2025, 05, 18),
                Duration = 3,
                Progress = 50
            };

            GanttDataSource Record28 = new GanttDataSource()
            {
                TaskId = 28,
                TaskName = "Production Deployment",
                ParentID = 26,
                StartDate = new DateTime(2025, 05, 19),
                EndDate = new DateTime(2025, 05, 21),
                Duration = 3,
                Progress = 20,
                Predecessor = "27"
            };

            GanttDataSource Record29 = new GanttDataSource()
            {
                TaskId = 29,
                TaskName = "Verification",
                ParentID = 28,
                StartDate = new DateTime(2025, 05, 22),
                EndDate = new DateTime(2025, 05, 23),
                Duration = 2,
                Progress = 0,
                Predecessor = "28"
            };

            GanttDataSource Record30 = new GanttDataSource()
            {
                TaskId = 30,
                TaskName = "Project Closure",
                ParentID = 26,
                StartDate = new DateTime(2025, 05, 24),
                EndDate = new DateTime(2025, 05, 25),
                Duration = 2,
                Progress = 0,
                Predecessor = "29"
            };

            GanttDataSourceCollection.Add(Record1);
            GanttDataSourceCollection.Add(Record2);
            GanttDataSourceCollection.Add(Record3);
            GanttDataSourceCollection.Add(Record4);
            GanttDataSourceCollection.Add(Record5);
            GanttDataSourceCollection.Add(Record6);
            GanttDataSourceCollection.Add(Record7);
            GanttDataSourceCollection.Add(Record8);
            GanttDataSourceCollection.Add(Record9);
            GanttDataSourceCollection.Add(Record10);
            GanttDataSourceCollection.Add(Record11);
            GanttDataSourceCollection.Add(Record12);
            GanttDataSourceCollection.Add(Record13);
            GanttDataSourceCollection.Add(Record14);
            GanttDataSourceCollection.Add(Record15);
            GanttDataSourceCollection.Add(Record16);
            GanttDataSourceCollection.Add(Record17);
            GanttDataSourceCollection.Add(Record18);
            GanttDataSourceCollection.Add(Record19);
            GanttDataSourceCollection.Add(Record20);
            GanttDataSourceCollection.Add(Record21);
            GanttDataSourceCollection.Add(Record22);
            GanttDataSourceCollection.Add(Record23);
            GanttDataSourceCollection.Add(Record24);
            GanttDataSourceCollection.Add(Record25);
            GanttDataSourceCollection.Add(Record26);
            GanttDataSourceCollection.Add(Record27);
            GanttDataSourceCollection.Add(Record28);
            GanttDataSourceCollection.Add(Record29);
            GanttDataSourceCollection.Add(Record30);

            return GanttDataSourceCollection;
        }

        public static List<GanttDataSource> ResourceViewData()
        {
            List<GanttDataSource> GanttResourceSampleCollection = new List<GanttDataSource>();

            GanttDataSource Record1 = new GanttDataSource()
            {
                TaskId = 1,
                TaskName = "Project initiation",
                StartDate = new DateTime(2025, 03, 29),
                EndDate = new DateTime(2025, 04, 21),
                SubTasks = new List<GanttDataSource>(),
            };
            GanttDataSource Record1Child1 = new GanttDataSource()
            {
                TaskId = 2,
                TaskName = "Identify site location",
                StartDate = new DateTime(2025, 03, 29),
                Duration = 3,
                Progress = 30,
                Work = 10,
                Resources = new List<ResourceModel>
                {
                   new ResourceModel{  ResourceId = 1, ResourceUnit = 50 }
                }
            };
            GanttDataSource Record1Child2 = new GanttDataSource()
            {
                TaskId = 3,
                TaskName = "Perform soil test",
                StartDate = new DateTime(2025, 03, 29),
                Duration = 4,
                Progress = 30,
                Work = 20,
                Resources = new List<ResourceModel>
                {
                   new ResourceModel {  ResourceId = 2, ResourceUnit = 70 }
                }
            };
            GanttDataSource Record1Child3 = new GanttDataSource()
            {
                TaskId = 4,
                TaskName = "Soil test approval",
                StartDate = new DateTime(2025, 03, 29),
                Duration = 4,
                Progress = 30,
                Work = 10,
                Resources = new List<ResourceModel> {
                   new ResourceModel { ResourceId = 1, ResourceUnit = 75 },
                },
                Predecessor = "2"

            };
            Record1.SubTasks.Add(Record1Child1);
            Record1.SubTasks.Add(Record1Child2);
            Record1.SubTasks.Add(Record1Child3);

            GanttDataSource Record2 = new GanttDataSource()
            {
                TaskId = 5,
                TaskName = "Project estimation",
                StartDate = new DateTime(2025, 03, 29),
                EndDate = new DateTime(2025, 04, 21),
                SubTasks = new List<GanttDataSource>(),
            };
            GanttDataSource Record2Child1 = new GanttDataSource()
            {
                TaskId = 6,
                TaskName = "Develop floor plan for estimation",
                StartDate = new DateTime(2025, 03, 29),
                Duration = 3,
                Progress = 30,
                Work = 30,
                Resources = new List<ResourceModel>
                {
                   new ResourceModel{ ResourceId = 2, ResourceUnit = 70 }
                },
                Predecessor = "3FS+2"
            };
            GanttDataSource Record2Child2 = new GanttDataSource()
            {
                TaskId = 7,
                TaskName = "List materials",
                StartDate = new DateTime(2025, 04, 08),
                Duration = 12,
                Progress = 30,
                Work = 40,
                Resources = new List<ResourceModel>
                {
                   new ResourceModel{ ResourceId = 6, ResourceUnit = 40 }
                }
            };
            GanttDataSource Record2Child3 = new GanttDataSource()
            {
                TaskId = 8,
                TaskName = "Estimation approval",
                StartDate = new DateTime(2025, 04, 03),
                Duration = 10,
                Progress = 30,
                Work = 60,
                Resources = new List<ResourceModel>
                {
                   new ResourceModel{ ResourceId = 5, ResourceUnit = 75 }
                }
            };
            GanttDataSource Record2Child4 = new GanttDataSource()
            {
                TaskId = 9,
                TaskName = "Excavate for foundations",
                StartDate = new DateTime(2025, 04, 01),
                Duration = 4,
                Progress = 30,
                Work = 32,
                Resources = new List<ResourceModel>
                {
                    new ResourceModel { ResourceId = 4, ResourceUnit = 100 }
                }
            };
            GanttDataSource Record2Child5 = new GanttDataSource()
            {
                TaskId = 10,
                TaskName = "Install plumbing grounds",
                StartDate = new DateTime(2025, 04, 01),
                Duration = 4,
                Progress = 30,
                Predecessor = "9SS",
                Work = 32,
                Resources = new List<ResourceModel>
                {
                    new ResourceModel { ResourceId = 3, ResourceUnit = 100 }
                }
            };
            GanttDataSource Record2Child6 = new GanttDataSource()
            {
                TaskId = 11,
                TaskName = "Dig footer",
                StartDate = new DateTime(2025, 04, 08),
                Duration = 3,
                Work = 24,
                Resources = new List<ResourceModel>
                {
                    new ResourceModel { ResourceId = 2, ResourceUnit = 100 }
                }
            };
            GanttDataSource Record2Child7 = new GanttDataSource()
            {
                TaskId = 12,
                TaskName = "Electrical utilites",
                StartDate = new DateTime(2025, 04, 03),
                Duration = 4,
                Progress = 30,
                Work = 32,
                Resources = new List<ResourceModel>
                {
                    new ResourceModel { ResourceId = 3, ResourceUnit = 100 }
                }
            };
            Record2.SubTasks.Add(Record2Child1);
            Record2.SubTasks.Add(Record2Child2);
            Record2.SubTasks.Add(Record2Child3);
            Record2.SubTasks.Add(Record2Child4);
            Record2.SubTasks.Add(Record2Child5);
            Record2.SubTasks.Add(Record2Child6);
            Record2.SubTasks.Add(Record2Child7);

            GanttDataSource Record3 = new GanttDataSource()
            {
                TaskId = 13,
                TaskName = "Sign contract",
                StartDate = new DateTime(2025, 04, 01),
                Duration = 1,
                Progress = 30,
            };
            GanttResourceSampleCollection.Add(Record1);
            GanttResourceSampleCollection.Add(Record2);
            GanttResourceSampleCollection.Add(Record3);
            return GanttResourceSampleCollection;
        }
        public static List<GanttDataSource> TaskModeData()
        {
            List<GanttDataSource> GanttDataSourceCollection = new List<GanttDataSource>();

            GanttDataSource Record1 = new GanttDataSource()
            {
                TaskId = 1,
                TaskName = "Parent task 1",
                StartDate = new DateTime(2025, 02, 27),
                EndDate = new DateTime(2025, 03, 03),
                Progress = 40,
                IsManual = true,
                ResourceId = new int[] { 1 },
                SubTasks = new List<GanttDataSource>(),
            };
            GanttDataSource Record1Child1 = new GanttDataSource()
            {
                TaskId = 2,
                TaskName = "Child task 1",
                StartDate = new DateTime(2025, 02, 27),
                EndDate = new DateTime(2025, 03, 03),
                Progress = 40,
                ResourceId = new int[] { 2, 3 },
            };
            GanttDataSource Record1Child2 = new GanttDataSource()
            {
                TaskId = 3,
                TaskName = "Child task 2",
                StartDate = new DateTime(2025, 02, 26),
                EndDate = new DateTime(2025, 03, 03),
                Progress = 40,
                IsManual = true
            };
            GanttDataSource Record1Child3 = new GanttDataSource()
            {
                TaskId = 4,
                TaskName = "Child task 3",
                StartDate = new DateTime(2025, 02, 27),
                Duration = 5,
                Progress = 40,
                EndDate = new DateTime(2025, 03, 03)
            };
            Record1.SubTasks.Add(Record1Child1);
            Record1.SubTasks.Add(Record1Child2);
            Record1.SubTasks.Add(Record1Child3);

            GanttDataSource Record2 = new GanttDataSource()
            {
                TaskId = 5,
                TaskName = "Parent task 2",
                StartDate = new DateTime(2025, 03, 05),
                EndDate = new DateTime(2025, 03, 09),
                Progress = 40,
                IsManual = true,
                SubTasks = new List<GanttDataSource>(),
            };
            GanttDataSource Record2Child1 = new GanttDataSource()
            {
                TaskId = 6,
                TaskName = "Child task 1",
                StartDate = new DateTime(2025, 03, 06),
                EndDate = new DateTime(2025, 03, 09),
                Progress = 40,
            };
            GanttDataSource Record2Child2 = new GanttDataSource()
            {
                TaskId = 7,
                TaskName = "Child task 2",
                StartDate = new DateTime(2025, 03, 06),
                EndDate = new DateTime(2025, 03, 09),
                Progress = 40
            };
            GanttDataSource Record2Child3 = new GanttDataSource()
            {
                TaskId = 8,
                TaskName = "Child task 3",
                StartDate = new DateTime(2025, 02, 28),
                EndDate = new DateTime(2025, 03, 05),
                Progress = 40,
                IsManual = true
            };
            GanttDataSource Record2Child4 = new GanttDataSource()
            {
                TaskId = 9,
                TaskName = "Child task 4",
                StartDate = new DateTime(2025, 03, 04),
                EndDate = new DateTime(2025, 03, 09),
                Progress = 40,
                IsManual = true
            };
            Record2.SubTasks.Add(Record2Child1);
            Record2.SubTasks.Add(Record2Child2);
            Record2.SubTasks.Add(Record2Child3);
            Record2.SubTasks.Add(Record2Child4);

            GanttDataSource Record3 = new GanttDataSource()
            {
                TaskId = 10,
                TaskName = "Parent task 3",
                StartDate = new DateTime(2025, 03, 13),
                EndDate = new DateTime(2025, 03, 17),
                Progress = 40,
                IsManual = true,
                SubTasks = new List<GanttDataSource>(),
            };
            GanttDataSource Record3Child1 = new GanttDataSource()
            {
                TaskId = 11,
                TaskName = "Child task 1",
                StartDate = new DateTime(2025, 03, 13),
                EndDate = new DateTime(2025, 03, 17),
                Progress = 40
            };
            GanttDataSource Record3Child2 = new GanttDataSource()
            {
                TaskId = 12,
                TaskName = "Child task 2",
                StartDate = new DateTime(2025, 03, 13),
                EndDate = new DateTime(2025, 03, 17),
                Progress = 40
            };
            GanttDataSource Record3Child3 = new GanttDataSource()
            {
                TaskId = 13,
                TaskName = "Child task 3",
                StartDate = new DateTime(2025, 03, 13),
                EndDate = new DateTime(2025, 03, 17),
                Progress = 40
            };
            GanttDataSource Record3Child4 = new GanttDataSource()
            {
                TaskId = 14,
                TaskName = "Child task 4",
                StartDate = new DateTime(2025, 03, 12),
                EndDate = new DateTime(2025, 03, 17),
                Progress = 40,
                IsManual = true
            };
            GanttDataSource Record3Child5 = new GanttDataSource()
            {
                TaskId = 15,
                TaskName = "Child task 5",
                StartDate = new DateTime(2025, 03, 13),
                EndDate = new DateTime(2025, 03, 17),
                Progress = 40,
            };
            Record3.SubTasks.Add(Record3Child1);
            Record3.SubTasks.Add(Record3Child2);
            Record3.SubTasks.Add(Record3Child3);
            Record3.SubTasks.Add(Record3Child4);
            Record3.SubTasks.Add(Record3Child5);

            GanttDataSourceCollection.Add(Record1);
            GanttDataSourceCollection.Add(Record2);
            GanttDataSourceCollection.Add(Record3);
            return GanttDataSourceCollection;
        }
        public static List<GanttDataSource> MultiTaskbarData()
        {
            List<GanttDataSource> GanttDataSourceCollection = new List<GanttDataSource>();

            // Existing Record 1: Project Initiation
            GanttDataSource Record1 = new GanttDataSource()
            {
                TaskId = 1,
                TaskName = "Project initiation",
                StartDate = new DateTime(2025, 03, 29),
                EndDate = new DateTime(2025, 04, 21),
                SubTasks = new List<GanttDataSource>(),
            };
            GanttDataSource Record1Child1 = new GanttDataSource()
            {
                TaskId = 2,
                TaskName = "Identify site location",
                StartDate = new DateTime(2025, 03, 29),
                Duration = 3,
                Progress = 30,
                Work = 10,
                Resources = new List<ResourceModel>
            {
                new ResourceModel { ResourceId = 1, ResourceUnit = 50 }
            }
            };
            GanttDataSource Record1Child2 = new GanttDataSource()
            {
                TaskId = 3,
                TaskName = "Perform soil test",
                StartDate = new DateTime(2025, 04, 03),
                Duration = 4,
                Resources = new List<ResourceModel>
            {
                new ResourceModel { ResourceId = 1, ResourceUnit = 70 }
            },
                Predecessor = "2",
                Progress = 30,
                Work = 20
            };
            GanttDataSource Record1Child3 = new GanttDataSource()
            {
                TaskId = 4,
                TaskName = "Soil test approval",
                StartDate = new DateTime(2025, 04, 09),
                Duration = 4,
                Resources = new List<ResourceModel>
            {
                new ResourceModel { ResourceId = 1, ResourceUnit = 25 }
            },
                Predecessor = "3",
                Progress = 30,
                Work = 10
            };
            Record1.SubTasks.Add(Record1Child1);
            Record1.SubTasks.Add(Record1Child2);
            Record1.SubTasks.Add(Record1Child3);

            // Existing Record 2: Project Estimation
            GanttDataSource Record2 = new GanttDataSource()
            {
                TaskId = 5,
                TaskName = "Project estimation",
                StartDate = new DateTime(2025, 03, 29),
                EndDate = new DateTime(2025, 04, 21),
                SubTasks = new List<GanttDataSource>()
            };
            GanttDataSource Record2Child1 = new GanttDataSource()
            {
                TaskId = 6,
                TaskName = "Develop floor plan for estimation",
                StartDate = new DateTime(2025, 04, 01),
                Duration = 5,
                Progress = 30,
                Resources = new List<ResourceModel>
            {
                new ResourceModel { ResourceId = 2, ResourceUnit = 50 }
            },
                Work = 50
            };
            GanttDataSource Record2Child2 = new GanttDataSource()
            {
                TaskId = 7,
                TaskName = "List materials",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 4,
                Resources = new List<ResourceModel>
            {
                new ResourceModel { ResourceId = 2, ResourceUnit = 40 }
            },
                Predecessor = "6FS-2",
                Progress = 30,
                Work = 40
            };
            GanttDataSource Record2Child3 = new GanttDataSource()
            {
                TaskId = 8,
                TaskName = "Estimation approval",
                StartDate = new DateTime(2025, 04, 09),
                Duration = 4,
                Resources = new List<ResourceModel>
            {
                new ResourceModel { ResourceId = 2, ResourceUnit = 75 }
            },
                Predecessor = "7FS-1",
                Progress = 30,
                Work = 60
            };
            Record2.SubTasks.Add(Record2Child1);
            Record2.SubTasks.Add(Record2Child2);
            Record2.SubTasks.Add(Record2Child3);

            // Existing Record 3: Site Work
            GanttDataSource Record3 = new GanttDataSource()
            {
                TaskId = 9,
                TaskName = "Site work",
                StartDate = new DateTime(2025, 04, 04),
                EndDate = new DateTime(2025, 04, 21),
                SubTasks = new List<GanttDataSource>()
            };
            GanttDataSource Record3Child1 = new GanttDataSource()
            {
                TaskId = 10,
                TaskName = "Install temporary power service",
                StartDate = new DateTime(2025, 04, 01),
                Duration = 14,
                Progress = 30,
                Work = 112,
                Resources = new List<ResourceModel>
            {
                new ResourceModel { ResourceId = 3, ResourceUnit = 100 }
            },
            };
            GanttDataSource Record3Child2 = new GanttDataSource()
            {
                TaskId = 11,
                TaskName = "Clear the building site",
                StartDate = new DateTime(2025, 04, 08),
                Duration = 9,
                Progress = 30,
                Predecessor = "10FS-2",
                Work = 72,
                Resources = new List<ResourceModel>
            {
                new ResourceModel { ResourceId = 3, ResourceUnit = 100 }
            },
            };
            GanttDataSource Record3Child3 = new GanttDataSource()
            {
                TaskId = 12,
                TaskName = "Sign contract",
                StartDate = new DateTime(2025, 04, 12),
                Duration = 5,
                Work = 40,
                Resources = new List<ResourceModel>
            {
                new ResourceModel { ResourceId = 3, ResourceUnit = 100 }
            },
                Predecessor = "11FS-2"
            };
            Record3.SubTasks.Add(Record3Child1);
            Record3.SubTasks.Add(Record3Child2);
            Record3.SubTasks.Add(Record3Child3);

            // Existing Record 4: Foundation
            GanttDataSource Record4 = new GanttDataSource()
            {
                TaskId = 13,
                TaskName = "Foundation",
                StartDate = new DateTime(2025, 04, 01),
                EndDate = new DateTime(2025, 04, 21),
                SubTasks = new List<GanttDataSource>()
            };
            GanttDataSource Record4Child1 = new GanttDataSource()
            {
                TaskId = 14,
                TaskName = "Excavate for foundations",
                StartDate = new DateTime(2025, 04, 01),
                Duration = 2,
                Progress = 30,
                Work = 16,
                Resources = new List<ResourceModel>
            {
                new ResourceModel { ResourceId = 4, ResourceUnit = 100 }
            }
            };
            GanttDataSource Record4Child2 = new GanttDataSource()
            {
                TaskId = 15,
                TaskName = "Dig footer",
                StartDate = new DateTime(2025, 04, 04),
                Duration = 2,
                Work = 16,
                Predecessor = "14FS+1",
                Resources = new List<ResourceModel>
            {
                new ResourceModel { ResourceId = 4, ResourceUnit = 100 }
            }
            };
            GanttDataSource Record4Child3 = new GanttDataSource()
            {
                TaskId = 16,
                TaskName = "Install plumbing grounds",
                StartDate = new DateTime(2025, 04, 08),
                Duration = 2,
                Progress = 30,
                Work = 16,
                Predecessor = "15",
                Resources = new List<ResourceModel>
            {
                new ResourceModel { ResourceId = 4, ResourceUnit = 100 }
            }
            };
            Record4.SubTasks.Add(Record4Child1);
            Record4.SubTasks.Add(Record4Child2);
            Record4.SubTasks.Add(Record4Child3);

            // Existing Record 5: Framing
            GanttDataSource Record5 = new GanttDataSource()
            {
                TaskId = 17,
                TaskName = "Framing",
                StartDate = new DateTime(2025, 04, 04),
                EndDate = new DateTime(2025, 04, 21),
                SubTasks = new List<GanttDataSource>()
            };
            GanttDataSource Record5Child1 = new GanttDataSource()
            {
                TaskId = 18,
                TaskName = "Add load-bearing structure",
                StartDate = new DateTime(2025, 04, 03),
                Duration = 2,
                Work = 16,
                Progress = 30,
                Resources = new List<ResourceModel>
            {
                new ResourceModel { ResourceId = 5, ResourceUnit = 100 }
            }
            };
            GanttDataSource Record5Child2 = new GanttDataSource()
            {
                TaskId = 19,
                TaskName = "Natural gas utilities",
                StartDate = new DateTime(2025, 04, 08),
                Duration = 4,
                Work = 16,
                Predecessor = "18",
                Resources = new List<ResourceModel>
            {
                new ResourceModel { ResourceId = 5, ResourceUnit = 100 }
            }
            };
            GanttDataSource Record5Child3 = new GanttDataSource()
            {
                TaskId = 20,
                TaskName = "Electrical utilities",
                StartDate = new DateTime(2025, 04, 11),
                Duration = 2,
                Progress = 30,
                Work = 16,
                Predecessor = "19FS+1",
                Resources = new List<ResourceModel>
            {
                new ResourceModel { ResourceId = 5, ResourceUnit = 100 }
            }
            };
            Record5.SubTasks.Add(Record5Child1);
            Record5.SubTasks.Add(Record5Child2);
            Record5.SubTasks.Add(Record5Child3);

            // New Record 6: Roofing
            GanttDataSource Record6 = new GanttDataSource()
            {
                TaskId = 21,
                TaskName = "Roofing",
                StartDate = new DateTime(2025, 04, 22),
                EndDate = new DateTime(2025, 04, 27),
                SubTasks = new List<GanttDataSource>()
            };
            GanttDataSource Record6Child1 = new GanttDataSource()
            {
                TaskId = 22,
                TaskName = "Install roof sheathing",
                StartDate = new DateTime(2025, 04, 22),
                Duration = 3,
                Progress = 0,
                Work = 24,
                Resources = new List<ResourceModel>
            {
                new ResourceModel { ResourceId = 1, ResourceUnit = 75 }
            },
                Predecessor = "20FS"
            };
            GanttDataSource Record6Child2 = new GanttDataSource()
            {
                TaskId = 23,
                TaskName = "Lay roofing material",
                StartDate = new DateTime(2025, 04, 24),
                Duration = 2,
                Progress = 0,
                Work = 16,
                Resources = new List<ResourceModel>
            {
                new ResourceModel { ResourceId = 2, ResourceUnit = 100 }
            },
                Predecessor = "22FS"
            };
            GanttDataSource Record6Child3 = new GanttDataSource()
            {
                TaskId = 24,
                TaskName = "Roofing inspection",
                StartDate = new DateTime(2025, 04, 26),
                Duration = 2,
                Progress = 0,
                Work = 16,
                Resources = new List<ResourceModel>
            {
                new ResourceModel { ResourceId = 3, ResourceUnit = 50 }
            },
                Predecessor = "23FS"
            };
            Record6.SubTasks.Add(Record6Child1);
            Record6.SubTasks.Add(Record6Child2);
            Record6.SubTasks.Add(Record6Child3);

            // New Record 7: Exterior Finishing
            GanttDataSource Record7 = new GanttDataSource()
            {
                TaskId = 25,
                TaskName = "Exterior finishing",
                StartDate = new DateTime(2025, 04, 22),
                EndDate = new DateTime(2025, 04, 28),
                SubTasks = new List<GanttDataSource>()
            };
            GanttDataSource Record7Child1 = new GanttDataSource()
            {
                TaskId = 26,
                TaskName = "Install siding",
                StartDate = new DateTime(2025, 04, 22),
                Duration = 3,
                Progress = 0,
                Work = 24,
                Resources = new List<ResourceModel>
            {
                new ResourceModel { ResourceId = 4, ResourceUnit = 100 }
            },
                Predecessor = "24FS"
            };
            GanttDataSource Record7Child2 = new GanttDataSource()
            {
                TaskId = 27,
                TaskName = "Exterior painting",
                StartDate = new DateTime(2025, 04, 24),
                Duration = 3,
                Progress = 0,
                Work = 24,
                Resources = new List<ResourceModel>
            {
                new ResourceModel { ResourceId = 5, ResourceUnit = 75 }
            },
                Predecessor = "26FS"
            };
            GanttDataSource Record7Child3 = new GanttDataSource()
            {
                TaskId = 28,
                TaskName = "Install windows",
                StartDate = new DateTime(2025, 04, 26),
                Duration = 2,
                Progress = 0,
                Work = 16,
                Resources = new List<ResourceModel>
            {
                new ResourceModel { ResourceId = 1, ResourceUnit = 100 }
            },
                Predecessor = "27FS"
            };
            Record7.SubTasks.Add(Record7Child1);
            Record7.SubTasks.Add(Record7Child2);
            Record7.SubTasks.Add(Record7Child3);

            // New Record 8: Interior Finishing
            GanttDataSource Record8 = new GanttDataSource()
            {
                TaskId = 29,
                TaskName = "Interior finishing",
                StartDate = new DateTime(2025, 04, 25),
                EndDate = new DateTime(2025, 04, 30),
                SubTasks = new List<GanttDataSource>()
            };
            GanttDataSource Record8Child1 = new GanttDataSource()
            {
                TaskId = 30,
                TaskName = "Install drywall",
                StartDate = new DateTime(2025, 04, 25),
                Duration = 3,
                Progress = 0,
                Work = 24,
                Resources = new List<ResourceModel>
            {
                new ResourceModel { ResourceId = 2, ResourceUnit = 100 }
            },
                Predecessor = "28FS"
            };
            GanttDataSource Record8Child2 = new GanttDataSource()
            {
                TaskId = 31,
                TaskName = "Interior painting",
                StartDate = new DateTime(2025, 04, 27),
                Duration = 2,
                Progress = 0,
                Work = 16,
                Resources = new List<ResourceModel>
            {
                new ResourceModel { ResourceId = 3, ResourceUnit = 75 }
            },
                Predecessor = "30FS"
            };
            GanttDataSource Record8Child3 = new GanttDataSource()
            {
                TaskId = 32,
                TaskName = "Install flooring",
                StartDate = new DateTime(2025, 04, 29),
                Duration = 2,
                Progress = 0,
                Work = 16,
                Resources = new List<ResourceModel>
            {
                new ResourceModel { ResourceId = 4, ResourceUnit = 100 }
            },
                Predecessor = "31FS"
            };
            Record8.SubTasks.Add(Record8Child1);
            Record8.SubTasks.Add(Record8Child2);
            Record8.SubTasks.Add(Record8Child3);

            // New Record 9: Plumbing Installation
            GanttDataSource Record9 = new GanttDataSource()
            {
                TaskId = 33,
                TaskName = "Plumbing installation",
                StartDate = new DateTime(2025, 04, 25),
                Duration = 3,
                Progress = 0,
                Work = 24,
                Resources = new List<ResourceModel>
            {
                new ResourceModel { ResourceId = 5, ResourceUnit = 100 }
            },
                Predecessor = "32FS"
            };

            // New Record 10: Electrical Installation
            GanttDataSource Record10 = new GanttDataSource()
            {
                TaskId = 34,
                TaskName = "Electrical installation",
                StartDate = new DateTime(2025, 04, 27),
                Duration = 3,
                Progress = 0,
                Work = 24,
                Resources = new List<ResourceModel>
            {
                new ResourceModel { ResourceId = 1, ResourceUnit = 100 }
            },
                Predecessor = "33FS"
            };

            // New Record 11: Final Inspection
            GanttDataSource Record11 = new GanttDataSource()
            {
                TaskId = 35,
                TaskName = "Final inspection",
                StartDate = new DateTime(2025, 04, 30),
                Duration = 1,
                Progress = 0,
                Work = 8,
                Resources = new List<ResourceModel>
            {
                new ResourceModel { ResourceId = 2, ResourceUnit = 50 }
            },
                Predecessor = "34FS"
            };

            // Add all records to the collection
            GanttDataSourceCollection.Add(Record1);
            GanttDataSourceCollection.Add(Record2);
            GanttDataSourceCollection.Add(Record3);
            GanttDataSourceCollection.Add(Record4);
            GanttDataSourceCollection.Add(Record5);
            GanttDataSourceCollection.Add(Record6);
            GanttDataSourceCollection.Add(Record7);
            GanttDataSourceCollection.Add(Record8);
            GanttDataSourceCollection.Add(Record9);
            GanttDataSourceCollection.Add(Record10);
            GanttDataSourceCollection.Add(Record11);

            return GanttDataSourceCollection;
        }

        public static List<ResourceGroupCollection> MultitaskbarResource()
        {
            List<ResourceGroupCollection> GanttResourcesCollection = new List<ResourceGroupCollection>();

            ResourceGroupCollection Record1 = new ResourceGroupCollection()
            {
                ResourceId = 1,
                ResourceName = "Martin Tamer",
                ResourceGroup = "Planning Team",
                IsExpand = "false"
            };
            ResourceGroupCollection Record2 = new ResourceGroupCollection()
            {
                ResourceId = 2,
                ResourceName = "Rose Fuller",
                ResourceGroup = "Testing Team",
                IsExpand = "true"
            };
            ResourceGroupCollection Record3 = new ResourceGroupCollection()
            {
                ResourceId = 3,
                ResourceName = "Margaret Buchanan",
                ResourceGroup = "Approval Team",
                IsExpand = "false"
            };
            ResourceGroupCollection Record4 = new ResourceGroupCollection()
            {
                ResourceId = 4,
                ResourceName = "Fuller King",
                ResourceGroup = "Development Team",
                IsExpand = "false"
            };
            ResourceGroupCollection Record5 = new ResourceGroupCollection()
            {
                ResourceId = 5,
                ResourceName = "Davolio Fuller",
                ResourceGroup = "Approval Team",
                IsExpand = "true"
            };
            GanttResourcesCollection.Add(Record1);
            GanttResourcesCollection.Add(Record2);
            GanttResourcesCollection.Add(Record3);
            GanttResourcesCollection.Add(Record4);
            GanttResourcesCollection.Add(Record5);
            return GanttResourcesCollection;
        }
        public static List<GanttDataSource> SplitTasksData()
        {
            List<GanttDataSource> GanttDataSourceCollection = new List<GanttDataSource>();

            // Existing Record 1: Project Schedule
            GanttDataSource Record1 = new GanttDataSource()
            {
                TaskId = 1,
                TaskName = "Project schedule",
                StartDate = new DateTime(2025, 02, 04),
                EndDate = new DateTime(2025, 03, 10),
                SubTasks = new List<GanttDataSource>(),
            };

            // Existing Record 2: Planning
            GanttDataSource Record2 = new GanttDataSource()
            {
                TaskId = 2,
                TaskName = "Planning",
                StartDate = new DateTime(2025, 02, 04),
                SubTasks = new List<GanttDataSource>(),
            };
            GanttDataSource Record2Child1 = new GanttDataSource()
            {
                TaskId = 3,
                TaskName = "Plan timeline",
                StartDate = new DateTime(2025, 02, 04),
                EndDate = new DateTime(2025, 02, 10),
                Duration = 10,
                Progress = 60,
                Segments = new List<GanttSegment>
            {
                new GanttSegment { StartDate = new DateTime(2025, 02, 04), Duration = 2 },
                new GanttSegment { StartDate = new DateTime(2025, 02, 05), Duration = 5 },
                new GanttSegment { StartDate = new DateTime(2025, 02, 08), Duration = 3 }
            }
            };
            GanttDataSource Record2Child2 = new GanttDataSource()
            {
                TaskId = 4,
                TaskName = "Plan budget",
                StartDate = new DateTime(2025, 02, 04),
                EndDate = new DateTime(2025, 02, 10),
                Duration = 10,
                Progress = 90
            };
            GanttDataSource Record2Child3 = new GanttDataSource()
            {
                TaskId = 5,
                TaskName = "Allocate resources",
                StartDate = new DateTime(2025, 02, 04),
                EndDate = new DateTime(2025, 02, 10),
                Duration = 10,
                Progress = 75,
                Segments = new List<GanttSegment>
            {
                new GanttSegment { StartDate = new DateTime(2025, 02, 04), Duration = 4 },
                new GanttSegment { StartDate = new DateTime(2025, 02, 08), Duration = 2 }
            }
            };
            GanttDataSource Record2Child4 = new GanttDataSource()
            {
                TaskId = 6,
                TaskName = "Planning complete",
                StartDate = new DateTime(2025, 02, 21),
                EndDate = new DateTime(2025, 02, 21),
                Duration = 0,
                Predecessor = "3FS,5FS"
            };
            Record2.SubTasks.Add(Record2Child1);
            Record2.SubTasks.Add(Record2Child2);
            Record2.SubTasks.Add(Record2Child3);
            Record2.SubTasks.Add(Record2Child4);

            // Existing Record 3: Design
            GanttDataSource Record3 = new GanttDataSource()
            {
                TaskId = 7,
                TaskName = "Design",
                StartDate = new DateTime(2025, 02, 25),
                SubTasks = new List<GanttDataSource>(),
            };
            GanttDataSource Record3Child1 = new GanttDataSource()
            {
                TaskId = 8,
                TaskName = "Software specification",
                StartDate = new DateTime(2025, 02, 25),
                EndDate = new DateTime(2025, 03, 02),
                Duration = 5,
                Progress = 60,
                Predecessor = "6FS"
            };
            GanttDataSource Record3Child2 = new GanttDataSource()
            {
                TaskId = 9,
                TaskName = "Develop prototype",
                StartDate = new DateTime(2025, 02, 25),
                EndDate = new DateTime(2025, 03, 02),
                Duration = 5,
                Progress = 100,
                Predecessor = "6FS",
                Segments = new List<GanttSegment>
            {
                new GanttSegment { StartDate = new DateTime(2025, 02, 25), Duration = 2 },
                new GanttSegment { StartDate = new DateTime(2025, 02, 28), Duration = 3 }
            }
            };
            GanttDataSource Record3Child3 = new GanttDataSource()
            {
                TaskId = 10,
                TaskName = "Get approval from customer",
                StartDate = new DateTime(2025, 02, 25),
                EndDate = new DateTime(2025, 03, 01),
                Duration = 4,
                Progress = 100,
                Predecessor = "9FS"
            };
            GanttDataSource Record3Child4 = new GanttDataSource()
            {
                TaskId = 11,
                TaskName = "Design complete",
                StartDate = new DateTime(2025, 02, 25),
                EndDate = new DateTime(2025, 02, 25),
                Duration = 0,
                Predecessor = "10FS"
            };
            Record3.SubTasks.Add(Record3Child1);
            Record3.SubTasks.Add(Record3Child2);
            Record3.SubTasks.Add(Record3Child3);
            Record3.SubTasks.Add(Record3Child4);

            // New Record 4: Implementation
            GanttDataSource Record4 = new GanttDataSource()
            {
                TaskId = 12,
                TaskName = "Implementation",
                StartDate = new DateTime(2025, 03, 03),
                EndDate = new DateTime(2025, 03, 10),
                SubTasks = new List<GanttDataSource>()
            };
            GanttDataSource Record4Child1 = new GanttDataSource()
            {
                TaskId = 13,
                TaskName = "Develop core modules",
                StartDate = new DateTime(2025, 03, 03),
                EndDate = new DateTime(2025, 03, 07),
                Duration = 5,
                Progress = 80,
                Predecessor = "11FS",
                Segments = new List<GanttSegment>
            {
                new GanttSegment { StartDate = new DateTime(2025, 03, 03), Duration = 2 },
                new GanttSegment { StartDate = new DateTime(2025, 03, 05), Duration = 3 }
            }
            };
            GanttDataSource Record4Child2 = new GanttDataSource()
            {
                TaskId = 14,
                TaskName = "Integrate modules",
                StartDate = new DateTime(2025, 03, 04),
                EndDate = new DateTime(2025, 03, 08),
                Duration = 5,
                Progress = 70,
                Predecessor = "13FS"
            };
            GanttDataSource Record4Child3 = new GanttDataSource()
            {
                TaskId = 15,
                TaskName = "Implementation review",
                StartDate = new DateTime(2025, 03, 09),
                EndDate = new DateTime(2025, 03, 09),
                Duration = 0,
                Predecessor = "14FS"
            };
            Record4.SubTasks.Add(Record4Child1);
            Record4.SubTasks.Add(Record4Child2);
            Record4.SubTasks.Add(Record4Child3);

            // New Record 5: Testing
            GanttDataSource Record5 = new GanttDataSource()
            {
                TaskId = 16,
                TaskName = "Testing",
                StartDate = new DateTime(2025, 03, 10),
                EndDate = new DateTime(2025, 03, 15),
                SubTasks = new List<GanttDataSource>()
            };
            GanttDataSource Record5Child1 = new GanttDataSource()
            {
                TaskId = 17,
                TaskName = "Unit testing",
                StartDate = new DateTime(2025, 03, 10),
                EndDate = new DateTime(2025, 03, 12),
                Duration = 3,
                Progress = 50,
                Predecessor = "15FS",
                Segments = new List<GanttSegment>
            {
                new GanttSegment { StartDate = new DateTime(2025, 03, 10), Duration = 1 },
                new GanttSegment { StartDate = new DateTime(2025, 03, 11), Duration = 2 }
            }
            };
            GanttDataSource Record5Child2 = new GanttDataSource()
            {
                TaskId = 18,
                TaskName = "Integration testing",
                StartDate = new DateTime(2025, 03, 11),
                EndDate = new DateTime(2025, 03, 14),
                Duration = 4,
                Progress = 40,
                Predecessor = "17FS"
            };
            GanttDataSource Record5Child3 = new GanttDataSource()
            {
                TaskId = 19,
                TaskName = "User acceptance testing",
                StartDate = new DateTime(2025, 03, 13),
                EndDate = new DateTime(2025, 03, 15),
                Duration = 3,
                Progress = 30,
                Predecessor = "18FS"
            };
            GanttDataSource Record5Child4 = new GanttDataSource()
            {
                TaskId = 20,
                TaskName = "Testing complete",
                StartDate = new DateTime(2025, 03, 15),
                EndDate = new DateTime(2025, 03, 15),
                Duration = 0,
                Predecessor = "19FS"
            };
            Record5.SubTasks.Add(Record5Child1);
            Record5.SubTasks.Add(Record5Child2);
            Record5.SubTasks.Add(Record5Child3);
            Record5.SubTasks.Add(Record5Child4);

            // New Record 6: Deployment
            GanttDataSource Record6 = new GanttDataSource()
            {
                TaskId = 21,
                TaskName = "Deployment",
                StartDate = new DateTime(2025, 03, 16),
                EndDate = new DateTime(2025, 03, 20),
                SubTasks = new List<GanttDataSource>()
            };
            GanttDataSource Record6Child1 = new GanttDataSource()
            {
                TaskId = 22,
                TaskName = "Configure environment",
                StartDate = new DateTime(2025, 03, 16),
                EndDate = new DateTime(2025, 03, 17),
                Duration = 2,
                Progress = 20,
                Predecessor = "20FS"
            };
            GanttDataSource Record6Child2 = new GanttDataSource()
            {
                TaskId = 23,
                TaskName = "Deploy application",
                StartDate = new DateTime(2025, 03, 17),
                EndDate = new DateTime(2025, 03, 18),
                Duration = 2,
                Progress = 10,
                Predecessor = "22FS",
                Segments = new List<GanttSegment>
            {
                new GanttSegment { StartDate = new DateTime(2025, 03, 17), Duration = 1 },
                new GanttSegment { StartDate = new DateTime(2025, 03, 18), Duration = 1 }
            }
            };
            GanttDataSource Record6Child3 = new GanttDataSource()
            {
                TaskId = 24,
                TaskName = "Deployment verification",
                StartDate = new DateTime(2025, 03, 19),
                EndDate = new DateTime(2025, 03, 19),
                Duration = 0,
                Predecessor = "23FS"
            };
            Record6.SubTasks.Add(Record6Child1);
            Record6.SubTasks.Add(Record6Child2);
            Record6.SubTasks.Add(Record6Child3);

            // New Record 7: Training
            GanttDataSource Record7 = new GanttDataSource()
            {
                TaskId = 25,
                TaskName = "Training",
                StartDate = new DateTime(2025, 03, 20),
                EndDate = new DateTime(2025, 03, 22),
                SubTasks = new List<GanttDataSource>()
            };
            GanttDataSource Record7Child1 = new GanttDataSource()
            {
                TaskId = 26,
                TaskName = "User training",
                StartDate = new DateTime(2025, 03, 20),
                EndDate = new DateTime(2025, 03, 21),
                Duration = 2,
                Progress = 10,
                Predecessor = "24FS"
            };
            GanttDataSource Record7Child2 = new GanttDataSource()
            {
                TaskId = 27,
                TaskName = "Admin training",
                StartDate = new DateTime(2025, 03, 20),
                EndDate = new DateTime(2025, 03, 22),
                Duration = 3,
                Progress = 10,
                Predecessor = "24FS",
                Segments = new List<GanttSegment>
            {
                new GanttSegment { StartDate = new DateTime(2025, 03, 20), Duration = 1 },
                new GanttSegment { StartDate = new DateTime(2025, 03, 21), Duration = 2 }
            }
            };
            GanttDataSource Record7Child3 = new GanttDataSource()
            {
                TaskId = 28,
                TaskName = "Training complete",
                StartDate = new DateTime(2025, 03, 22),
                EndDate = new DateTime(2025, 03, 22),
                Duration = 0,
                Predecessor = "26FS,27FS"
            };
            Record7.SubTasks.Add(Record7Child1);
            Record7.SubTasks.Add(Record7Child2);
            Record7.SubTasks.Add(Record7Child3);

            // New Record 8: Client Review
            GanttDataSource Record8 = new GanttDataSource()
            {
                TaskId = 29,
                TaskName = "Client review",
                StartDate = new DateTime(2025, 03, 23),
                EndDate = new DateTime(2025, 03, 23),
                Duration = 1,
                Progress = 0,
                Predecessor = "28FS"
            };

            // New Record 9: Project Handover
            GanttDataSource Record9 = new GanttDataSource()
            {
                TaskId = 30,
                TaskName = "Project handover",
                StartDate = new DateTime(2025, 03, 24),
                EndDate = new DateTime(2025, 03, 24),
                Duration = 0,
                Predecessor = "29FS"
            };

            // Add all subtasks to Project Schedule
            Record1.SubTasks.Add(Record2);
            Record1.SubTasks.Add(Record3);
            Record1.SubTasks.Add(Record4);
            Record1.SubTasks.Add(Record5);
            Record1.SubTasks.Add(Record6);
            Record1.SubTasks.Add(Record7);
            Record1.SubTasks.Add(Record8);
            Record1.SubTasks.Add(Record9);

            // Add Project Schedule to collection
            GanttDataSourceCollection.Add(Record1);

            return GanttDataSourceCollection;
        }
        public static List<GanttDataSource> TimezoneData()
        {
            List<GanttDataSource> GanttDataSourceCollection = new List<GanttDataSource>();

            GanttDataSource Record1 = new GanttDataSource()
            {
                TaskId = 1,
                TaskName = "Project schedule",
                StartDate = new DateTime(2025, 02, 04, 08, 00, 00),
                EndDate = new DateTime(2025, 03, 10)
            };
            GanttDataSource Record2 = new GanttDataSource()
            {
                TaskId = 2,
                TaskName = "Planning",
                StartDate = new DateTime(2025, 02, 04, 08, 00, 00),
                EndDate = new DateTime(2025, 02, 10),
                ParentID = 1
            };
            GanttDataSource Record3 = new GanttDataSource()
            {
                TaskId = 3,
                TaskName = "Plan timeline",
                StartDate = new DateTime(2025, 02, 04, 08, 00, 00),
                EndDate = new DateTime(2025, 02, 10),
                Duration = 6,
                Progress = 60,
                ParentID = 2
            };
            GanttDataSource Record4 = new GanttDataSource()
            {
                TaskId = 4,
                TaskName = "Plan budget",
                StartDate = new DateTime(2025, 02, 04, 08, 00, 00),
                EndDate = new DateTime(2025, 02, 10),
                Duration = 6,
                Progress = 90,
                ParentID = 2
            };
            GanttDataSource Record5 = new GanttDataSource()
            {
                TaskId = 5,
                TaskName = "Allocate resources",
                StartDate = new DateTime(2025, 02, 04, 08, 00, 00),
                EndDate = new DateTime(2025, 02, 10),
                Duration = 6,
                Progress = 75,
                ParentID = 2
            };
            GanttDataSource Record6 = new GanttDataSource()
            {
                TaskId = 6,
                TaskName = "Planning complete",
                StartDate = new DateTime(2025, 02, 06, 08, 00, 00),
                EndDate = new DateTime(2025, 02, 10),
                Duration = 0,
                Predecessor = "3, 4, 5",
                ParentID = 2
            };
            GanttDataSource Record7 = new GanttDataSource()
            {
                TaskId = 7,
                TaskName = "Design",
                StartDate = new DateTime(2025, 02, 13, 08, 00, 00),
                EndDate = new DateTime(2025, 02, 17),
                ParentID = 1
            };
            GanttDataSource Record8 = new GanttDataSource()
            {
                TaskId = 8,
                TaskName = "Software specification",
                StartDate = new DateTime(2025, 02, 13, 08, 00, 00),
                EndDate = new DateTime(2025, 02, 15),
                Duration = 3,
                Progress = 60,
                Predecessor = "6",
                ParentID = 7
            };
            GanttDataSource Record9 = new GanttDataSource()
            {
                TaskId = 9,
                TaskName = "Develop prototype",
                StartDate = new DateTime(2025, 02, 13, 08, 00, 00),
                EndDate = new DateTime(2025, 02, 15),
                Duration = 3,
                Progress = 100,
                Predecessor = "6",
                ParentID = 7
            };
            GanttDataSource Record10 = new GanttDataSource()
            {
                TaskId = 10,
                TaskName = "Get approval from customer",
                StartDate = new DateTime(2025, 02, 16, 08, 00, 00),
                EndDate = new DateTime(2025, 02, 17),
                Duration = 2,
                Progress = 100,
                Predecessor = "9",
                ParentID = 7
            };
            GanttDataSource Record11 = new GanttDataSource()
            {
                TaskId = 11,
                TaskName = "Design complete",
                StartDate = new DateTime(2025, 02, 17, 08, 00, 00),
                EndDate = new DateTime(2025, 02, 17),
                Duration = 0,
                Predecessor = "10",
                ParentID = 7
            };
            GanttDataSourceCollection.Add(Record1);
            GanttDataSourceCollection.Add(Record2);
            GanttDataSourceCollection.Add(Record3);
            GanttDataSourceCollection.Add(Record4);
            GanttDataSourceCollection.Add(Record5);
            GanttDataSourceCollection.Add(Record6);
            GanttDataSourceCollection.Add(Record7);
            GanttDataSourceCollection.Add(Record8);
            GanttDataSourceCollection.Add(Record9);
            GanttDataSourceCollection.Add(Record10);
            GanttDataSourceCollection.Add(Record11);

            return GanttDataSourceCollection;
        }


        public static List<GanttDataSource> ConstraintData()
        {

            List<GanttDataSource> GanttData = new List<GanttDataSource>
                 {
                 new GanttDataSource()
                 {
                 TaskId = 1,
                 TaskName = "Planning and permits",
                 StartDate = new DateTime(2025, 4, 2),
                 EndDate = new DateTime(2025, 4, 10),
                 Duration = 7,
                 Progress = 100,
                 ConstraintType = 0
                 },
                 new GanttDataSource()
                 {
                 TaskId = 2,
                 TaskName = "Site evaluation",
                 StartDate = new DateTime(2025, 4, 2),
                 EndDate = new DateTime(2025, 4, 4),
                 Duration = 2,
                 Progress = 100,
                 ParentID = 1,
                 ConstraintType = 4,
                 ConstraintDate = new DateTime(2025, 4, 2)
                 },
                 new GanttDataSource()
                 {
                 TaskId = 3,
                 TaskName = "Environmental studies",
                 StartDate = new DateTime(2025, 4, 5),
                 EndDate = new DateTime(2025, 4, 7),
                 Duration = 2,
                 Progress = 100,
                 ParentID = 1,
                 Predecessor = "2FS",
                 ConstraintType = 4,
                 ConstraintDate = new DateTime(2025, 4, 5)
                 },
                 new GanttDataSource()
                 {
                 TaskId = 4,
                 TaskName = "Obtain permits",
                 StartDate = new DateTime(2025, 4, 8),
                 EndDate = new DateTime(2025, 4, 10),
                 Duration = 2,
                 Progress = 100,
                 ParentID = 1,
                 Predecessor = "3FS",
                 ConstraintType = 4,
                 ConstraintDate = new DateTime(2025, 4, 8)
                 },
                 new GanttDataSource()
                 {
                 TaskId = 5,
                 TaskName = "Site work",
                 StartDate = new DateTime(2025, 4, 11),
                 EndDate = new DateTime(2025, 4, 13),
                 Duration = 2,
                 Progress = 80,
                 ConstraintType = 0
                 },
                 new GanttDataSource()
                 {
                 TaskId = 6,
                 TaskName = "Clearing and grading",
                 StartDate = new DateTime(2025, 4, 11),
                 EndDate = new DateTime(2025, 4, 12),
                 Duration = 1,
                 Progress = 100,
                 ParentID = 5,
                 ConstraintType = 4,
                 ConstraintDate = new DateTime(2025, 4, 11)
                 },
                 new GanttDataSource()
                 {
                 TaskId = 7,
                 TaskName = "Soil testing",
                 StartDate = new DateTime(2025, 4, 13),
                 EndDate = new DateTime(2025, 4, 13),
                 Duration = 0,
                 Progress = 60,
                 ParentID = 5,
                 Predecessor = "6FS",
                 ConstraintType = 4,
                 ConstraintDate = new DateTime(2025, 4, 13)
                 },
                 new GanttDataSource()
                 {
                 TaskId = 8,
                 TaskName = "Foundation",
                 StartDate = new DateTime(2025, 4, 14),
                 EndDate = new DateTime(2025, 4, 18),
                 Duration = 4,
                 Progress = 50,
                 ConstraintType = 0
                 },
                 new GanttDataSource()
                 {
                 TaskId = 9,
                 TaskName = "Excavation",
                 StartDate = new DateTime(2025, 4, 14),
                 EndDate = new DateTime(2025, 4, 15),
                 Duration = 1,
                 Progress = 100,
                 ParentID = 8,
                 Predecessor = "7FS",
                 ConstraintType = 4,
                 ConstraintDate = new DateTime(2025, 4, 14)
                 },
                 new GanttDataSource()
                 {
                 TaskId = 10,
                 TaskName = "Pour footings",
                 StartDate = new DateTime(2025, 4, 16),
                 EndDate = new DateTime(2025, 4, 17),
                 Duration = 1,
                 Progress = 50,
                 ParentID = 8,
                 Predecessor = "9FS",
                 ConstraintType = 4,
                 ConstraintDate = new DateTime(2025, 4, 16)
                 },
                 new GanttDataSource()
                 {
                 TaskId = 11,
                 TaskName = "Roof installation",
                 StartDate = new DateTime(2025, 5, 15),
                 EndDate = new DateTime(2025, 5, 21),
                 Duration = 7,
                 Progress = 0,
                 ParentID = 10,
                 Predecessor = "9",
                 ConstraintType = 0
                 },
                 new GanttDataSource()
                 {
                 TaskId = 12,
                 TaskName = "Roof inspection",
                 StartDate = new DateTime(2025, 5, 22),
                 EndDate = new DateTime(2025, 5, 23),
                 Duration = 2,
                 Progress = 0,
                 ParentID = 10,
                 Predecessor = "11",
                 ConstraintType = 0
                 },
                 new GanttDataSource()
                 {
                 TaskId = 13,
                 TaskName = "Wall painting",
                 StartDate = new DateTime(2025, 5, 23),
                 EndDate = new DateTime(2025, 5, 29),
                 Duration = 7,
                 Progress = 0,
                 ConstraintType = 0
                 },
                 new GanttDataSource()
                 {
                 TaskId = 14,
                 TaskName = "Window installation",
                 StartDate = new DateTime(2025, 5, 16),
                 EndDate = new DateTime(2025, 5, 20),
                 Duration = 5,
                 Progress = 0,
                 Predecessor = "11",
                 ConstraintType = 4,
                 ConstraintDate = new DateTime(2025, 5, 16)
                 },
                 new GanttDataSource()
                 {
                 TaskId = 15,
                 TaskName = "Door installation",
                 StartDate = new DateTime(2025, 5, 18),
                 EndDate = new DateTime(2025, 5, 22),
                 Duration = 5,
                 Progress = 0,
                 Predecessor = "14",
                 ConstraintType = 4,
                 ConstraintDate = new DateTime(2025, 5, 18)
                 },
                 new GanttDataSource()
                 {
                 TaskId = 16,
                 TaskName = "Flooring",
                 StartDate = new DateTime(2025, 5, 20),
                 EndDate = new DateTime(2025, 5, 25),
                 Duration = 6,
                 Progress = 0,
                 Predecessor = "15",
                 ConstraintType = 0
                 },
                 new GanttDataSource()
                 {
                 TaskId = 17,
                 TaskName = "Plumbing",
                 StartDate = new DateTime(2025, 5, 22),
                 EndDate = new DateTime(2025, 5, 28),
                 Duration = 7,
                 Progress = 0,
                 Predecessor = "16",
                 ConstraintType = 7,
                 ConstraintDate = new DateTime(2025, 5, 22)
                 },
                 new GanttDataSource()
                 {
                 TaskId = 18,
                 TaskName = "Electrical",
                 StartDate = new DateTime(2025, 5, 21),
                 EndDate = new DateTime(2025, 5, 23),
                 Duration = 3,
                 Progress = 0,
                 Predecessor = "17",
                 ConstraintType = 5,
                 ConstraintDate = new DateTime(2025, 5, 21)
                 },
                 new GanttDataSource()
                 {
                 TaskId = 19,
                 TaskName = "Interior finishing",
                 StartDate = new DateTime(2025, 5, 23),
                 EndDate = new DateTime(2025, 5, 28),
                 Duration = 6,
                 Progress = 0,
                 Predecessor = "18",
                 ConstraintType = 0
                 },
                 new GanttDataSource()
                 {
                 TaskId = 20,
                 TaskName = "Exterior work",
                 StartDate = new DateTime(2025, 5, 23),
                 EndDate = new DateTime(2025, 5, 29),
                 Duration = 7,
                 Progress = 0,
                 Predecessor = "19",
                 ConstraintType = 6,
                 ConstraintDate = new DateTime(2025, 5, 29)
                 },
                 new GanttDataSource()
                 {
                 TaskId = 21,
                 TaskName = "Electrical installation",
                 StartDate = new DateTime(2025, 5, 22),
                 EndDate = new DateTime(2025, 5, 24),
                 Duration = 3,
                 Progress = 0,
                 ParentID = 18,
                 Predecessor = "20",
                 ConstraintType = 7,
                 ConstraintDate = new DateTime(2025, 5, 24)
                 },
                 new GanttDataSource()
                 {
                 TaskId = 22,
                 TaskName = "Interior finishing",
                 StartDate = new DateTime(2025, 5, 26),
                 EndDate = new DateTime(2025, 6, 17),
                 Duration = 15,
                 Progress = 0,
                 ConstraintType = 0
                 },
                 new GanttDataSource()
                 {
                 TaskId = 23,
                 TaskName = "Insulation and drywall",
                 StartDate = new DateTime(2025, 5, 26),
                 EndDate = new DateTime(2025, 5, 30),
                 Duration = 5,
                 Progress = 0,
                 ParentID = 22,
                 Predecessor = "21",
                 ConstraintType = 4,
                 ConstraintDate = new DateTime(2025, 5, 26)
                 },
                 new GanttDataSource()
                 {
                 TaskId = 24,
                 TaskName = "Interior painting",
                 StartDate = new DateTime(2025, 6, 3),
                 EndDate = new DateTime(2025, 6, 6),
                 Duration = 4,
                 Progress = 0,
                 ParentID = 22,
                 Predecessor = "23FS",
                 ConstraintType = 6,
                 ConstraintDate = new DateTime(2025, 6, 6)
                 },
                 new GanttDataSource()
                 {
                 TaskId = 25,
                 TaskName = "Flooring installation",
                 StartDate = new DateTime(2025, 6, 6),
                 EndDate = new DateTime(2025, 6, 9),
                 Duration = 4,
                 Progress = 0,
                 ParentID = 22,
                 Predecessor = "24",
                 ConstraintType = 5,
                 ConstraintDate = new DateTime(2025, 6, 6)
                 },
                 new GanttDataSource()
                 {
                 TaskId = 26,
                 TaskName = "Cabinet and fixture setup",
                 StartDate = new DateTime(2025, 6, 10),
                 EndDate = new DateTime(2025, 6, 12),
                 Duration = 3,
                 Progress = 0,
                 ParentID = 22,
                 Predecessor = "25",
                 ConstraintType = 1
                 },
                 new GanttDataSource()
                 {
                 TaskId = 27,
                 TaskName = "Final fixture installation",
                 StartDate = new DateTime(2025, 6, 13),
                 EndDate = new DateTime(2025, 6, 15),
                 Duration = 3,
                 Progress = 0,
                 ParentID = 22,
                 Predecessor = "26",
                 ConstraintType = 0
                 },
                 new GanttDataSource()
                 {
                 TaskId = 28,
                 TaskName = "Exterior finishing",
                 StartDate = new DateTime(2025, 6, 23),
                 EndDate = new DateTime(2025, 6, 26),
                 Duration = 4,
                 Progress = 0,
                 ConstraintType = 2,
                 ConstraintDate = new DateTime(2025, 6, 23)
                 },
                 new GanttDataSource()
                 {
                 TaskId = 29,
                 TaskName = "Landscaping",
                 StartDate = new DateTime(2025, 6, 20),
                 EndDate = new DateTime(2025, 6, 25),
                 Duration = 5,
                 Progress = 0,
                 Predecessor = "28",
                 ConstraintType = 4,
                 ConstraintDate = new DateTime(2025, 6, 20)
                 },
                 new GanttDataSource()
                 {
                 TaskId = 30,
                 TaskName = "Final inspection",
                 StartDate = new DateTime(2025, 7, 7),
                 EndDate = new DateTime(2025, 7, 9),
                 Duration = 3,
                 Progress = 0,
                 Predecessor = "29FS+1",
                 ConstraintType = 3,
                 ConstraintDate = new DateTime(2025, 7, 7)
                 },
                 new GanttDataSource()
                 {
                 TaskId = 31,
                 TaskName = "Correction of issues",
                 StartDate = new DateTime(2025, 7, 1),
                 EndDate = new DateTime(2025, 7, 3),
                 Duration = 3,
                 Progress = 0,
                 Predecessor = "30",
                 ConstraintType = 0
                 },
                 new GanttDataSource()
                 {
                 TaskId = 32,
                 TaskName = "Final walkthrough",
                 StartDate = new DateTime(2025, 7, 4),
                 EndDate = new DateTime(2025, 7, 7),
                 Duration = 2,
                 Progress = 0,
                 Predecessor = "31",
                 ConstraintType = 1
                 },
                 new GanttDataSource()
                 {
                 TaskId = 33,
                 TaskName = "Handover preparation",
                 StartDate = new DateTime(2025, 7, 8),
                 EndDate = new DateTime(2025, 7, 10),
                 Duration = 3,
                 Progress = 0,
                 Predecessor = "32",
                 ConstraintType = 4,
                 ConstraintDate = new DateTime(2025, 7, 8)
                 },
                 new GanttDataSource()
                 {
                 TaskId = 34,
                 TaskName = "Client handover",
                 StartDate = new DateTime(2025, 7, 11),
                 EndDate = new DateTime(2025, 7, 12),
                 Duration = 2,
                 Progress = 0,
                 Predecessor = "33",
                 ConstraintType = 6,
                 ConstraintDate = new DateTime(2025, 7, 12)
                 },
                 new GanttDataSource()
                 {
                 TaskId = 35,
                 TaskName = "Warranty period begins",
                 StartDate = new DateTime(2025, 7, 14),
                 EndDate = new DateTime(2025, 7, 15),
                 Duration = 2,
                 Progress = 0,
                 Predecessor = "34FS",
                 ConstraintType = 0
                 },
                 new GanttDataSource()
                 {
                 TaskId = 36,
                 TaskName = "Routine maintenance visits",
                 StartDate = new DateTime(2025, 7, 16),
                 EndDate = new DateTime(2025, 7, 25),
                 Duration = 10,
                 Progress = 0,
                 Predecessor = "35",
                 ConstraintType = 1
                 },
                 new GanttDataSource()
                 {
                 TaskId = 37,
                 TaskName = "First year warranty review",
                 StartDate = new DateTime(2025, 7, 28),
                 EndDate = new DateTime(2025, 8, 1),
                 Duration = 5,
                 Progress = 0,
                 Predecessor = "36FS",
                 ConstraintType = 4,
                 ConstraintDate = new DateTime(2025, 7, 28)
                 },
                 new GanttDataSource()
                 {
                 TaskId = 38,
                 TaskName = "Final project documentation",
                 StartDate = new DateTime(2025, 8, 4),
                 EndDate = new DateTime(2025, 8, 6),
                 Duration = 3,
                 Progress = 0,
                 Predecessor = "37FS",
                 ConstraintType = 6,
                 ConstraintDate = new DateTime(2025, 8, 6)
                 },
                 new GanttDataSource()
                 {
                 TaskId = 39,
                 TaskName = "Celebrate project completion",
                 StartDate = new DateTime(2025, 8, 7),
                 EndDate = new DateTime(2025, 8, 9),
                 Duration = 3,
                 Progress = 0,
                 Predecessor = "38",
                 ConstraintType = 0
                 },
                 new GanttDataSource()
                 {
                 TaskId = 40,
                 TaskName = "Begin next project planning",
                 StartDate = new DateTime(2025, 8, 10),
                 EndDate = new DateTime(2025, 8, 13),
                 Duration = 4,
                 Progress = 0,
                 Predecessor = "39FS",
                 ConstraintType = 1
                 }
                 };

            return GanttData;

        }



        //     public static List<GanttDataSource> OverviewData()
        //     {
        //         List<GanttDataSource> Tasks = new List<GanttDataSource>()
        //     {
        //         new GanttDataSource(){
        //             TaskId = 1,
        //             TaskName="Q-1 Release",
        //             StartDate=new DateTime(2023,12,20),
        //             EndDate=new DateTime(2025,04,4),
        //             Manager="",
        //             DueDate= new DateTime(2024,04,4),
        //             TimeLog=2,
        //             Work=2,
        //             Progress=80,
        //             Status="In Progress"
        //         },
        //         new GanttDataSource(){
        //             TaskId= 2,
        //             TaskName="Roadmap",
        //             ParentID=1
        //         },
        //         new GanttDataSource(){
        //             TaskId= 3,
        //             TaskName="Implementation",
        //             ParentID=2
        //         },
        //         new GanttDataSource(){
        //             TaskId = 4,
        //             TaskName="Grid",
        //             StartDate=new DateTime(2023,12,20),
        //             EndDate=new DateTime(2024,2,20),
        //             DueDate=new DateTime(2024,04,4),
        //             TimeLog=44,
        //             Work=45,
        //             Progress=70,
        //             ParentID=3
        //         },
        //         new GanttDataSource(){
        //             TaskId = 5,
        //             TaskName="Batch Editing",
        //             StartDate=new DateTime(2023,12,24),
        //             EndDate=new DateTime(2024,2,21),
        //             Assignee = new List<ResourceModel>
        //         {
        //            new ResourceModel { ResourceId = 1 },
        //         },
        //             Manager="",
        //             DueDate=new DateTime(2024,2,17),
        //             TimeLog=42,
        //             Work=43,
        //             Progress=100,
        //             Status="Completed",
        //             ParentID=4,
        //             Priority="High",
        //             Component="Grid"
        //         },
        //         new GanttDataSource(){
        //             TaskId = 6,
        //             TaskName="PDF Export",
        //             StartDate=new DateTime(2023,12,28),
        //             EndDate=new DateTime(2024,2,25),
        //             Assignee = new List<ResourceModel>
        //         {
        //            new ResourceModel { ResourceId = 4 },
        //         },
        //             Manager="",
        //             DueDate=new DateTime(2024,2,17),
        //             TimeLog=42,
        //             Work=45,
        //             Progress=10,
        //             Status="On Hold",
        //             ParentID=4,
        //             Priority="Normal",
        //             Component="Grid"
        //         },
        //         new GanttDataSource(){
        //             TaskId = 7,
        //             TaskName="Tree Grid",
        //             StartDate=new DateTime(2024,1,2),
        //             EndDate=new DateTime(2024,2,20),
        //             DueDate=new DateTime(2024,2,20),
        //             TimeLog=33,
        //             Work=30,
        //             Progress=80,
        //             ParentID=3
        //         },
        //         new GanttDataSource(){
        //             TaskId = 8,
        //             TaskName="Drag Multi-selection",
        //             StartDate=new DateTime(2024,1,2),
        //             EndDate=new DateTime(2024,2,20),
        //             Assignee = new List<ResourceModel>
        //         {
        //            new ResourceModel { ResourceId = 2 },
        //         },
        //             Manager="",
        //             DueDate=new DateTime(2024,2,20),
        //             TimeLog=33,
        //             Work=32,
        //             Progress=100,
        //             Status="Completed",
        //             ParentID=7,
        //             Priority="Critical",
        //             Component="Tree Grid"
        //         },
        //         new GanttDataSource(){
        //             TaskId = 9,
        //             TaskName="Gantt Chart",
        //             StartDate=new DateTime(2024,2,20),
        //             EndDate=new DateTime(2024,4,28),
        //             DueDate=DateTime.Now,
        //             TimeLog=2,
        //             Work=2,
        //             Progress=100,
        //             ParentID=3
        //         },
        //         new GanttDataSource(){
        //             TaskId = 10,
        //             TaskName="Initial loading performance",
        //             StartDate=new DateTime(2024,2,24),
        //             EndDate=new DateTime(2024,3,14),
        //             Assignee = new List<ResourceModel>
        //         {
        //            new ResourceModel { ResourceId = 5 },
        //         },
        //             Manager="",
        //             DueDate=new DateTime(2024,2,01),
        //             TimeLog=13,
        //             Work=15,
        //             Progress=35,
        //             Status="In Progress",
        //             ParentID=9,
        //             Priority="Low",
        //             Component="Gantt Chart"
        //         },
        //         new GanttDataSource(){
        //             TaskId = 11,
        //             TaskName="Drag Multi-selection",
        //             StartDate=new DateTime(2024,2,22),
        //             EndDate=new DateTime(2024,3,14),
        //             Assignee = new List<ResourceModel>
        //         {
        //            new ResourceModel { ResourceId = 3 },
        //         },
        //             Manager="",
        //             DueDate=new DateTime(2024,2,01),
        //             TimeLog=13,
        //             Work=14,
        //             Progress=100,
        //             Predecessor="8FS",
        //             Status="Completed",
        //             ParentID=9,
        //             Priority="Normal",
        //             Component="Gantt Chart"
        //         },
        //         new GanttDataSource(){
        //             TaskId = 12,
        //             TaskName="ScrollToViewAsync Method",
        //             StartDate=new DateTime(2024,2,20),
        //             EndDate=new DateTime(2024,3,10),
        //             Assignee = new List<ResourceModel>
        //         {
        //            new ResourceModel { ResourceId = 2 },
        //         },
        //             Manager="",
        //             DueDate=new DateTime(2024,2,01),
        //             TimeLog=13,
        //             Work=10,
        //             Progress=100,
        //             Status="Completed",
        //             ParentID=9,
        //             Priority="High",
        //             Component="Gantt Chart"
        //         },
        //         new GanttDataSource(){
        //             TaskId = 13,
        //             TaskName="ScrollToTimelineAsync Method",
        //             StartDate=new DateTime(2024,2,20),
        //             EndDate=new DateTime(2024,3,10),
        //             Assignee = new List<ResourceModel>
        //         {
        //            new ResourceModel { ResourceId = 6 },
        //         },
        //             Manager="",
        //             DueDate=new DateTime(2024,2,01),
        //             TimeLog=13,
        //             Work=10,
        //             Progress=40,
        //             Status="On Hold",
        //             ParentID=9,
        //             Priority="Normal",
        //             Component="Gantt Chart"
        //         },
        //         new GanttDataSource(){
        //             TaskId = 14,
        //             TaskName="ScrollToTaskbarAsync Method",
        //             StartDate=new DateTime(2024,3,10),
        //             EndDate=new DateTime(2024,3,25),
        //             Assignee = new List<ResourceModel>
        //         {
        //            new ResourceModel { ResourceId = 4 },
        //         },
        //             Manager="",
        //             DueDate=new DateTime(2024,2,01),
        //             TimeLog=11,
        //             Work=15,
        //             Progress=100,
        //             Status="Completed",
        //             ParentID=9,
        //             Priority="Critical",
        //             Component="Gantt Chart"
        //         },
        //         new GanttDataSource(){
        //             TaskId = 15,
        //             TaskName="Web Accessibility",
        //             StartDate=new DateTime(2024,3,10),
        //             EndDate=new DateTime(2024,3,25),
        //             Assignee = new List<ResourceModel>
        //         {
        //            new ResourceModel { ResourceId = 6 },
        //         },
        //             Manager="",
        //             DueDate=new DateTime(2024,2,01),
        //             TimeLog=11,
        //             Work=12,
        //             Progress=35,
        //             Status="On Hold",
        //             ParentID=9,
        //             Priority="Normal",
        //             Component="Gantt Chart"
        //         },
        //         new GanttDataSource(){
        //             TaskName="Feature Completion",
        //             StartDate=new DateTime(2024,3,25),
        //             TimeLog=0,
        //             ParentID=3,
        //         },
        //         new GanttDataSource(){
        //             TaskId=16,
        //             TaskName="Testing",
        //             Work=8,
        //             ParentID=3,
        //         },
        //         new GanttDataSource(){
        //             TaskId=17,
        //             TaskName="Phase-1",
        //             StartDate=new DateTime(2024,3,20),
        //             EndDate=new DateTime(2024,3,24),
        //             Work=2,
        //             Progress=0,
        //             ParentID=16,
        //         },
        //         new GanttDataSource(){
        //             TaskId=18,
        //             TaskName="Phase-2",
        //             StartDate=new DateTime(2024,3,22),
        //             EndDate=new DateTime(2024,3,26),
        //             Work=1,
        //             Progress=0,
        //             Predecessor="17FS",
        //             ParentID=16,
        //         },
        //         new GanttDataSource(){
        //             TaskId=19,
        //             TaskName="Testing Completion",
        //             StartDate=new DateTime(2024,3,27),
        //             TimeLog=0,
        //             ParentID=3,
        //         },
        //         new GanttDataSource(){
        //             TaskId=20,
        //             TaskName="Release Roll-out",
        //             StartDate=new DateTime(2024,04,4),
        //             TimeLog=0,
        //             ParentID=2,
        //         },
        //         new GanttDataSource(){
        //             TaskId = 21,
        //             TaskName="Q-2 Release",
        //             StartDate=new DateTime(2024,04,5),
        //             EndDate=new DateTime(2024,06,30),
        //             Manager="",
        //             DueDate=new DateTime(2024,06,30),
        //             TimeLog=2,
        //             Work=2,
        //             Progress=90,
        //             Status="Completed",
        //         },
        //         new GanttDataSource(){
        //             TaskId= 22,
        //             TaskName="Roadmap",
        //             ParentID=21
        //         },
        //         new GanttDataSource(){
        //             TaskId= 23,
        //             TaskName="Implementation",
        //             ParentID=22
        //         },
        //         new GanttDataSource(){
        //             TaskId = 24,
        //             TaskName="Grid",
        //             StartDate=new DateTime(2024,04,5),
        //             EndDate=new DateTime(2024,05,30),
        //             DueDate=DateTime.Now,
        //             TimeLog=2,
        //             Work=2,
        //             Progress=100,
        //             ParentID=23
        //         },
        //         new GanttDataSource(){
        //             TaskId = 25,
        //             TaskName="Web Accessibility",
        //             StartDate=new DateTime(2024,04,5),
        //             EndDate=new DateTime(2024,04,30),
        //             Assignee = new List<ResourceModel>
        //         {
        //            new ResourceModel { ResourceId = 3 },
        //         },
        //             Manager="",
        //             DueDate=new DateTime(2024,2,01),
        //             TimeLog=19,
        //             Work=15,
        //             Progress=100,
        //             Status="Completed",
        //             ParentID=24,
        //             Priority="High",
        //             Component="Grid"
        //         },
        //         new GanttDataSource(){
        //             TaskId = 26,
        //             TaskName="Sticky Header",
        //             StartDate=new DateTime(2024,04,15),
        //             EndDate=new DateTime(2024,05,10),
        //             Assignee = new List<ResourceModel>
        //         {
        //            new ResourceModel { ResourceId = 6 },
        //         },
        //             Manager="",
        //             DueDate=new DateTime(2024,2,01),
        //             TimeLog=19,
        //             Work=20,
        //             Progress=100,
        //             Status="Completed",
        //             ParentID=24,
        //             Priority="Normal",
        //             Component="Grid"
        //         },
        //         new GanttDataSource(){
        //             TaskId = 27,
        //             TaskName="Adapative UI Mode",
        //             StartDate=new DateTime(2024,04,20),
        //             EndDate=new DateTime(2024,05,20),
        //             Assignee = new List<ResourceModel>
        //         {
        //            new ResourceModel { ResourceId = 5 },
        //         },
        //             Manager="",
        //             DueDate=new DateTime(2024,2,01),
        //             TimeLog=19,
        //             Work=25,
        //             Progress=100,
        //             Status="Completed",
        //             ParentID=24,
        //             Priority="Normal",
        //             Component="Grid"
        //         },
        //         new GanttDataSource(){
        //             TaskId = 28,
        //             TaskName="Tree Grid",
        //             StartDate=new DateTime(2024,04,25),
        //             EndDate=new DateTime(2024,5,30),
        //             DueDate=DateTime.Now,
        //             TimeLog=2,
        //             Work=2,
        //             Progress=50,
        //             ParentID=23
        //         },
        //         new GanttDataSource(){
        //             TaskId = 29,
        //             TaskName="CRUD Opreation for virtualization",
        //             StartDate=new DateTime(2024,04,25),
        //             EndDate=new DateTime(2024,05,30),
        //             Assignee = new List<ResourceModel>
        //         {
        //            new ResourceModel { ResourceId = 2 },
        //         },
        //             Manager="",
        //             DueDate=new DateTime(2024,2,01),
        //             TimeLog=26,
        //             Work=28,
        //             Progress=72,
        //             Status="In Progress",
        //             ParentID=28,
        //             Priority="Normal",
        //             Component="Tree Grid"
        //         },
        //         new GanttDataSource(){
        //             TaskId = 30,
        //             TaskName="Frozen Column",
        //             StartDate=new DateTime(2024,04,28),
        //             EndDate=new DateTime(2024,05,30),
        //             Assignee = new List<ResourceModel>
        //         {
        //            new ResourceModel { ResourceId = 4 },
        //         },
        //             Manager="",
        //             DueDate=new DateTime(2024,2,01),
        //             TimeLog=26,
        //             Work=28,
        //             Progress=100,
        //             Status="Completed",
        //             ParentID=28,
        //             Priority="High",
        //             Component="Tree Grid"
        //         },
        //         new GanttDataSource(){
        //             TaskId = 31,
        //             TaskName="Gantt Chart",
        //             StartDate=new DateTime(2024,05,5),
        //             EndDate=new DateTime(2024,6,20),
        //             DueDate=DateTime.Now,
        //             TimeLog=2,
        //             Work=2,
        //             Progress=50,
        //             ParentID=23
        //         },
        //         new GanttDataSource(){
        //             TaskId = 32,
        //             TaskName="Observable Collection",
        //             StartDate=new DateTime(2024,05,15),
        //             EndDate=new DateTime(2024,06,10),
        //             Assignee = new List<ResourceModel>
        //         {
        //            new ResourceModel { ResourceId = 3 },
        //         },
        //             Manager="",
        //             DueDate=new DateTime(2024,2,01),
        //             TimeLog=19,
        //             Work=15,
        //             Progress=70,
        //             Status="On Hold",
        //             ParentID=31,
        //             Priority="Critical",
        //             Component="Gantt Chart"
        //         },
        //         new GanttDataSource(){
        //             TaskId = 33,
        //             TaskName="INotifyPropertyChanged",
        //             StartDate=new DateTime(2024,05,18),
        //             EndDate=new DateTime(2024,05,30),
        //             Assignee = new List<ResourceModel>
        //         {
        //            new ResourceModel { ResourceId = 1 },
        //         },
        //             Manager="",
        //             DueDate=new DateTime(2024,2,01),
        //             TimeLog=19,
        //             Work=18,
        //             Progress=20,
        //             Status="On Hold",
        //             ParentID=31,
        //             Priority="Normal",
        //             Component="Gantt Chart"
        //         },
        //         new GanttDataSource(){
        //             TaskId = 34,
        //             TaskName="INotifyPropertyChanged",
        //             StartDate=new DateTime(2024,05,25),
        //             EndDate=new DateTime(2024,06,15),
        //             Assignee = new List<ResourceModel>
        //         {
        //            new ResourceModel { ResourceId = 5 },
        //         },
        //             Manager="",
        //             DueDate=new DateTime(2024,2,01),
        //             TimeLog=19,
        //             Work=25,
        //             Progress=50,
        //             Status="In Progress",
        //             ParentID=31,
        //             Priority="Normal",
        //             Component="Gantt Chart"
        //         },
        //         new GanttDataSource(){
        //             TaskId = 35,
        //             TaskName="Customized Taskbar Editing",
        //             StartDate=new DateTime(2024,05,25),
        //             EndDate=new DateTime(2024,06,30),
        //             Assignee = new List<ResourceModel>
        //         {
        //            new ResourceModel { ResourceId = 3},
        //         },
        //             Manager="",
        //             DueDate=new DateTime(2024,2,01),
        //             TimeLog=15,
        //             Work=20,
        //             Progress=10,
        //             Status="On Hold",
        //             ParentID=31,
        //             Priority="High",
        //             Component="Gantt Chart"
        //         },
        //         new GanttDataSource(){
        //             TaskId = 36,
        //             TaskName="Column Virtualization ",
        //             StartDate=new DateTime(2024,05,5),
        //             EndDate=new DateTime(2024,05,30),
        //             Assignee = new List<ResourceModel>
        //         {
        //            new ResourceModel { ResourceId = 5 },
        //         },
        //             Manager="",
        //             DueDate=new DateTime(2024,2,01),
        //             TimeLog=18,
        //             Work=22,
        //             Progress=100,
        //             Status="Completed",
        //             ParentID=31,
        //             Priority="Critical",
        //             Component="Gantt Chart"
        //         },
        //         new GanttDataSource(){
        //             TaskId = 37,
        //             TaskName="Touch Interaction ",
        //             StartDate=new DateTime(2024,05,27),
        //             EndDate=new DateTime(2024,6,17),
        //             Assignee = new List<ResourceModel>
        //         {
        //            new ResourceModel { ResourceId = 8 },
        //         },
        //             Manager="",
        //             DueDate=new DateTime(2024,2,01),
        //             TimeLog=18,
        //             Work=14,
        //             Progress=100,
        //             Status="Completed",
        //             ParentID=31,
        //             Priority="Normal",
        //             Component="Gantt Chart"
        //         },
        //         new GanttDataSource(){
        //             TaskId = 38,
        //             TaskName="Editing Tooltip Template",
        //             StartDate=new DateTime(2024,05,29),
        //             EndDate=new DateTime(2024,6,19),
        //             Assignee = new List<ResourceModel>
        //         {
        //            new ResourceModel { ResourceId = 6 },
        //         },
        //             Manager="",
        //             DueDate=new DateTime(2024,2,01),
        //             TimeLog=18,
        //             Work=20,
        //             Progress=100,
        //             Status="Completed",
        //             ParentID=31,
        //             Priority="Low",
        //             Component="Gantt Chart"
        //         },
        //         new GanttDataSource(){
        //             TaskId = 39,
        //             TaskName="Predecessor Drag Vertical Auto Scroll",
        //             StartDate=new DateTime(2024,05,25),
        //             EndDate=new DateTime(2024,6,15),
        //             Assignee = new List<ResourceModel>
        //         {
        //            new ResourceModel { ResourceId = 8 },
        //         },
        //             Manager="",
        //             DueDate=new DateTime(2024,2,01),
        //             TimeLog=18,
        //             Work=15,
        //             Progress=100,
        //             Status="Completed",
        //             ParentID=31,
        //             Priority="Normal",
        //             Component="Gantt Chart"
        //         },
        //         new GanttDataSource(){
        //             TaskId = 40,
        //             TaskName="Taskbar Drag Horizontal Auto Scroll",
        //             StartDate=new DateTime(2024,05,27),
        //             EndDate=new DateTime(2024,6,17),
        //             Assignee = new List<ResourceModel>
        //         {
        //            new ResourceModel { ResourceId = 1 },
        //         },
        //             Manager="",
        //             DueDate=new DateTime(2024,2,01),
        //             TimeLog=18,
        //             Work=14,
        //             Progress=100,
        //             Status="Completed",
        //             ParentID=31,
        //             Priority="Normal",
        //             Component="Gantt Chart"
        //         },
        //         new GanttDataSource(){
        //             TaskId = 41,
        //             TaskName="Predecessor Types Configure",
        //             StartDate=new DateTime(2024,05,28),
        //             EndDate=new DateTime(2024,6,18),
        //             Assignee = new List<ResourceModel>
        //         {
        //            new ResourceModel { ResourceId = 3 },
        //         },
        //             Manager="",
        //             DueDate=new DateTime(2024,2,01),
        //             TimeLog=18,
        //             Work=15,
        //             Progress=70,
        //             Status="On Hold",
        //             ParentID=31,
        //             Priority="Low",
        //             Component="Gantt Chart"
        //         },
        //         new GanttDataSource(){
        //             TaskId = 42,
        //             TaskName="Based on content height holiday, event markers, and weekend container rendering",
        //             StartDate=new DateTime(2024,05,28),
        //             EndDate=new DateTime(2024,6,15),
        //             Assignee = new List<ResourceModel>
        //         {
        //            new ResourceModel { ResourceId = 2 },
        //         },
        //             Manager="",
        //             DueDate=new DateTime(2024,2,01),
        //             TimeLog=18,
        //             Work=17,
        //             Progress=60,
        //             Status="In Progress",
        //             ParentID=31,
        //             Priority="Normal",
        //             Component="Gantt Chart"
        //         },
        //         new GanttDataSource(){
        //             TaskId = 43,
        //             TaskName="Feature Completion",
        //             StartDate=new DateTime(2024,6,15),
        //             TimeLog=0,
        //             ParentID=23,
        //         },
        //         new GanttDataSource(){
        //             TaskId=44,
        //             TaskName="Testing",
        //             Work=8,
        //             ParentID=23,
        //         },
        //         new GanttDataSource(){
        //             TaskId=45,
        //             TaskName="Phase-1",
        //             StartDate=new DateTime(2024,6,15),
        //             EndDate=new DateTime(2024,6,20),
        //             Work=3,
        //             Progress=0,
        //             ParentID=44,
        //         },
        //         new GanttDataSource(){
        //             TaskId=46,
        //             TaskName="Phase-2",
        //             StartDate=new DateTime(2024,6,18),
        //             EndDate=new DateTime(2024,6,23),
        //             Work=2,
        //             Predecessor="45FS",
        //             Progress=0,
        //             ParentID=44,
        //         },
        //         new GanttDataSource(){
        //             TaskId=47,
        //             TaskName="Testing Completion",
        //             StartDate=new DateTime(2024,6,24),
        //             TimeLog=0,
        //             ParentID=24,
        //         },
        //         new GanttDataSource(){
        //             TaskId=48,
        //             TaskName="Release Roll-out",
        //             StartDate=new DateTime(2024,06,30),
        //             TimeLog=0,
        //             ParentID=22,
        //         },
        //         new GanttDataSource(){
        //             TaskId = 49,
        //             TaskName="Q-3 Release",
        //             StartDate=new DateTime(2024,07,01),
        //             EndDate=new DateTime(2024,09,29),
        //             Manager="",
        //             DueDate=DateTime.Now,
        //             TimeLog=2,
        //             Work=2,
        //             Progress=100,
        //             Status="In Progress"
        //         },
        //         new GanttDataSource(){
        //             TaskId= 50,
        //             TaskName="Roadmap",
        //             ParentID=49
        //         },
        //         new GanttDataSource(){
        //             TaskId= 51,
        //             TaskName="Implementation",
        //             ParentID=50
        //         },
        //         new GanttDataSource(){
        //             TaskId = 52,
        //             TaskName="Grid",
        //             StartDate=new DateTime(2024,07,01),
        //             EndDate=new DateTime(2024,7,20),
        //             DueDate=new DateTime(2024,04,4),
        //             TimeLog=15,
        //             Work=120,
        //             Progress=100,
        //             ParentID=51
        //         },
        //         new GanttDataSource(){
        //             TaskId = 53,
        //             TaskName="Lazy-Loading Grouping with Virtualization",
        //             StartDate=new DateTime(2024,07,01),
        //             EndDate=new DateTime(2024,07,15),
        //             Assignee = new List<ResourceModel>
        //         {
        //            new ResourceModel { ResourceId = 5 },
        //         },
        //             Manager="",
        //             DueDate=new DateTime(2024,2,01),
        //             TimeLog=11,
        //             Work=12,
        //             Progress=50,
        //             Status="In Progress",
        //             ParentID=52,
        //             Priority="Normal",
        //             Component="Grid"
        //         },
        //         new GanttDataSource(){
        //             TaskId = 54,
        //             TaskName="Filter Bar Keyboard Navigation",
        //             StartDate=new DateTime(2024,07,04),
        //             EndDate=new DateTime(2024,07,18),
        //             Assignee = new List<ResourceModel>
        //         {
        //            new ResourceModel { ResourceId = 8 },
        //         },
        //             Manager="",
        //             DueDate=new DateTime(2024,2,01),
        //             TimeLog=11,
        //             Work=15,
        //             Progress=20,
        //             Status="On Hold",
        //             ParentID=52,
        //             Priority="Low",
        //             Component="Grid"
        //         },
        //         new GanttDataSource(){
        //             TaskId = 55,
        //             TaskName="Keyboard Navigation Enhanced",
        //             StartDate=new DateTime(2024,07,07),
        //             EndDate=new DateTime(2024,07,20),
        //             Assignee = new List<ResourceModel>
        //         {
        //            new ResourceModel { ResourceId = 6 },
        //         },
        //             Manager="",
        //             DueDate=new DateTime(2024,2,01),
        //             TimeLog=11,
        //             Work=12,
        //             Progress=33,
        //             Status="In Progress",
        //             ParentID=52,
        //             Priority="High",
        //             Component="Grid"
        //         },
        //         new GanttDataSource(){
        //             TaskId = 56,
        //             TaskName="Tree Grid",
        //             StartDate=new DateTime(2024,07,01),
        //             EndDate=new DateTime(2024,7,20),
        //             DueDate=new DateTime(2024,04,4),
        //             TimeLog=15,
        //             Work=12,
        //             Progress=100,
        //             ParentID=51
        //         },
        //         new GanttDataSource(){
        //             TaskId = 57,
        //             TaskName="Persistence State",
        //             StartDate=new DateTime(2024,07,15),
        //             EndDate=new DateTime(2024,08,15),
        //             Assignee = new List<ResourceModel>
        //         {
        //            new ResourceModel { ResourceId = 2 },
        //         },
        //             Manager="",
        //             DueDate=new DateTime(2024,2,01),
        //             TimeLog=24,
        //             Work=20,
        //             Progress=20,
        //             Status="In Progress",
        //             ParentID=56,
        //             Priority="Normal",
        //             Component="Tree Grid"
        //         },
        //         new GanttDataSource(){
        //             TaskId = 58,
        //             TaskName="Add or Remove Frozen Columns",
        //             StartDate=new DateTime(2024,07,18),
        //             EndDate=new DateTime(2024,08,15),
        //             Assignee = new List<ResourceModel>
        //         {
        //            new ResourceModel { ResourceId = 5 },
        //         },
        //             Manager="",
        //             DueDate=new DateTime(2024,2,01),
        //             TimeLog=24,
        //             Work=20,
        //             Progress=40,
        //             Status="In Progress",
        //             ParentID=56,
        //             Priority="Critical",
        //             Component="Tree Grid"
        //         },
        //         new GanttDataSource(){
        //             TaskId = 59,
        //             TaskName="Gantt Chart",
        //             StartDate=new DateTime(2024,07,01),
        //             EndDate=new DateTime(2024,7,20),
        //             DueDate=new DateTime(2024,04,4),
        //             TimeLog=15,
        //             Work=120,
        //             Progress=100,
        //             ParentID=51
        //         },
        //         new GanttDataSource(){
        //             TaskId = 60,
        //             TaskName="Timeline Virtualization",
        //             StartDate=new DateTime(2024,07,18),
        //             EndDate=new DateTime(2024,08,15),
        //             Assignee = new List<ResourceModel>
        //         {
        //            new ResourceModel { ResourceId = 8 },
        //         },
        //             Manager="",
        //             DueDate=new DateTime(2024,2,01),
        //             TimeLog=24,
        //             Work=21,
        //             Progress=80,
        //             Status="In Progress",
        //             ParentID=59,
        //             Priority="Normal",
        //             Component="Gantt Chart"
        //         },
        //         new GanttDataSource(){
        //             TaskId = 61,
        //             TaskName="String and GUID Task Id type",
        //             StartDate=new DateTime(2024,07,25),
        //             EndDate=new DateTime(2024,08,20),
        //             Assignee = new List<ResourceModel>
        //         {
        //            new ResourceModel { ResourceId = 3 },
        //         },
        //             Manager="",
        //             DueDate=new DateTime(2024,2,01),
        //             TimeLog=24,
        //             Work=19,
        //             Progress=10,
        //             Status="In Progress",
        //             ParentID=59,
        //             Priority="Normal",
        //             Component="Gantt Chart"
        //         },
        //         new GanttDataSource(){
        //             TaskId = 62,
        //             TaskName="Rendering spinner for every Gantt action",
        //             StartDate=new DateTime(2024,07,27),
        //             EndDate=new DateTime(2024,08,20),
        //             Assignee = new List<ResourceModel>
        //         {
        //            new ResourceModel { ResourceId = 6 },
        //         },
        //             Manager="",
        //             DueDate=new DateTime(2024,2,01),
        //             TimeLog=24,
        //             Work=20,
        //             Progress=35,
        //             Status="In Progress",
        //             ParentID=59,
        //             Priority="Normal",
        //             Component="Gantt Chart"
        //         },
        //         new GanttDataSource(){
        //             TaskId = 63,
        //             TaskName="External Key Events",
        //             StartDate=new DateTime(2024,07,27),
        //             EndDate=new DateTime(2024,08,15),
        //             Assignee = new List<ResourceModel>
        //         {
        //            new ResourceModel { ResourceId = 1 },
        //         },
        //             Manager="",
        //             DueDate=new DateTime(2024,2,01),
        //             TimeLog=24,
        //             Work=18,
        //             Progress=100,
        //             Status="Completed",
        //             ParentID=59,
        //             Priority="High",
        //             Component="Gantt Chart"
        //         },
        //         new GanttDataSource(){
        //             TaskId = 64,
        //             TaskName="Dependency and CRUD operation in row virtualization",
        //             StartDate=new DateTime(2024,07,25),
        //             EndDate=new DateTime(2024,08,15),
        //             Assignee = new List<ResourceModel>
        //         {
        //            new ResourceModel { ResourceId = 5 },
        //         },
        //             Manager="",
        //             DueDate=new DateTime(2024,2,01),
        //             TimeLog=24,
        //             Work=17,
        //             Progress=78,
        //             Status="In Progress",
        //             ParentID=59,
        //             Predecessor="30FS+40Days",
        //             Priority="Normal",
        //             Component="Gantt Chart"
        //         },
        //         new GanttDataSource(){
        //             TaskId = 65,
        //             TaskName="AutoCalculateDateScheduling API",
        //             StartDate=new DateTime(2024,07,27),
        //             EndDate=new DateTime(2024,08,20),
        //             Assignee = new List<ResourceModel>
        //         {
        //            new ResourceModel { ResourceId = 6 },
        //         },
        //             Manager="",
        //             DueDate=new DateTime(2024,2,01),
        //             TimeLog=24,
        //             Work=19,
        //             Progress=25,
        //             Status="On Hold",
        //             ParentID=59,
        //             Priority="Low",
        //             Component="Gantt Chart"
        //         },
        //         new GanttDataSource(){
        //             TaskId = 66,
        //             TaskName="Persistence State",
        //             StartDate=new DateTime(2024,08,15),
        //             EndDate=new DateTime(2024,09,15),
        //             Assignee = new List<ResourceModel>
        //         {
        //            new ResourceModel { ResourceId = 3 },
        //         },
        //             Manager="",
        //             DueDate=new DateTime(2024,2,01),
        //             TimeLog=24,
        //             Work=18,
        //             Progress=70,
        //             Status="In Progress",
        //             ParentID=59,
        //             Predecessor="58FS",
        //             Priority="Normal",
        //             Component="Gantt Chart"
        //         },
        //         new GanttDataSource(){
        //             TaskId = 67,
        //             TaskName="Feature Completion",
        //             StartDate=new DateTime(2024,9,15),
        //             TimeLog=0,
        //             ParentID=51,
        //         },
        //         new GanttDataSource(){
        //             TaskId=68,
        //             TaskName="Testing",
        //             Work=8,
        //             ParentID=51,
        //         },
        //         new GanttDataSource(){
        //             TaskId=69,
        //             TaskName="Phase-1",
        //             StartDate=new DateTime(2024,09,15),
        //             EndDate=new DateTime(2024,09,19),
        //             Work=3,
        //             Progress=0,
        //             ParentID=68,
        //         },
        //         new GanttDataSource(){
        //             TaskId=70,
        //             TaskName="Phase-2",
        //             StartDate=new DateTime(2024,09,18),
        //             EndDate=new DateTime(2024,09,23),
        //             Work=4,
        //             Predecessor="69FS",
        //             Progress=0,
        //             ParentID=68,
        //         },
        //         new GanttDataSource(){
        //             TaskId=71,
        //             TaskName="Testing Completion",
        //             StartDate=new DateTime(2024,9,24),
        //             TimeLog=0,
        //             ParentID=51,
        //         },
        //         new GanttDataSource(){
        //             TaskId=72,
        //             TaskName="Release Roll-out",
        //             StartDate=new DateTime(2024,09,29),
        //             TimeLog=0,
        //             ParentID=50,
        //         },

        //     };
        //         return Tasks;
        // }
        // }

        public static List<GanttDataSource> EventMarkerData()
        {
            var GanttDataSourceCollection = new List<GanttDataSource>();    

            GanttDataSourceCollection.Add(new GanttDataSource
            {
                TaskId = 1,
                TaskName = "Product concept",
                StartDate = new DateTime(2025, 3, 31),
                EndDate = new DateTime(2025, 4, 8)
            }); 

            GanttDataSourceCollection.Add(new GanttDataSource
            {
                TaskId = 2,
                TaskName = "Define the product usage",
                StartDate = new DateTime(2025, 3, 31),
                EndDate = new DateTime(2025, 4, 8),
                Duration = 1,
                Progress = 30,
                ParentID = 1,
                BaselineStartDate = new DateTime(2025, 3, 31),
                BaselineEndDate = new DateTime(2025, 3, 31)
            }); 

            GanttDataSourceCollection.Add(new GanttDataSource
            {
                TaskId = 3,
                TaskName = "Define the target audience",
                StartDate = new DateTime(2025, 3, 31),
                EndDate = new DateTime(2025, 4, 4),
                Duration = 2,
                Progress = 40,
                ParentID = 1
            }); 

            GanttDataSourceCollection.Add(new GanttDataSource
            {
                TaskId = 4,
                TaskName = "Prepare product sketch and notes",
                StartDate = new DateTime(2025, 4, 5),
                Duration = 2,
                Progress = 30,
                ParentID = 1,
                Predecessor = "2"
            }); 

            GanttDataSourceCollection.Add(new GanttDataSource
            {
                TaskId = 5,
                TaskName = "Research Kick-off",
                StartDate = new DateTime(2025, 4, 7),
                EndDate = new DateTime(2025, 4, 7),
                Duration = 0,
                ParentID = 1,
                Predecessor = "3,4",
                Indicators = new List<GanttIndicators>
                {
                    new GanttIndicators { date = new DateTime(2025, 4, 7), name = "Research phase start", tooltip = "Research begins", iconClass = "e-icons e-ok" },
                    new GanttIndicators { date = new DateTime(2025, 4, 7), name = "Kick-off meeting", tooltip = "Team aligned", iconClass = "e-icons e-meeting" }
                }
            }); 

            GanttDataSourceCollection.Add(new GanttDataSource
            {
                TaskId = 6,
                TaskName = "Market research",
                StartDate = new DateTime(2025, 4, 9),
                EndDate = new DateTime(2025, 4, 18),
                Progress = 30,
                BaselineStartDate = new DateTime(2025, 4, 9),
                BaselineEndDate = new DateTime(2025, 4, 9)
            }); 

            GanttDataSourceCollection.Add(new GanttDataSource
            {
                TaskId = 7,
                TaskName = "Demand analysis",
                Progress = 40,
                ParentID = 6
            }); 

            GanttDataSourceCollection.Add(new GanttDataSource
            {
                TaskId = 8,
                TaskName = "Customer strength",
                StartDate = new DateTime(2025, 4, 9),
                EndDate = new DateTime(2025, 4, 12),
                Duration = 4,
                Progress = 30,
                ParentID = 7,
                Predecessor = "5+2",
                BaselineStartDate = new DateTime(2025, 4, 12),
                BaselineEndDate = new DateTime(2025, 4, 13)
            }); 

            GanttDataSourceCollection.Add(new GanttDataSource
            {
                TaskId = 9,
                TaskName = "Market opportunity analysis",
                StartDate = new DateTime(2025, 4, 9),
                EndDate = new DateTime(2025, 4, 12),
                Duration = 4,
                ParentID = 7,
                Predecessor = "5+2"
            }); 

            GanttDataSourceCollection.Add(new GanttDataSource
            {
                TaskId = 10,
                TaskName = "Competitor analysis",
                StartDate = new DateTime(2025, 4, 15),
                EndDate = new DateTime(2025, 4, 18),
                Duration = 4,
                Progress = 30,
                ParentID = 6,
                Predecessor = "7,8"
            }); 

            GanttDataSourceCollection.Add(new GanttDataSource
            {
                TaskId = 11,
                TaskName = "Product strength analysis",
                StartDate = new DateTime(2025, 4, 15),
                EndDate = new DateTime(2025, 4, 18),
                Duration = 4,
                Progress = 40,
                ParentID = 6,
                Predecessor = "9"
            }); 

            GanttDataSourceCollection.Add(new GanttDataSource
            {
                TaskId = 12,
                TaskName = "Design Phase Begins",
                StartDate = new DateTime(2025, 4, 17),
                EndDate = new DateTime(2025, 4, 17),
                Duration = 0,
                ParentID = 6,
                Predecessor = "10",
                Indicators = new List<GanttIndicators>
                {
                    new GanttIndicators { date = new DateTime(2025, 4, 17), name = "Design phase start", tooltip = "Design team engaged", iconClass = "e-icons e-design" },
                    new GanttIndicators { date = new DateTime(2025, 4, 17), name = "UI review", tooltip = "UI mockups reviewed", iconClass = "e-icons e-review" }
                }
            }); 

            GanttDataSourceCollection.Add(new GanttDataSource
            {
                TaskId = 13,
                TaskName = "Product design and development",
                StartDate = new DateTime(2025, 4, 19),
                EndDate = new DateTime(2025, 5, 16)
            }); 

            GanttDataSourceCollection.Add(new GanttDataSource
            {
                TaskId = 14,
                TaskName = "Functionality design",
                StartDate = new DateTime(2025, 4, 19),
                EndDate = new DateTime(2025, 4, 23),
                Duration = 4,
                Progress = 30,
                ParentID = 13,
                Predecessor = "12"
            }); 

            GanttDataSourceCollection.Add(new GanttDataSource
            {
                TaskId = 15,
                TaskName = "Quality design",
                StartDate = new DateTime(2025, 4, 19),
                EndDate = new DateTime(2025, 4, 23),
                Duration = 3,
                Progress = 40,
                ParentID = 13,
                Predecessor = "12"
            }); 

            GanttDataSourceCollection.Add(new GanttDataSource
            {
                TaskId = 16,
                TaskName = "Define reliability",
                StartDate = new DateTime(2025, 4, 24),
                EndDate = new DateTime(2025, 4, 25),
                Duration = 4,
                Progress = 30,
                ParentID = 13,
                Predecessor = "15"
            }); 

            GanttDataSourceCollection.Add(new GanttDataSource
            {
                TaskId = 17,
                TaskName = "Identifying raw materials",
                StartDate = new DateTime(2025, 4, 24),
                EndDate = new DateTime(2025, 4, 25),
                Duration = 2,
                ParentID = 13,
                Predecessor = "15"
            }); 

            GanttDataSourceCollection.Add(new GanttDataSource
            {
                TaskId = 18,
                TaskName = "Define cost plan",
                StartDate = new DateTime(2025, 4, 26),
                EndDate = new DateTime(2025, 4, 29),
                Progress = 30,
                ParentID = 13,
                Predecessor = "17"
            }); 

            GanttDataSourceCollection.Add(new GanttDataSource
            {
                TaskId = 19,
                TaskName = "Estimate manufacturing cost",
                StartDate = new DateTime(2025, 4, 26),
                EndDate = new DateTime(2025, 4, 29),
                Duration = 3,
                Progress = 40,
                ParentID = 18,
                Predecessor = "17"
            }); 

            GanttDataSourceCollection.Add(new GanttDataSource
            {
                TaskId = 20,
                TaskName = "Estimate selling cost",
                StartDate = new DateTime(2025, 4, 26),
                EndDate = new DateTime(2025, 4, 29),
                Duration = 3,
                Progress = 30,
                ParentID = 18,
                Predecessor = "17"
            }); 

            GanttDataSourceCollection.Add(new GanttDataSource
            {
                TaskId = 21,
                TaskName = "Development of final design",
                StartDate = new DateTime(2025, 4, 30),
                EndDate = new DateTime(2025, 5, 8),
                ParentID = 13
            }); 

            GanttDataSourceCollection.Add(new GanttDataSource
            {
                TaskId = 22,
                TaskName = "Develop dimensions and design",
                StartDate = new DateTime(2025, 4, 30),
                EndDate = new DateTime(2025, 5, 1),
                Duration = 4,
                Progress = 30,
                ParentID = 21,
                Predecessor = "19,20"
            }); 

            GanttDataSourceCollection.Add(new GanttDataSource
            {
                TaskId = 23,
                TaskName = "Develop designs to meet industry",
                StartDate = new DateTime(2025, 5, 2),
                EndDate = new DateTime(2025, 5, 3),
                Duration = 3,
                Progress = 40,
                ParentID = 21,
                Predecessor = "22"
            }); 

            GanttDataSourceCollection.Add(new GanttDataSource
            {
                TaskId = 24,
                TaskName = "Include all the details",
                StartDate = new DateTime(2025, 5, 6),
                EndDate = new DateTime(2025, 5, 8),
                Duration = 4,
                Progress = 30,
                ParentID = 21,
                Predecessor = "23"
            }); 

            GanttDataSourceCollection.Add(new GanttDataSource
            {
                TaskId = 25,
                TaskName = "CAD - Computer Aided Design",
                StartDate = new DateTime(2025, 5, 9),
                EndDate = new DateTime(2025, 5, 13),
                Duration = 3,
                Predecessor = "24"
            }); 

            GanttDataSourceCollection.Add(new GanttDataSource
            {
                TaskId = 26,
                TaskName = "CAM - Computer Aided Manufacturing",
                StartDate = new DateTime(2025, 5, 14),
                EndDate = new DateTime(2025, 5, 16),
                Duration = 4,
                Progress = 30,
                Predecessor = "25"
            }); 

            GanttDataSourceCollection.Add(new GanttDataSource
            {
                TaskId = 27,
                TaskName = "Finalize the design",
                StartDate = new DateTime(2025, 4, 16),
                EndDate = new DateTime(2025, 4, 16),
                Duration = 0,
                Progress = 40,
                Predecessor = "26"
            }); 

            GanttDataSourceCollection.Add(new GanttDataSource
            {
                TaskId = 28,
                TaskName = "Prototype testing",
                StartDate = new DateTime(2025, 5, 17),
                EndDate = new DateTime(2025, 5, 22),
                Duration = 4,
                Progress = 30,
                Predecessor = "27"
            }); 

            GanttDataSourceCollection.Add(new GanttDataSource
            {
                TaskId = 29,
                TaskName = "Include feedback",
                StartDate = new DateTime(2025, 5, 17),
                EndDate = new DateTime(2025, 5, 22),
                Duration = 4,
                Predecessor = "28ss",
                Indicators = new List<GanttIndicators>
                {
                    new GanttIndicators { date = new DateTime(2025, 5, 30), name = "Production phase", tooltip = "Production phase completed", iconClass = "okIcon e-icons" }
                }
            }); 

            GanttDataSourceCollection.Add(new GanttDataSource
            {
                TaskId = 30,
                TaskName = "Production Launch",
                StartDate = new DateTime(2025, 5, 23),
                EndDate = new DateTime(2025, 5, 23),
                Duration = 0,
                Predecessor = "28,29",
                Indicators = new List<GanttIndicators>
                {
                    new GanttIndicators { date = new DateTime(2025, 5, 23), name = "Production phase start", tooltip = "Factory starts", iconClass = "e-icons e-production" },
                    new GanttIndicators { date = new DateTime(2025, 5, 23), name = "Factory hand-over", tooltip = "Keys handed over", iconClass = "e-icons e-handover" }
                }
            }); 

            GanttDataSourceCollection.Add(new GanttDataSource
            {
                TaskId = 31,
                TaskName = "Assembling material into finished goods",
                StartDate = new DateTime(2025, 5, 30),
                EndDate = new DateTime(2025, 6, 5),
                Duration = 5,
                Progress = 40,
                Predecessor = "30"
            }); 

            GanttDataSourceCollection.Add(new GanttDataSource
            {
                TaskId = 32,
                TaskName = "Final product development",
                StartDate = new DateTime(2025, 6, 6),
                EndDate = new DateTime(2025, 6, 13),
                Progress = 30
            }); 

            GanttDataSourceCollection.Add(new GanttDataSource
            {
                TaskId = 33,
                TaskName = "Important improvement",
                StartDate = new DateTime(2025, 6, 6),
                EndDate = new DateTime(2025, 6, 10),
                Duration = 3,
                ParentID = 32,
                Predecessor = "31"
            }); 

            GanttDataSourceCollection.Add(new GanttDataSource
            {
                TaskId = 34,
                TaskName = "Customer testing and feedback",
                StartDate = new DateTime(2025, 6, 11),
                EndDate = new DateTime(2025, 6, 13),
                Duration = 4,
                Progress = 30,
                ParentID = 32,
                Predecessor = "33"
            }); 

            GanttDataSourceCollection.Add(new GanttDataSource
            {
                TaskId = 35,
                TaskName = "Final product development",
                StartDate = new DateTime(2025, 6, 14),
                EndDate = new DateTime(2025, 6, 19),
                Progress = 40
            }); 

            GanttDataSourceCollection.Add(new GanttDataSource
            {
                TaskId = 36,
                TaskName = "Important improvement",
                StartDate = new DateTime(2025, 6, 14),
                EndDate = new DateTime(2025, 6, 19),
                Duration = 4,
                Progress = 30,
                ParentID = 35,
                Predecessor = "34"
            }); 

            GanttDataSourceCollection.Add(new GanttDataSource
            {
                TaskId = 37,
                TaskName = "Address any unforeseen issues",
                StartDate = new DateTime(2025, 6, 14),
                EndDate = new DateTime(2025, 6, 19),
                Duration = 4,
                Progress = 30,
                Predecessor = "36ss",
                ParentID = 35,
                Indicators = new List<GanttIndicators>
                {
                    new GanttIndicators { date = new DateTime(2025, 6, 30), name = "Sales and marketing", tooltip = "Sales and marketing", iconClass = "description e-icons" }
                }
            }); 

            GanttDataSourceCollection.Add(new GanttDataSource
            {
                TaskId = 38,
                TaskName = "Finalize the product",
                StartDate = new DateTime(2025, 6, 20),
                EndDate = new DateTime(2025, 7, 1),
                Progress = 40
            }); 

            GanttDataSourceCollection.Add(new GanttDataSource
            {
                TaskId = 39,
                TaskName = "Branding the product",
                StartDate = new DateTime(2025, 6, 20),
                EndDate = new DateTime(2025, 6, 25),
                Duration = 4,
                Progress = 30,
                ParentID = 38,
                Predecessor = "37"
            }); 

            GanttDataSourceCollection.Add(new GanttDataSource
            {
                TaskId = 40,
                TaskName = "Go-to-Market",
                StartDate = new DateTime(2025, 6, 27),
                EndDate = new DateTime(2025, 6, 27),
                Duration = 0,
                ParentID = 38,
                Predecessor = "39",
                Indicators = new List<GanttIndicators>
                {
                    new GanttIndicators { date = new DateTime(2025, 6, 27), name = "Sales launch", tooltip = "Product live", iconClass = "e-icons e-launch" },
                    new GanttIndicators { date = new DateTime(2025, 6, 27), name = "Press release", tooltip = "Media coverage", iconClass = "e-icons e-press" }
                }
            }); 

            return GanttDataSourceCollection;
        }
        public static List<GanttDataSource> BaselineTemplateData()
        {
            var data = new List<GanttDataSource>();

            // =======================
            // Parent Task 1
            // =======================
            data.Add(new GanttDataSource
            {
                TaskId = 1,
                TaskName = "Consumer electronics product launch",
                StartDate = new DateTime(2024, 5, 1),
                EndDate = new DateTime(2024, 5, 14),
                Progress = 58
            });

            data.Add(new GanttDataSource
            {
                TaskId = 2,
                TaskName = "Design freeze",
                StartDate = new DateTime(2024, 5, 3),
                Duration = 3,
                Progress = 100,
                ParentID = 1,

                // ✅ Initial baseline (Syncfusion will render this)
                BaselineStartDate = new DateTime(2024, 5, 3),
                BaselineDuration = 3,

                // ✅ Revised baseline (custom)
                RevisedBaseline = new DateTime(2024, 5, 3),
                RevisedBaselineDuration = 5,

                // ✅ Final baseline (custom)
                FinalBaseline = new DateTime(2024, 5, 3),
                FinalBaselineDuration = 7
            });

            data.Add(new GanttDataSource
            {
                TaskId = 3,
                TaskName = "Prototype development",
                StartDate = new DateTime(2024, 5, 4),
                Duration = 4,
                Progress = 90,
                ParentID = 1,
                Predecessor = "2FS",

                BaselineStartDate = new DateTime(2024, 5, 7),
                BaselineDuration = 0,

                RevisedBaseline = new DateTime(2024, 5, 8),
                RevisedBaselineDuration = 1,

                FinalBaseline = new DateTime(2024, 5, 9),
                FinalBaselineDuration = 1
            });

            data.Add(new GanttDataSource
            {
                TaskId = 4,
                TaskName = "Tooling & mold setup",
                StartDate = new DateTime(2024, 5, 5),
                Duration = 3,
                Progress = 70,
                ParentID = 1,

                BaselineStartDate = new DateTime(2024, 5, 6),
                BaselineDuration = 3,

                RevisedBaseline = new DateTime(2024, 5, 6),
                RevisedBaselineDuration = 3,

                FinalBaseline = new DateTime(2024, 5, 6),
                FinalBaselineDuration = 3
            });

            data.Add(new GanttDataSource
            {
                TaskId = 5,
                TaskName = "Quality certification",
                StartDate = new DateTime(2024, 5, 8),
                Duration = 3,
                Progress = 60,
                ParentID = 1,
                Predecessor = "3FS",

                BaselineStartDate = new DateTime(2024, 5, 13),
                BaselineDuration = 3,

                RevisedBaseline = new DateTime(2024, 5, 14),
                RevisedBaselineDuration = 3,

                FinalBaseline = new DateTime(2024, 5, 15),
                FinalBaselineDuration = 3
            });

            data.Add(new GanttDataSource
            {
                TaskId = 6,
                TaskName = "Pilot production run",
                StartDate = new DateTime(2024, 5, 10),
                Duration = 4,
                Progress = 45,
                ParentID = 1,

                BaselineStartDate = new DateTime(2024, 5, 10),
                BaselineDuration = 3,

                RevisedBaseline = new DateTime(2024, 5, 10),
                RevisedBaselineDuration = 2,

                FinalBaseline = new DateTime(2024, 5, 10),
                FinalBaselineDuration = 1
            });

            data.Add(new GanttDataSource
            {
                TaskId = 7,
                TaskName = "Market launch",
                StartDate = new DateTime(2024, 5, 14),
                Duration = 1,
                Progress = 0,
                ParentID = 1,
                Predecessor = "6FS+1Day"
            });

            // =======================
            // Parent Task 2
            // =======================
            data.Add(new GanttDataSource
            {
                TaskId = 8,
                TaskName = "Marketing & sales preparation",
                StartDate = new DateTime(2024, 5, 2),
                EndDate = new DateTime(2024, 5, 13),
                Progress = 50
            });

            data.Add(new GanttDataSource
            {
                TaskId = 9,
                TaskName = "Brand messaging",
                StartDate = new DateTime(2024, 5, 2),
                Duration = 3,
                Progress = 100,
                ParentID = 8
            });

            data.Add(new GanttDataSource
            {
                TaskId = 10,
                TaskName = "Ad creative development",
                StartDate = new DateTime(2024, 5, 5),
                Duration = 0,
                Progress = 80,
                ParentID = 8,

                BaselineStartDate = new DateTime(2024, 5, 4),
                BaselineDuration = 0,

                RevisedBaseline = new DateTime(2024, 5, 5),
                RevisedBaselineDuration = 0,

                FinalBaseline = new DateTime(2024, 5, 6),
                FinalBaselineDuration = 0
            });

            data.Add(new GanttDataSource
            {
                TaskId = 11,
                TaskName = "Channel partner onboarding",
                StartDate = new DateTime(2024, 5, 9),
                Duration = 4,
                Progress = 55,
                ParentID = 8,
                Predecessor = "10FS",

                BaselineStartDate = new DateTime(2024, 5, 9),
                BaselineDuration = 1,

                RevisedBaseline = new DateTime(2024, 5, 8),
                RevisedBaselineDuration = 3,

                FinalBaseline = new DateTime(2024, 5, 9),
                FinalBaselineDuration = 1
            });

            // =======================
            // Parent Task 3
            // =======================
            data.Add(new GanttDataSource
            {
                TaskId = 12,
                TaskName = "IT & systems readiness",
                StartDate = new DateTime(2024, 5, 3),
                EndDate = new DateTime(2024, 5, 14),
                Progress = 46
            });

            data.Add(new GanttDataSource
            {
                TaskId = 13,
                TaskName = "ERP configuration",
                StartDate = new DateTime(2024, 5, 3),
                Duration = 4,
                Progress = 75,
                ParentID = 12
            });

            data.Add(new GanttDataSource
            {
                TaskId = 14,
                TaskName = "POS integration",
                StartDate = new DateTime(2024, 5, 7),
                Duration = 3,
                Progress = 50,
                ParentID = 12
            });

            data.Add(new GanttDataSource
            {
                TaskId = 15,
                TaskName = "System UAT",
                StartDate = new DateTime(2024, 5, 10),
                Duration = 4,
                Progress = 25,
                ParentID = 12,
                Predecessor = "14FS",

                BaselineStartDate = new DateTime(2024, 5, 9),
                BaselineDuration = 3,

                RevisedBaseline = new DateTime(2024, 5, 10),
                RevisedBaselineDuration = 3,

                FinalBaseline = new DateTime(2024, 5, 11),
                FinalBaselineDuration = 3
            });

            // =======================
            // Parent Task 4
            // =======================
            data.Add(new GanttDataSource
            {
                TaskId = 16,
                TaskName = "Post-launch activities",
                StartDate = new DateTime(2024, 5, 15),
                EndDate = new DateTime(2024, 5, 22),
                Progress = 12
            });

            data.Add(new GanttDataSource
            {
                TaskId = 17,
                TaskName = "Customer feedback collection",
                StartDate = new DateTime(2024, 5, 15),
                Duration = 4,
                Progress = 10,
                ParentID = 16
            });

            data.Add(new GanttDataSource
            {
                TaskId = 18,
                TaskName = "Issue fixes & patches",
                StartDate = new DateTime(2024, 5, 20),
                Duration = 3,
                Progress = 0,
                ParentID = 16,
                Predecessor = "17FS",

                BaselineStartDate = new DateTime(2024, 5, 20),
                BaselineDuration = 3,

                RevisedBaseline = new DateTime(2024, 5, 21),
                RevisedBaselineDuration = 3,

                FinalBaseline = new DateTime(2024, 5, 22),
                FinalBaselineDuration = 3
            });

            return data;
        }
        public static List<GanttDataSource> InfiniteTimelineScrollData()
        {
            var dataSource = new List<GanttDataSource>();

            // =======================
            // Project Kickoff & Planning
            // =======================
            dataSource.Add(new GanttDataSource
            {
                TaskId = 1,
                TaskName = "Project kickoff & planning",
                StartDate = new DateTime(2026, 1, 1),
                EndDate = new DateTime(2026, 1, 10)
            });

            dataSource.Add(new GanttDataSource
            {
                TaskId = 2,
                TaskName = "Requirement gathering",
                StartDate = new DateTime(2026, 1, 1),
                Duration = 5,
                Progress = 100,
                ParentID = 1
            });

            dataSource.Add(new GanttDataSource
            {
                TaskId = 3,
                TaskName = "Scope finalization",
                StartDate = new DateTime(2026, 1, 6),
                Duration = 4,
                ParentID = 1,
                Predecessor = "2"
            });

            // =======================
            // Design Phase
            // =======================
            dataSource.Add(new GanttDataSource
            {
                TaskId = 4,
                TaskName = "Design phase",
                StartDate = new DateTime(2026, 1, 11),
                EndDate = new DateTime(2026, 1, 31)
            });

            dataSource.Add(new GanttDataSource
            {
                TaskId = 5,
                TaskName = "UI/UX design",
                StartDate = new DateTime(2026, 1, 11),
                Duration = 10,
                ParentID = 4
            });

            dataSource.Add(new GanttDataSource
            {
                TaskId = 6,
                TaskName = "Architecture setup",
                StartDate = new DateTime(2026, 1, 15),
                Duration = 12,
                ParentID = 4
            });

            // =======================
            // Development Phase
            // =======================
            dataSource.Add(new GanttDataSource
            {
                TaskId = 7,
                TaskName = "Development phase",
                StartDate = new DateTime(2026, 2, 1),
                EndDate = new DateTime(2026, 3, 5)
            });

            dataSource.Add(new GanttDataSource
            {
                TaskId = 8,
                TaskName = "Frontend development",
                StartDate = new DateTime(2026, 2, 1),
                Duration = 20,
                Progress = 60,
                ParentID = 7
            });

            dataSource.Add(new GanttDataSource
            {
                TaskId = 9,
                TaskName = "Backend development",
                StartDate = new DateTime(2026, 2, 2),
                Duration = 22,
                Progress = 55,
                ParentID = 7
            });

            dataSource.Add(new GanttDataSource
            {
                TaskId = 10,
                TaskName = "API integration",
                StartDate = new DateTime(2026, 2, 20),
                Duration = 10,
                ParentID = 7,
                Predecessor = "8,9"
            });

            // =======================
            // Testing & Bug Fixing
            // =======================
            dataSource.Add(new GanttDataSource
            {
                TaskId = 11,
                TaskName = "Testing & bug fixing",
                StartDate = new DateTime(2026, 5, 6),
                EndDate = new DateTime(2026, 5, 20)
            });

            dataSource.Add(new GanttDataSource
            {
                TaskId = 12,
                TaskName = "Unit testing",
                StartDate = new DateTime(2026, 5, 6),
                Duration = 5,
                ParentID = 11
            });

            dataSource.Add(new GanttDataSource
            {
                TaskId = 13,
                TaskName = "Integration testing",
                StartDate = new DateTime(2026, 5, 10),
                Duration = 7,
                ParentID = 11,
                Predecessor = "12"
            });

            // =======================
            // Release
            // =======================
            dataSource.Add(new GanttDataSource
            {
                TaskId = 14,
                TaskName = "Release",
                StartDate = new DateTime(2026, 6, 21),
                EndDate = new DateTime(2026, 6, 30)
            });

            dataSource.Add(new GanttDataSource
            {
                TaskId = 15,
                TaskName = "Beta release",
                StartDate = new DateTime(2026, 6, 21),
                Duration = 3,
                ParentID = 14
            });

            dataSource.Add(new GanttDataSource
            {
                TaskId = 16,
                TaskName = "Production deployment",
                StartDate = new DateTime(2026, 6, 28),
                Duration = 0,
                ParentID = 14,
                Predecessor = "15"
            });

            return dataSource;
        }

        public static List<GanttDataSource> LeadLagOffsetData()
        {
            var dataSource = new List<GanttDataSource>();

            dataSource.Add(new GanttDataSource
            {
                TaskId = 1,
                TaskName = "Site preparation",
                StartDate = new DateTime(2026, 1, 6),
                EndDate = new DateTime(2026, 1, 14)
            });

            dataSource.Add(new GanttDataSource
            {
                TaskId = 2,
                TaskName = "Identify site location",
                StartDate = new DateTime(2026, 1, 6),
                Duration = 2,
                Progress = 100,
                ParentID = 1
            });

            dataSource.Add(new GanttDataSource
            {
                TaskId = 3,
                TaskName = "Soil testing",
                StartDate = new DateTime(2026, 1, 8),
                Duration = 3,
                Progress = 100,
                ParentID = 1,
                Predecessor = "2FS+2days"
            });

            dataSource.Add(new GanttDataSource
            {
                TaskId = 4,
                TaskName = "Site cleared",
                StartDate = new DateTime(2026, 1, 14),
                Duration = 3,
                Progress = 100,
                ParentID = 1
            });

            dataSource.Add(new GanttDataSource
            {
                TaskId = 5,
                TaskName = "Site handoff",
                StartDate = new DateTime(2026, 1, 14),
                Duration = 4,
                Progress = 100,
                ParentID = 1,
                Predecessor = "4SF-2days"
            });

            dataSource.Add(new GanttDataSource
            {
                TaskId = 6,
                TaskName = "Building construction",
                StartDate = new DateTime(2026, 1, 15),
                EndDate = new DateTime(2026, 1, 27)
            });

            dataSource.Add(new GanttDataSource
            {
                TaskId = 7,
                TaskName = "Foundation work",
                StartDate = new DateTime(2026, 1, 15),
                Duration = 2,
                Progress = 100,
                ParentID = 6
            });

            dataSource.Add(new GanttDataSource
            {
                TaskId = 8,
                TaskName = "Structural framing",
                StartDate = new DateTime(2026, 1, 16),
                Duration = 2,
                Progress = 100,
                ParentID = 6,
                Predecessor = "7SS-4days"
            });

            dataSource.Add(new GanttDataSource
            {
                TaskId = 9,
                TaskName = "MEP installation",
                StartDate = new DateTime(2026, 1, 13),
                Duration = 2,
                Progress = 100,
                ParentID = 6
            });

            dataSource.Add(new GanttDataSource
            {
                TaskId = 10,
                TaskName = "Interior finishing",
                StartDate = new DateTime(2026, 1, 23),
                Duration = 2,
                Progress = 100,
                ParentID = 6,
                Predecessor = "9FF-1day"
            });

            dataSource.Add(new GanttDataSource
            {
                TaskId = 11,
                TaskName = "Construction closeout",
                StartDate = new DateTime(2026, 1, 25),
                Duration = 2,
                Progress = 100,
                ParentID = 6,
                Predecessor = "10FS"
            });

            dataSource.Add(new GanttDataSource
            {
                TaskId = 12,
                TaskName = "Building handover",
                StartDate = new DateTime(2026, 1, 27),
                Duration = 0,
                Progress = 100,
                ParentID = 6,
                Predecessor = "11FF+1day"
            });

            dataSource.Add(new GanttDataSource
            {
                TaskId = 13,
                TaskName = "Final inspections",
                StartDate = new DateTime(2026, 1, 28),
                Duration = 3
            });

            dataSource.Add(new GanttDataSource
            {
                TaskId = 14,
                TaskName = "Structural inspection",
                StartDate = new DateTime(2026, 1, 28),
                Duration = 1,
                Progress = 100,
                ParentID = 13
            });

            dataSource.Add(new GanttDataSource
            {
                TaskId = 15,
                TaskName = "Safety audit",
                StartDate = new DateTime(2026, 1, 29),
                Duration = 1,
                Progress = 100,
                ParentID = 13,
                Predecessor = "14FS+1day"
            });

            dataSource.Add(new GanttDataSource
            {
                TaskId = 16,
                TaskName = "Punch list",
                StartDate = new DateTime(2026, 1, 30),
                Duration = 1,
                Progress = 100,
                ParentID = 13,
                Predecessor = "15FS+1day"
            });

            dataSource.Add(new GanttDataSource
            {
                TaskId = 17,
                TaskName = "Client walkthrough",
                StartDate = new DateTime(2026, 1, 31),
                Duration = 1,
                Progress = 100,
                ParentID = 13,
                Predecessor = "16FS+1day"
            });

            dataSource.Add(new GanttDataSource
            {
                TaskId = 18,
                TaskName = "Correct defects",
                StartDate = new DateTime(2026, 2, 1),
                Duration = 2,
                Progress = 100,
                ParentID = 13,
                Predecessor = "17FS+1day"
            });

            dataSource.Add(new GanttDataSource
            {
                TaskId = 19,
                TaskName = "Final handover preparation",
                StartDate = new DateTime(2026, 2, 3),
                Duration = 1,
                Progress = 100,
                ParentID = 13,
                Predecessor = "18FS+1day"
            });

            dataSource.Add(new GanttDataSource
            {
                TaskId = 20,
                TaskName = "Project completion",
                StartDate = new DateTime(2026, 2, 4),
                Duration = 0,
                Progress = 100,
                ParentID = 13,
                Predecessor = "19FS+1day"
            });

            return dataSource;
        }

        public static List<GanttDataSource> DependencyData()
        {
            var dataSource = new List<GanttDataSource>();

            dataSource.Add(new GanttDataSource
            {
                TaskId = 1,
                TaskName = "Site preparation",
                StartDate = new DateTime(2026, 1, 6),
                EndDate = new DateTime(2026, 1, 14)
            });

            dataSource.Add(new GanttDataSource
            {
                TaskId = 2,
                TaskName = "Identify site location",
                StartDate = new DateTime(2026, 1, 6),
                Duration = 2,
                Progress = 100,
                ParentID = 1
            });

            dataSource.Add(new GanttDataSource
            {
                TaskId = 3,
                TaskName = "Soil testing",
                StartDate = new DateTime(2026, 1, 8),
                Duration = 3,
                Progress = 100,
                ParentID = 1,
                Predecessor = "2FS"
            });

            dataSource.Add(new GanttDataSource
            {
                TaskId = 4,
                TaskName = "Site cleared",
                StartDate = new DateTime(2026, 1, 14),
                Duration = 3,
                Progress = 100,
                ParentID = 1
            });

            dataSource.Add(new GanttDataSource
            {
                TaskId = 5,
                TaskName = "Site handoff",
                StartDate = new DateTime(2026, 1, 14),
                Duration = 3,
                Progress = 100,
                ParentID = 1,
                Predecessor = "4SF"
            });

            dataSource.Add(new GanttDataSource
            {
                TaskId = 6,
                TaskName = "Building construction",
                StartDate = new DateTime(2026, 1, 15),
                EndDate = new DateTime(2026, 1, 27)
            });

            dataSource.Add(new GanttDataSource
            {
                TaskId = 7,
                TaskName = "Foundation work",
                StartDate = new DateTime(2026, 1, 12),
                Duration = 3,
                Progress = 100,
                ParentID = 6
            });

            dataSource.Add(new GanttDataSource
            {
                TaskId = 8,
                TaskName = "Structural framing",
                StartDate = new DateTime(2026, 1, 16),
                Duration = 5,
                Progress = 100,
                ParentID = 6,
                Predecessor = "7SS"
            });

            dataSource.Add(new GanttDataSource
            {
                TaskId = 9,
                TaskName = "MEP installation",
                StartDate = new DateTime(2026, 1, 14),
                Duration = 3,
                Progress = 100,
                ParentID = 6
            });

            dataSource.Add(new GanttDataSource
            {
                TaskId = 10,
                TaskName = "Interior finishing",
                StartDate = new DateTime(2026, 1, 24),
                Duration = 2,
                Progress = 100,
                ParentID = 6,
                Predecessor = "9FF"
            });

            dataSource.Add(new GanttDataSource
            {
                TaskId = 11,
                TaskName = "Construction closeout",
                StartDate = new DateTime(2026, 1, 26),
                Duration = 1,
                Progress = 100,
                ParentID = 6,
                Predecessor = "10SF"
            });

            dataSource.Add(new GanttDataSource
            {
                TaskId = 12,
                TaskName = "Building handover",
                StartDate = new DateTime(2026, 1, 27),
                Duration = 0,
                Progress = 100,
                ParentID = 6,
                Predecessor = "11FS"
            });

            dataSource.Add(new GanttDataSource
            {
                TaskId = 13,
                TaskName = "Final inspections",
                StartDate = new DateTime(2026, 1, 28),
                Duration = 3,
                Progress = 100
            });

            dataSource.Add(new GanttDataSource
            {
                TaskId = 14,
                TaskName = "Structural inspection",
                StartDate = new DateTime(2026, 1, 13),
                Duration = 3,
                Progress = 100,
                ParentID = 13
            });

            dataSource.Add(new GanttDataSource
            {
                TaskId = 15,
                TaskName = "Safety audit",
                StartDate = new DateTime(2026, 1, 16),
                Duration = 2,
                Progress = 100,
                ParentID = 13,
                Predecessor = "14FS"
            });

            dataSource.Add(new GanttDataSource
            {
                TaskId = 16,
                TaskName = "Punch list",
                StartDate = new DateTime(2026, 1, 30),
                Duration = 4,
                Progress = 100,
                ParentID = 13,
                Predecessor = "15FS"
            });

            dataSource.Add(new GanttDataSource
            {
                TaskId = 17,
                TaskName = "Client walkthrough",
                StartDate = new DateTime(2026, 1, 31),
                Duration = 2,
                Progress = 100,
                ParentID = 13,
                Predecessor = "16FS"
            });

            dataSource.Add(new GanttDataSource
            {
                TaskId = 18,
                TaskName = "Correct defects",
                StartDate = new DateTime(2026, 2, 1),
                Duration = 3,
                Progress = 100,
                ParentID = 13,
                Predecessor = "17FS"
            });

            dataSource.Add(new GanttDataSource
            {
                TaskId = 19,
                TaskName = "Final handover preparation",
                StartDate = new DateTime(2026, 2, 3),
                Duration = 2,
                Progress = 100,
                ParentID = 13,
                Predecessor = "18FS"
            });

            dataSource.Add(new GanttDataSource
            {
                TaskId = 20,
                TaskName = "Project completion",
                StartDate = new DateTime(2026, 2, 4),
                Duration = 0,
                Progress = 100,
                ParentID = 13,
                Predecessor = "19FS"
            });

            return dataSource;
        }

        public static List<GanttDataSource> TaskCalendarData()
        {
            return new List<GanttDataSource>
            {
                new GanttDataSource
                {
                    TaskId = 1,
                    TaskName = "PLO Kickoff",
                    StartDate = new DateTime(2026, 7, 6),
                    EndDate = new DateTime(2026, 7, 15),
                    Calendar="",
                    SubTasks = new List<GanttDataSource>
                    {
                        new GanttDataSource
                        {
                            TaskId = 2,
                            TaskName = "PLO Charter sign-off",
                            StartDate = new DateTime(2026, 7, 5),
                            Duration = 4,
                            Progress = 100
                        },
                        new GanttDataSource
                        {
                            TaskId = 3,
                            TaskName = "Stakeholder mapping",
                            StartDate = new DateTime(2026, 7, 5),
                            Duration = 4,
                            Progress = 80,
                            Calendar = "Steering-committee"
                        },
                        new GanttDataSource
                        {
                            TaskId = 4,
                            TaskName = "Initial risk register",
                            StartDate = new DateTime(2026, 7, 5),
                            Duration = 4,
                            Progress = 60,
                            Calendar = "Compliance-audit"
                        }
                    }
                },

                new GanttDataSource
                {
                    TaskId = 5,
                    TaskName = "Architecture Review",
                    StartDate = new DateTime(2026, 7, 13),
                    EndDate = new DateTime(2026, 7, 23),
                    Calendar="",
                    SubTasks = new List<GanttDataSource>
                    {
                        new GanttDataSource
                        {
                            TaskId = 6,
                            TaskName = "Solution architecture draft",
                            StartDate = new DateTime(2026, 7, 13),
                            Duration = 3,
                            Progress = 70,
                            Calendar = "Tech-review"
                        },
                        new GanttDataSource
                        {
                            TaskId = 7,
                            TaskName = "Technical review board",
                            StartDate = new DateTime(2026, 7, 16),
                            Duration = 2,
                            Progress = 50,
                            Calendar = "Tech-review",
                            Predecessor = "6"
                        },
                        new GanttDataSource
                        {
                            TaskId = 8,
                            TaskName = "Architecture sign-off",
                            StartDate = new DateTime(2026, 7, 20),
                            Duration = 2,
                            Progress = 30,
                            Calendar = "Steering-committee"
                        }
                    }
                },

                new GanttDataSource
                {
                    TaskId = 9,
                    TaskName = "Compliance & Audit",
                    StartDate = new DateTime(2026, 7, 15),
                    EndDate = new DateTime(2026, 7, 29),
                    Calendar="",
                    SubTasks = new List<GanttDataSource>
                    {
                        new GanttDataSource
                        {
                            TaskId = 10,
                            TaskName = "Audit readiness checklist",
                            StartDate = new DateTime(2026, 7, 15),
                            Duration = 3,
                            Progress = 65,
                            Calendar = "Compliance-audit"
                        },
                        new GanttDataSource
                        {
                            TaskId = 11,
                            TaskName = "Internal compliance walkthrough",
                            StartDate = new DateTime(2026, 7, 20),
                            Duration = 4,
                            Progress = 40,
                            Calendar = "Compliance-audit",
                            Predecessor = "10"
                        },
                        new GanttDataSource
                        {
                            TaskId = 12,
                            TaskName = "External auditor session",
                            StartDate = new DateTime(2026, 7, 27),
                            Duration = 2,
                            Progress = 0,
                            Calendar = "Compliance-audit",
                            Predecessor = "11"
                        }
                    }
                }
            };
        }

        public static List<GanttDataSource> VirtualTempData()
        {
            return new List<GanttDataSource>
            {
                new GanttDataSource
                {
                    TaskId = 1,
                    TaskName = "Product concept",
                    StartDate = new DateTime(2026, 3, 31),
                    EndDate = new DateTime(2026, 4, 9),
                    ParentID = 0,
                    Progress = 32
                },
                new GanttDataSource
                {
                    TaskId = 2,
                    TaskName = "Defining the product and its usage",
                    StartDate = new DateTime(2026, 3, 31),
                    Duration = 5,
                    Progress = 30,
                    ParentID = 1
                },
                new GanttDataSource
                {
                    TaskId = 3,
                    TaskName = "Defining target audience",
                    StartDate = new DateTime(2026, 4, 3),
                    Duration = 3,
                    ParentID = 1
                },
                new GanttDataSource
                {
                    TaskId = 4,
                    TaskName = "Prepare product sketch and notes",
                    StartDate = new DateTime(2026, 4, 6),
                    Duration = 2,
                    Progress = 30,
                    ParentID = 1
                },
                new GanttDataSource
                {
                    TaskId = 5,
                    TaskName = "Concept approval",
                    StartDate = new DateTime(2026, 4, 9),
                    Duration = 0,
                    ParentID = 0
                },
                new GanttDataSource
                {
                    TaskId = 6,
                    TaskName = "Market research",
                    StartDate = new DateTime(2026, 4, 11),
                    EndDate = new DateTime(2026, 4, 24),
                    ParentID = 0,
                    Progress = 34
                },
                new GanttDataSource
                {
                    TaskId = 7,
                    TaskName = "Demand analysis",
                    StartDate = new DateTime(2026, 4, 11),
                    EndDate = new DateTime(2026, 4, 19),
                    ParentID = 6
                },
                new GanttDataSource
                {
                    TaskId = 8,
                    TaskName = "Customer strength",
                    StartDate = new DateTime(2026, 4, 11),
                    Duration = 4,
                    ParentID = 7,
                    Progress = 30
                },
                new GanttDataSource
                {
                    TaskId = 9,
                    TaskName = "Market opportunity analysis",
                    StartDate = new DateTime(2026, 4, 16),
                    Duration = 4,
                    ParentID = 7
                },
                new GanttDataSource
                {
                    TaskId = 10,
                    TaskName = "Competitor analysis",
                    StartDate = new DateTime(2026, 4, 19),
                    Duration = 4,
                    ParentID = 6,
                    Progress = 30
                },
                new GanttDataSource
                {
                    TaskId = 11,
                    TaskName = "Product strength analsysis",
                    StartDate = new DateTime(2026, 4, 19),
                    Duration = 4,
                    ParentID = 6
                },
                new GanttDataSource
                {
                    TaskId = 12,
                    TaskName = "Research complete",
                    StartDate = new DateTime(2026, 4, 24),
                    Duration = 0,
                    ParentID = 6
                },
                new GanttDataSource
                {
                    TaskId = 13,
                    TaskName = "Product design and development",
                    StartDate = new DateTime(2026, 4, 25),
                    EndDate = new DateTime(2026, 5, 20),
                    ParentID = 0,
                    Progress = 32
                },
                new GanttDataSource
                {
                    TaskId = 14,
                    TaskName = "Functionality design",
                    StartDate = new DateTime(2026, 4, 25),
                    Duration = 3,
                    ParentID = 13,
                    Progress = 30
                },
                new GanttDataSource
                {
                    TaskId = 15,
                    TaskName = "Quality design",
                    StartDate = new DateTime(2026, 4, 28),
                    Duration = 3,
                    ParentID = 13
                },
                new GanttDataSource
                {
                    TaskId = 16,
                    TaskName = "Define reliability",
                    StartDate = new DateTime(2026, 4, 30),
                    Duration = 2,
                    Progress = 30,
                    ParentID = 13
                },
                new GanttDataSource
                {
                    TaskId = 17,
                    TaskName = "Identifying raw materials",
                    StartDate = new DateTime(2026, 5, 1),
                    Duration = 2,
                    ParentID = 13
                },
                new GanttDataSource
                {
                    TaskId = 18,
                    TaskName = "Define cost plan",
                    StartDate = new DateTime(2026, 5, 4),
                    EndDate = new DateTime(2026, 5, 11),
                    ParentID = 13,
                    Progress = 33
                },
                new GanttDataSource
                {
                    TaskId = 19,
                    TaskName = "Manufacturing cost",
                    StartDate = new DateTime(2026, 5, 4),
                    Duration = 4,
                    Progress = 30,
                    ParentID = 18
                },
                new GanttDataSource
                {
                    TaskId = 20,
                    TaskName = "Selling cost",
                    StartDate = new DateTime(2026, 5, 8),
                    Duration = 4,
                    ParentID = 18
                },
                new GanttDataSource
                {
                    TaskId = 21,
                    TaskName = "Development of the final design",
                    StartDate = new DateTime(2026, 5, 4),
                    EndDate = new DateTime(2026, 5, 11),
                    ParentID = 13,
                    Progress = 36
                },
                new GanttDataSource
                {
                    TaskId = 22,
                    TaskName = "Defining dimensions and package volume",
                    StartDate = new DateTime(2026, 5, 4),
                    Duration = 2,
                    ParentID = 21,
                    Progress = 30
                },
                new GanttDataSource
                {
                    TaskId = 23,
                    TaskName = "Develop design to meet industry standards",
                    StartDate = new DateTime(2026, 5, 6),
                    Duration = 2,
                    ParentID = 21
                },
                new GanttDataSource
                {
                    TaskId = 24,
                    TaskName = "Include all the details",
                    StartDate = new DateTime(2026, 5, 8),
                    Duration = 4,
                    ParentID = 21
                },
                new GanttDataSource
                {
                    TaskId = 25,
                    TaskName = "CAD computer-aided design",
                    StartDate = new DateTime(2026, 5, 12),
                    Duration = 3,
                    ParentID = 13,
                    Progress = 30
                },
                new GanttDataSource
                {
                    TaskId = 26,
                    TaskName = "CAM computer-aided manufacturing",
                    StartDate = new DateTime(2026, 5, 16),
                    Duration = 3,
                    ParentID = 13
                },
                new GanttDataSource
                {
                    TaskId = 27,
                    TaskName = "Design complete",
                    StartDate = new DateTime(2026, 5, 20),
                    Duration = 0,
                    ParentID = 13
                },
                new GanttDataSource
                {
                    TaskId = 28,
                    TaskName = "Prototype testing",
                    StartDate = new DateTime(2026, 5, 22),
                    Duration = 4,
                    Progress = 30,
                    ParentID = 0
                },
                new GanttDataSource
                {
                    TaskId = 29,
                    TaskName = "Include feedback",
                    StartDate = new DateTime(2026, 5, 22),
                    Duration = 4,
                    ParentID = 0
                },
                new GanttDataSource
                {
                    TaskId = 30,
                    TaskName = "Manufacturing",
                    StartDate = new DateTime(2026, 5, 27),
                    Duration = 5,
                    Progress = 30,
                    ParentID = 0
                },
                new GanttDataSource
                {
                    TaskId = 31,
                    TaskName = "Assembling materials to finsihed goods",
                    StartDate = new DateTime(2026, 6, 2),
                    Duration = 5,
                    ParentID = 0
                },
                new GanttDataSource
                {
                    TaskId = 32,
                    TaskName = "Feedback and testing",
                    StartDate = new DateTime(2026, 6, 6),
                    EndDate = new DateTime(2026, 6, 13),
                    ParentID = 0,
                    Progress = 48
                },
                new GanttDataSource
                {
                    TaskId = 33,
                    TaskName = "Internal testing and feedback",
                    StartDate = new DateTime(2026, 6, 6),
                    Duration = 3,
                    ParentID = 32,
                    Progress = 45
                },
                new GanttDataSource
                {
                    TaskId = 34,
                    TaskName = "Customer testing and feedback",
                    StartDate = new DateTime(2026, 6, 10),
                    Duration = 4,
                    ParentID = 32,
                    Progress = 50
                },
                new GanttDataSource
                {
                    TaskId = 35,
                    TaskName = "Final product development",
                    StartDate = new DateTime(2026, 6, 14),
                    EndDate = new DateTime(2026, 6, 19),
                    ParentID = 0,
                    Progress = 30
                },
                new GanttDataSource
                {
                    TaskId = 36,
                    TaskName = "Important improvements",
                    StartDate = new DateTime(2026, 6, 14),
                    Duration = 4,
                    Progress = 30,
                    ParentID = 35
                },
                new GanttDataSource
                {
                    TaskId = 37,
                    TaskName = "Address any unforeseen issues",
                    StartDate = new DateTime(2026, 6, 16),
                    Duration = 4,
                    Progress = 30,
                    ParentID = 35
                },
                new GanttDataSource
                {
                    TaskId = 38,
                    TaskName = "Final product",
                    StartDate = new DateTime(2026, 6, 20),
                    EndDate = new DateTime(2026, 6, 28),
                    ParentID = 0,
                    Progress = 32
                },
                new GanttDataSource
                {
                    TaskId = 39,
                    TaskName = "Branding product",
                    StartDate = new DateTime(2026, 6, 20),
                    Duration = 4,
                    ParentID = 38
                },
                new GanttDataSource
                {
                    TaskId = 40,
                    TaskName = "Marketing and presales",
                    StartDate = new DateTime(2026, 6, 25),
                    EndDate = new DateTime(2026, 6, 28),
                    Duration = 4,
                    Progress = 30,
                    ParentID = 38
                }
            };
        }

        public static List<GanttDataSource> GenerateVirtualData(int count)
        {
            List<GanttDataSource> virtualData = new List<GanttDataSource>();
            List<GanttDataSource> tempData = VirtualTempData();

            for (int i = 0; virtualData.Count < count; i++)
            {
                int x = virtualData.Count + 1;

                virtualData.Add(new GanttDataSource
                {
                    TaskId = x,
                    TaskName = "Project " + (i + 1),
                    StartDate = tempData[0].StartDate,
                    EndDate = tempData[tempData.Count - 1].EndDate,
                    Progress = 30
                });

                for (int j = 0; j < tempData.Count && virtualData.Count < count; j++)
                {
                    var task = tempData[j];
                    virtualData.Add(new GanttDataSource
                    {
                        TaskId = task.TaskId + x,
                        TaskName = task.TaskName,
                        StartDate = task.StartDate,
                        EndDate = task.EndDate,
                        Duration = task.Duration,
                        Progress = task.Progress,
                        ParentID = task.ParentID + x,
                        Predecessor = (task.TaskId + x - 1).ToString()
                    });
                }
            }
            return virtualData;
        }

        public class GanttFeatureTask
        {
            public int TaskID { get; set; }
            public string TaskName { get; set; } = string.Empty;
            public int? ParentID { get; set; }
            public DateTime? StartDate { get; set; }
            public DateTime? EndDate { get; set; }
            public int? Duration { get; set; }
            public int Progress { get; set; }
            public string? Predecessor { get; set; }
            public bool Milestone { get; set; }
            public List<GanttFeatureTask>? SubTasks { get; set; }
            public int? BaselineDuration { get; set; }
            public DateTime? BaselineStartDate { get; set; }
            public DateTime? BaselineEndDate { get; set; }
            public int? BaselineDuration1 { get; set; }
            public DateTime? BaselineStartDate1 { get; set; }
            public DateTime? BaselineEndDate1 { get; set; }
            public int? BaselineDuration2 { get; set; }
            public DateTime? BaselineStartDate2 { get; set; }
            public DateTime? BaselineEndDate2 { get; set; }
            public int? BaselineDuration3 { get; set; }
            public DateTime? BaselineStartDate3 { get; set; }
            public DateTime? BaselineEndDate3 { get; set; }
            public double? Cost { get; set; }
            public double? PlannedBudget { get; set; }
            public double? ActualCost { get; set; }
            public bool? IsRollup { get; set; }
            public bool? IsExpanded { get; set; }
            public bool? InActive { get; set; }
        }

        public static List<GanttFeatureTask> StackedHeaderData()
        {
            return new List<GanttFeatureTask>
            {
                new GanttFeatureTask
                {
                    TaskID = 1, TaskName = "Product release planning", StartDate = new DateTime(2026, 1, 6), EndDate = new DateTime(2026, 1, 12), Progress = 100,
                    SubTasks = new List<GanttFeatureTask>
                    {
                        new GanttFeatureTask { TaskID = 2, TaskName = "Requirements analysis", StartDate = new DateTime(2026, 1, 6), EndDate = new DateTime(2026, 1, 8), BaselineStartDate = new DateTime(2026, 1, 5), BaselineEndDate = new DateTime(2026, 1, 7), Progress = 60 },
                        new GanttFeatureTask { TaskID = 3, TaskName = "Stakeholder approval", StartDate = new DateTime(2026, 1, 11), EndDate = new DateTime(2026, 1, 15), Progress = 35 },
                        new GanttFeatureTask { TaskID = 4, TaskName = "Project kickoff", StartDate = new DateTime(2026, 1, 13), EndDate = new DateTime(2026, 1, 12), Duration = 0, BaselineStartDate = new DateTime(2026, 1, 13), BaselineEndDate = new DateTime(2026, 1, 12), BaselineDuration = 0, Progress = 100 }
                    }
                },
                new GanttFeatureTask
                {
                    TaskID = 5, TaskName = "Solution design", StartDate = new DateTime(2026, 1, 13), EndDate = new DateTime(2026, 1, 24), Progress = 90,
                    SubTasks = new List<GanttFeatureTask>
                    {
                        new GanttFeatureTask { TaskID = 6, TaskName = "Architecture design", StartDate = new DateTime(2026, 1, 13), EndDate = new DateTime(2026, 1, 17), BaselineStartDate = new DateTime(2026, 1, 13), BaselineEndDate = new DateTime(2026, 1, 16), Progress = 50 },
                        new GanttFeatureTask { TaskID = 7, TaskName = "Database modeling", StartDate = new DateTime(2026, 1, 6), EndDate = new DateTime(2026, 1, 9), Progress = 90 },
                        new GanttFeatureTask { TaskID = 8, TaskName = "User interface design", StartDate = new DateTime(2026, 1, 21), EndDate = new DateTime(2026, 1, 24), Progress = 80 }
                    }
                },
                new GanttFeatureTask
                {
                    TaskID = 9, TaskName = "Application development", StartDate = new DateTime(2026, 1, 25), EndDate = new DateTime(2026, 2, 18), Progress = 65,
                    SubTasks = new List<GanttFeatureTask>
                    {
                        new GanttFeatureTask { TaskID = 10, TaskName = "Frontend development", StartDate = new DateTime(2026, 1, 25), EndDate = new DateTime(2026, 1, 30), BaselineStartDate = new DateTime(2026, 1, 24), BaselineEndDate = new DateTime(2026, 1, 29), Progress = 100 },
                        new GanttFeatureTask { TaskID = 11, TaskName = "Backend development", StartDate = new DateTime(2026, 1, 31), EndDate = new DateTime(2026, 2, 5), BaselineStartDate = new DateTime(2026, 1, 30), BaselineEndDate = new DateTime(2026, 2, 4), Progress = 90 },
                        new GanttFeatureTask { TaskID = 12, TaskName = "API integration", StartDate = new DateTime(2026, 1, 13), EndDate = new DateTime(2026, 1, 17), BaselineStartDate = new DateTime(2026, 1, 15), BaselineEndDate = new DateTime(2026, 1, 17), Progress = 60 },
                        new GanttFeatureTask { TaskID = 13, TaskName = "Feature validation", StartDate = new DateTime(2026, 2, 12), EndDate = new DateTime(2026, 2, 18), BaselineStartDate = new DateTime(2026, 2, 11), BaselineEndDate = new DateTime(2026, 2, 17), Progress = 30 }
                    }
                },
                new GanttFeatureTask
                {
                    TaskID = 14, TaskName = "Quality assurance", StartDate = new DateTime(2026, 2, 19), EndDate = new DateTime(2026, 3, 4), Progress = 40,
                    SubTasks = new List<GanttFeatureTask>
                    {
                        new GanttFeatureTask { TaskID = 15, TaskName = "Unit testing", StartDate = new DateTime(2026, 2, 19), EndDate = new DateTime(2026, 2, 21), BaselineStartDate = new DateTime(2026, 2, 18), BaselineEndDate = new DateTime(2026, 2, 20), Progress = 100 },
                        new GanttFeatureTask { TaskID = 16, TaskName = "Integration testing", StartDate = new DateTime(2026, 1, 12), EndDate = new DateTime(2026, 1, 17), BaselineStartDate = new DateTime(2026, 1, 14), BaselineEndDate = new DateTime(2026, 1, 17), Progress = 50 },
                        new GanttFeatureTask { TaskID = 17, TaskName = "System testing", StartDate = new DateTime(2026, 2, 26), EndDate = new DateTime(2026, 2, 28), BaselineStartDate = new DateTime(2026, 2, 25), BaselineEndDate = new DateTime(2026, 2, 27), Progress = 20 },
                        new GanttFeatureTask { TaskID = 18, TaskName = "User acceptance testing", StartDate = new DateTime(2026, 3, 1), EndDate = new DateTime(2026, 3, 4), BaselineStartDate = new DateTime(2026, 2, 28), BaselineEndDate = new DateTime(2026, 3, 3), Progress = 0 }
                    }
                },
                new GanttFeatureTask
                {
                    TaskID = 19, TaskName = "Production deployment", StartDate = new DateTime(2026, 1, 15), EndDate = new DateTime(2026, 1, 23), Progress = 0,
                    SubTasks = new List<GanttFeatureTask>
                    {
                        new GanttFeatureTask { TaskID = 20, TaskName = "Environment preparation", StartDate = new DateTime(2026, 1, 14), EndDate = new DateTime(2026, 1, 17), BaselineStartDate = new DateTime(2026, 1, 13), BaselineEndDate = new DateTime(2026, 1, 16), Progress = 0 },
                        new GanttFeatureTask { TaskID = 21, TaskName = "Go-live activities", StartDate = new DateTime(2026, 1, 19), EndDate = new DateTime(2026, 1, 23), BaselineStartDate = new DateTime(2026, 1, 21), BaselineEndDate = new DateTime(2026, 1, 24), Progress = 0 },
                        new GanttFeatureTask { TaskID = 22, TaskName = "Post-deployment verification", StartDate = new DateTime(2026, 1, 27), EndDate = new DateTime(2026, 1, 30), BaselineStartDate = new DateTime(2026, 1, 28), BaselineEndDate = new DateTime(2026, 1, 30), Progress = 0 }
                    }
                }
            };
        }

        public static List<GanttFeatureTask> RollupTaskData()
        {
            return new List<GanttFeatureTask>
            {
                new GanttFeatureTask { TaskID = 1, TaskName = "Artist management" },
                new GanttFeatureTask { TaskID = 2, TaskName = "Contracts & agreements", ParentID = 1, IsRollup = true, IsExpanded = false },
                new GanttFeatureTask { TaskID = 3, TaskName = "Headliner contract", ParentID = 2, StartDate = new DateTime(2026, 3, 1), Duration = 3, Progress = 100, IsRollup = true },
                new GanttFeatureTask { TaskID = 4, TaskName = "Supporting artists contract", ParentID = 2, StartDate = new DateTime(2026, 3, 5), Duration = 3, Progress = 75, Predecessor = "3FS", IsRollup = true },
                new GanttFeatureTask { TaskID = 5, TaskName = "Artist contracts approved", ParentID = 2, StartDate = new DateTime(2026, 3, 9), Duration = 0, Progress = 100, Milestone = true, Predecessor = "4FS", IsRollup = true },
                new GanttFeatureTask { TaskID = 6, TaskName = "Logistics", ParentID = 1, IsExpanded = false },
                new GanttFeatureTask { TaskID = 7, TaskName = "Travel arrangements", ParentID = 6, StartDate = new DateTime(2026, 3, 18), Duration = 4, Progress = 45, Predecessor = "8FS", IsRollup = true },
                new GanttFeatureTask { TaskID = 8, TaskName = "Accommodation booking", ParentID = 6, StartDate = new DateTime(2026, 3, 13), Duration = 3, Progress = 80, Predecessor = "5FS", IsRollup = true },
                new GanttFeatureTask { TaskID = 9, TaskName = "Artist arrival confirmed", ParentID = 6, StartDate = new DateTime(2026, 3, 12), Duration = 0, Progress = 100, Milestone = true, Predecessor = "7FS", IsRollup = true },
                new GanttFeatureTask { TaskID = 10, TaskName = "Venue & infrastructure" },
                new GanttFeatureTask { TaskID = 11, TaskName = "Main stage", ParentID = 10 },
                new GanttFeatureTask { TaskID = 12, TaskName = "Stage construction", ParentID = 11, StartDate = new DateTime(2026, 3, 1), Duration = 5, Progress = 100, IsRollup = true },
                new GanttFeatureTask { TaskID = 13, TaskName = "Lighting setup", ParentID = 11, StartDate = new DateTime(2026, 3, 7), Duration = 3, Progress = 70, IsRollup = true },
                new GanttFeatureTask { TaskID = 14, TaskName = "Sound system installation", ParentID = 11, StartDate = new DateTime(2026, 3, 10), Duration = 4, Progress = 40, Predecessor = "13FS", IsRollup = true },
                new GanttFeatureTask { TaskID = 15, TaskName = "Stage ready", ParentID = 11, StartDate = new DateTime(2026, 3, 15), Duration = 0, Progress = 100, Milestone = true, IsRollup = true },
                new GanttFeatureTask { TaskID = 16, TaskName = "Festival grounds", ParentID = 10 },
                new GanttFeatureTask { TaskID = 17, TaskName = "Crowd barrier setup", ParentID = 16, StartDate = new DateTime(2026, 3, 5), Duration = 3, Progress = 90, IsRollup = true },
                new GanttFeatureTask { TaskID = 18, TaskName = "Food court installation", ParentID = 16, StartDate = new DateTime(2026, 3, 17), Duration = 4, Progress = 55, Predecessor = "17FS", IsRollup = true },
                new GanttFeatureTask { TaskID = 19, TaskName = "Grounds inspection", ParentID = 16, StartDate = new DateTime(2026, 3, 14), Duration = 0, Progress = 100, Milestone = true, Predecessor = "18FS", IsRollup = true },
                new GanttFeatureTask { TaskID = 20, TaskName = "Marketing & operations", IsExpanded = false },
                new GanttFeatureTask { TaskID = 21, TaskName = "Marketing campaign", ParentID = 20 },
                new GanttFeatureTask { TaskID = 22, TaskName = "Social media promotion", ParentID = 21, StartDate = new DateTime(2026, 3, 1), Duration = 4, Progress = 100, IsRollup = true },
                new GanttFeatureTask { TaskID = 23, TaskName = "Influencer outreach", ParentID = 21, StartDate = new DateTime(2026, 3, 6), Duration = 3, Progress = 65, Predecessor = "22FS", IsRollup = true },
                new GanttFeatureTask { TaskID = 24, TaskName = "Ticket sales open", ParentID = 21, StartDate = new DateTime(2026, 3, 10), Duration = 0, Progress = 100, Milestone = true, Predecessor = "23FS", IsRollup = true },
                new GanttFeatureTask { TaskID = 25, TaskName = "Event operations", ParentID = 20 },
                new GanttFeatureTask { TaskID = 26, TaskName = "Security planning", ParentID = 25, StartDate = new DateTime(2026, 3, 7), Duration = 4, Progress = 85, IsRollup = true },
                new GanttFeatureTask { TaskID = 27, TaskName = "Volunteer training", ParentID = 25, StartDate = new DateTime(2026, 3, 12), Duration = 3, Progress = 60, Predecessor = "26FS", IsRollup = true },
                new GanttFeatureTask { TaskID = 28, TaskName = "Vendor coordination", ParentID = 25, StartDate = new DateTime(2026, 3, 16), Duration = 3, Progress = 35, Predecessor = "27FS", IsRollup = true },
                new GanttFeatureTask { TaskID = 29, TaskName = "Operations approved", ParentID = 25, StartDate = new DateTime(2026, 3, 20), Duration = 0, Progress = 100, Milestone = true, Predecessor = "28FS", IsRollup = true },
                new GanttFeatureTask { TaskID = 30, TaskName = "Festival opening day", StartDate = new DateTime(2026, 3, 25), Duration = 0, Progress = 0, Milestone = true, Predecessor = "29FS" }
            };
        }

        public static List<GanttFeatureTask> InactiveTaskData()
        {
            return new List<GanttFeatureTask>
            {
                new GanttFeatureTask { TaskID = 1, TaskName = "Project planning", StartDate = new DateTime(2025, 4, 2), Duration = 10, Progress = 40 },
                new GanttFeatureTask { TaskID = 2, TaskName = "Requirements gathering", ParentID = 1, StartDate = new DateTime(2025, 4, 2), Duration = 3, Progress = 50, InActive = false },
                new GanttFeatureTask { TaskID = 3, TaskName = "Stakeholder interviews", ParentID = 1, StartDate = new DateTime(2025, 4, 7), Duration = 2, Progress = 30, InActive = true },
                new GanttFeatureTask { TaskID = 4, TaskName = "Plan approval", ParentID = 1, StartDate = new DateTime(2025, 4, 9), Duration = 0, Progress = 100, Milestone = true, InActive = false },
                new GanttFeatureTask { TaskID = 5, TaskName = "Design phase", StartDate = new DateTime(2025, 4, 10), Duration = 10, Progress = 20, InActive = false },
                new GanttFeatureTask { TaskID = 6, TaskName = "UI design", ParentID = 5, StartDate = new DateTime(2025, 4, 10), Duration = 5, Progress = 50, InActive = true },
                new GanttFeatureTask { TaskID = 7, TaskName = "Create wireframes", ParentID = 6, StartDate = new DateTime(2025, 4, 3), Duration = 2, Progress = 80, InActive = false },
                new GanttFeatureTask { TaskID = 8, TaskName = "Review wireframes", ParentID = 6, StartDate = new DateTime(2025, 4, 14), Duration = 2, Progress = 25, InActive = true },
                new GanttFeatureTask { TaskID = 9, TaskName = "Build prototype", ParentID = 5, StartDate = new DateTime(2025, 4, 15), Duration = 4, Progress = 10, InActive = false },
                new GanttFeatureTask { TaskID = 10, TaskName = "Development", StartDate = new DateTime(2025, 4, 20), Duration = 10, Progress = 30, InActive = true },
                new GanttFeatureTask { TaskID = 11, TaskName = "Frontend implementation", ParentID = 10, StartDate = new DateTime(2025, 4, 6), Duration = 5, Progress = 60, InActive = false },
                new GanttFeatureTask { TaskID = 12, TaskName = "Backend implementation", ParentID = 10, StartDate = new DateTime(2025, 4, 20), Duration = 5, Progress = 35, InActive = true },
                new GanttFeatureTask { TaskID = 13, TaskName = "Testing", StartDate = new DateTime(2025, 4, 1), Duration = 5, Progress = 0, InActive = false },
                new GanttFeatureTask { TaskID = 14, TaskName = "Functional testing", ParentID = 13, StartDate = new DateTime(2025, 4, 1), Duration = 3, Progress = 40, InActive = true },
                new GanttFeatureTask { TaskID = 15, TaskName = "Regression testing", ParentID = 13, StartDate = new DateTime(2025, 4, 4), Duration = 2, Progress = 90, InActive = false }
            };
        }

        public static List<GanttFeatureTask> ProgressLineData()
        {
            return new List<GanttFeatureTask>
            {
                new GanttFeatureTask { TaskID = 1, TaskName = "Satellite launch mission" },
                new GanttFeatureTask { TaskID = 2, TaskName = "Mission definition", ParentID = 1 },
                new GanttFeatureTask { TaskID = 3, TaskName = "Mission approval", ParentID = 2, StartDate = new DateTime(2026, 6, 1), Duration = 3, Progress = 100 },
                new GanttFeatureTask { TaskID = 4, TaskName = "Payload requirements", ParentID = 2, StartDate = new DateTime(2026, 6, 4), Duration = 4, Progress = 60 },
                new GanttFeatureTask { TaskID = 5, TaskName = "Mission requirements baseline", ParentID = 2, StartDate = new DateTime(2026, 6, 6), Duration = 0, Progress = 100, Milestone = true, Predecessor = "4FS" },
                new GanttFeatureTask { TaskID = 6, TaskName = "Spacecraft engineering", ParentID = 1 },
                new GanttFeatureTask { TaskID = 7, TaskName = "Payload design", ParentID = 6, StartDate = new DateTime(2026, 6, 16), Duration = 5, Progress = 95 },
                new GanttFeatureTask { TaskID = 8, TaskName = "Communication system design", ParentID = 6, StartDate = new DateTime(2026, 6, 8), Duration = 4, Progress = 88 },
                new GanttFeatureTask { TaskID = 9, TaskName = "Power system design", ParentID = 6, StartDate = new DateTime(2026, 6, 10), Duration = 4, Progress = 82 },
                new GanttFeatureTask { TaskID = 10, TaskName = "Critical design review", ParentID = 6, StartDate = new DateTime(2026, 6, 14), Duration = 0, Progress = 100, Milestone = true },
                new GanttFeatureTask { TaskID = 11, TaskName = "Satellite assembly", ParentID = 1 },
                new GanttFeatureTask { TaskID = 12, TaskName = "Bus assembly", ParentID = 11, StartDate = new DateTime(2026, 6, 16), Duration = 5, Progress = 78 },
                new GanttFeatureTask { TaskID = 13, TaskName = "Solar panel integration", ParentID = 11, StartDate = new DateTime(2026, 6, 9), Duration = 4, Progress = 72 },
                new GanttFeatureTask { TaskID = 14, TaskName = "Antenna integration", ParentID = 11, StartDate = new DateTime(2026, 6, 15), Duration = 3, Progress = 100 },
                new GanttFeatureTask { TaskID = 15, TaskName = "Payload integration", ParentID = 11, StartDate = new DateTime(2026, 6, 4), Duration = 5, Progress = 58 },
                new GanttFeatureTask { TaskID = 16, TaskName = "Verification & testing" },
                new GanttFeatureTask { TaskID = 17, TaskName = "Functional testing", ParentID = 16, StartDate = new DateTime(2026, 6, 4), Duration = 4, Progress = 64 },
                new GanttFeatureTask { TaskID = 18, TaskName = "Environmental testing", ParentID = 16, StartDate = new DateTime(2026, 6, 10), Duration = 5, Progress = 49 },
                new GanttFeatureTask { TaskID = 19, TaskName = "Vibration testing", ParentID = 16, StartDate = new DateTime(2026, 6, 22), Duration = 3, Progress = 41 },
                new GanttFeatureTask { TaskID = 20, TaskName = "Thermal vacuum testing", ParentID = 16, StartDate = new DateTime(2026, 7, 7), Duration = 4, Progress = 33 },
                new GanttFeatureTask { TaskID = 21, TaskName = "Flight readiness review", ParentID = 16, StartDate = new DateTime(2026, 7, 11), Duration = 0, Progress = 0, Milestone = true },
                new GanttFeatureTask { TaskID = 23, TaskName = "Launch operations", ParentID = 16 },
                new GanttFeatureTask { TaskID = 24, TaskName = "Launch vehicle preparation", ParentID = 23, StartDate = new DateTime(2026, 6, 3), Duration = 5, Progress = 71 },
                new GanttFeatureTask { TaskID = 25, TaskName = "Launch pad integration", ParentID = 23, StartDate = new DateTime(2026, 6, 10), Duration = 4, Progress = 57 },
                new GanttFeatureTask { TaskID = 26, TaskName = "Ground systems validation", ParentID = 23, StartDate = new DateTime(2026, 6, 16), Duration = 3, Progress = 35 },
                new GanttFeatureTask { TaskID = 27, TaskName = "Wet dress rehearsal", ParentID = 23, StartDate = new DateTime(2026, 7, 19), Duration = 2, Progress = 18 },
                new GanttFeatureTask { TaskID = 28, TaskName = "Launch readiness review", ParentID = 23, StartDate = new DateTime(2026, 7, 21), Duration = 0, Progress = 0, Milestone = true },
                new GanttFeatureTask { TaskID = 29, TaskName = "Launch day", ParentID = 23, StartDate = new DateTime(2026, 7, 25), Duration = 0, Progress = 100, Milestone = true },
                new GanttFeatureTask { TaskID = 30, TaskName = "Orbit insertion successful", ParentID = 23, StartDate = new DateTime(2026, 7, 26), Duration = 0, Progress = 0, Milestone = true }
            };
        }

        public static List<GanttFeatureTask> SCurveData()
        {
            return new List<GanttFeatureTask>
            {
                new GanttFeatureTask
                {
                    TaskID = 1, TaskName = "Office fit-out",
                    SubTasks = new List<GanttFeatureTask>
                    {
                        new GanttFeatureTask
                        {
                            TaskID = 2, TaskName = "Pre-construction",
                            SubTasks = new List<GanttFeatureTask>
                            {
                                new GanttFeatureTask { TaskID = 3, TaskName = "Site survey", StartDate = new DateTime(2026, 10, 5), Duration = 3, Progress = 40 },
                                new GanttFeatureTask { TaskID = 4, TaskName = "Utility locate", StartDate = new DateTime(2026, 10, 9), Duration = 2, Progress = 75 },
                                new GanttFeatureTask { TaskID = 5, TaskName = "Layout review", StartDate = new DateTime(2026, 10, 12), Duration = 4, Progress = 20, Predecessor = "4" },
                                new GanttFeatureTask { TaskID = 6, TaskName = "Permit approval", StartDate = new DateTime(2026, 10, 16), Duration = 0, Progress = 80 },
                                new GanttFeatureTask { TaskID = 7, TaskName = "Material submittals", StartDate = new DateTime(2026, 10, 17), Duration = 2, Progress = 100 }
                            }
                        },
                        new GanttFeatureTask
                        {
                            TaskID = 8, TaskName = "Mobilization",
                            SubTasks = new List<GanttFeatureTask>
                            {
                                new GanttFeatureTask { TaskID = 9, TaskName = "Site protection", StartDate = new DateTime(2026, 10, 12), Duration = 3, Progress = 30 },
                                new GanttFeatureTask { TaskID = 10, TaskName = "Material staging", StartDate = new DateTime(2026, 10, 20), Duration = 2, Progress = 60 },
                                new GanttFeatureTask { TaskID = 11, TaskName = "Service isolation", StartDate = new DateTime(2026, 10, 23), Duration = 2, Progress = 50 },
                                new GanttFeatureTask { TaskID = 12, TaskName = "Site office setup", StartDate = new DateTime(2026, 10, 26), Duration = 2, Progress = 10, Predecessor = "11" },
                                new GanttFeatureTask { TaskID = 13, TaskName = "Site handover", StartDate = new DateTime(2026, 11, 2), Duration = 0, Progress = 0 }
                            }
                        },
                        new GanttFeatureTask
                        {
                            TaskID = 14, TaskName = "Strip-out & framing",
                            SubTasks = new List<GanttFeatureTask>
                            {
                                new GanttFeatureTask { TaskID = 15, TaskName = "Partition removal", StartDate = new DateTime(2026, 10, 23), Duration = 3, Progress = 40 },
                                new GanttFeatureTask { TaskID = 16, TaskName = "Finish removal", StartDate = new DateTime(2026, 11, 9), Duration = 2, Progress = 10 },
                                new GanttFeatureTask { TaskID = 17, TaskName = "Room framing", StartDate = new DateTime(2026, 11, 11), Duration = 1, Progress = 25 },
                                new GanttFeatureTask { TaskID = 18, TaskName = "Door frames", StartDate = new DateTime(2026, 11, 18), Duration = 2, Progress = 30, Predecessor = "17" },
                                new GanttFeatureTask { TaskID = 19, TaskName = "Frame inspection", StartDate = new DateTime(2026, 11, 23), Duration = 0, Progress = 25, Predecessor = "18" }
                            }
                        },
                        new GanttFeatureTask
                        {
                            TaskID = 20, TaskName = "Services & finishes",
                            SubTasks = new List<GanttFeatureTask>
                            {
                                new GanttFeatureTask { TaskID = 21, TaskName = "Electrical rough-in", StartDate = new DateTime(2026, 10, 22), Duration = 3, Progress = 25 },
                                new GanttFeatureTask { TaskID = 22, TaskName = "HVAC rough-in", StartDate = new DateTime(2026, 12, 1), Duration = 2, Progress = 10, Predecessor = "21+10" },
                                new GanttFeatureTask { TaskID = 23, TaskName = "Plumbing rough-in", StartDate = new DateTime(2026, 10, 28), Duration = 1, Progress = 30 },
                                new GanttFeatureTask { TaskID = 24, TaskName = "Drywall close-up", StartDate = new DateTime(2026, 12, 10), Duration = 2, Progress = 20, Predecessor = "23+10" },
                                new GanttFeatureTask { TaskID = 25, TaskName = "Services inspection", StartDate = new DateTime(2026, 10, 20), Duration = 2, Progress = 25 }
                            }
                        },
                        new GanttFeatureTask
                        {
                            TaskID = 26, TaskName = "Handover",
                            SubTasks = new List<GanttFeatureTask>
                            {
                                new GanttFeatureTask { TaskID = 27, TaskName = "Final painting", StartDate = new DateTime(2026, 12, 18), Duration = 1, Progress = 60 },
                                new GanttFeatureTask { TaskID = 28, TaskName = "Flooring", StartDate = new DateTime(2026, 12, 24), Duration = 4, Progress = 70, Predecessor = "27" },
                                new GanttFeatureTask { TaskID = 29, TaskName = "Systems testing", StartDate = new DateTime(2026, 12, 29), Duration = 1, Progress = 30, Predecessor = "28" },
                                new GanttFeatureTask { TaskID = 30, TaskName = "Client sign-off", StartDate = new DateTime(2026, 12, 31), Duration = 0, Progress = 0, Predecessor = "29" }
                            }
                        },
                        new GanttFeatureTask { TaskID = 31, TaskName = "Requirements gathering", StartDate = new DateTime(2026, 10, 14), Duration = 2, Progress = 40 },
                        new GanttFeatureTask { TaskID = 32, TaskName = "Vendor evaluation", StartDate = new DateTime(2026, 10, 11), Duration = 1, Progress = 75 },
                        new GanttFeatureTask { TaskID = 33, TaskName = "Budget approval", StartDate = new DateTime(2026, 10, 26), Duration = 1, Progress = 20 },
                        new GanttFeatureTask { TaskID = 34, TaskName = "Contract finalization", StartDate = new DateTime(2026, 10, 20), Duration = 0, Progress = 80 },
                        new GanttFeatureTask { TaskID = 35, TaskName = "Procurement planning", StartDate = new DateTime(2026, 10, 24), Duration = 2, Progress = 100 }
                    }
                }
            };
        }

        public static List<GanttFeatureTask> DefaultAggregateData()
        {
            return new List<GanttFeatureTask>
            {
                new GanttFeatureTask { TaskID = 1, TaskName = "Site Preparation", StartDate = new DateTime(2026, 1, 1), Duration = 15, Progress = 100, Cost = 50000 },
                new GanttFeatureTask { TaskID = 2, ParentID = 1, TaskName = "Land Survey", StartDate = new DateTime(2026, 1, 1), Duration = 3, Progress = 25, Cost = 10000 },
                new GanttFeatureTask { TaskID = 3, ParentID = 1, TaskName = "Excavation", StartDate = new DateTime(2026, 1, 4), Duration = 6, Progress = 85, Cost = 25000 },
                new GanttFeatureTask { TaskID = 4, ParentID = 1, TaskName = "Site Clearing", StartDate = new DateTime(2026, 1, 10), Duration = 4, Progress = 30, Cost = 15000, Predecessor = "3FS" },
                new GanttFeatureTask { TaskID = 5, TaskName = "Foundation Works", StartDate = new DateTime(2026, 1, 16), Duration = 20, Progress = 90, Cost = 150000 },
                new GanttFeatureTask { TaskID = 6, ParentID = 5, TaskName = "Footing Construction", StartDate = new DateTime(2026, 1, 5), Duration = 7, Progress = 45, Cost = 50000 },
                new GanttFeatureTask { TaskID = 7, ParentID = 5, TaskName = "Reinforcement Installation", StartDate = new DateTime(2026, 1, 23), Duration = 5, Progress = 80, Cost = 40000, Predecessor = "6FS" },
                new GanttFeatureTask { TaskID = 8, ParentID = 5, TaskName = "Concrete Pouring", StartDate = new DateTime(2026, 1, 28), Duration = 8, Progress = 70, Cost = 60000, Predecessor = "7FS" },
                new GanttFeatureTask { TaskID = 9, TaskName = "Structural Framework", StartDate = new DateTime(2026, 2, 5), Duration = 30, Progress = 60, Cost = 280000 },
                new GanttFeatureTask { TaskID = 10, ParentID = 9, TaskName = "Ground Floor Columns", StartDate = new DateTime(2026, 1, 5), Duration = 10, Progress = 100, Cost = 70000 },
                new GanttFeatureTask { TaskID = 11, ParentID = 9, TaskName = "First Floor Slab", StartDate = new DateTime(2026, 2, 15), Duration = 10, Progress = 70, Cost = 90000, Predecessor = "10FS" },
                new GanttFeatureTask { TaskID = 12, ParentID = 9, TaskName = "Second Floor Slab", StartDate = new DateTime(2026, 2, 25), Duration = 10, Progress = 20, Cost = 120000, Predecessor = "11FS" },
                new GanttFeatureTask { TaskID = 13, TaskName = "MEP Installation", StartDate = new DateTime(2026, 3, 10), Duration = 25, Progress = 40, Cost = 180000 },
                new GanttFeatureTask { TaskID = 14, ParentID = 13, TaskName = "Electrical Works", StartDate = new DateTime(2026, 1, 16), Duration = 8, Progress = 60, Cost = 60000 },
                new GanttFeatureTask { TaskID = 15, ParentID = 13, TaskName = "Plumbing Works", StartDate = new DateTime(2026, 3, 18), Duration = 8, Progress = 40, Cost = 50000, Predecessor = "14FS" },
                new GanttFeatureTask { TaskID = 16, ParentID = 13, TaskName = "HVAC Installation", StartDate = new DateTime(2026, 3, 26), Duration = 9, Progress = 20, Cost = 70000, Predecessor = "15FS" },
                new GanttFeatureTask { TaskID = 17, TaskName = "Interior Finishing", StartDate = new DateTime(2026, 4, 5), Duration = 30, Progress = 15, Cost = 190000 },
                new GanttFeatureTask { TaskID = 18, ParentID = 17, TaskName = "Wall Finishing", StartDate = new DateTime(2026, 2, 9), Duration = 10, Progress = 20, Cost = 60000 },
                new GanttFeatureTask { TaskID = 19, ParentID = 17, TaskName = "Flooring", StartDate = new DateTime(2026, 4, 15), Duration = 10, Progress = 10, Cost = 70000, Predecessor = "18FS" },
                new GanttFeatureTask { TaskID = 20, ParentID = 17, TaskName = "Painting Works", StartDate = new DateTime(2026, 4, 25), Duration = 10, Progress = 0, Cost = 60000, Predecessor = "19FS" }
            };
        }

        public static List<GanttFeatureTask> CustomAggregateData()
        {
            return new List<GanttFeatureTask>
            {
                new GanttFeatureTask { TaskID = 1, TaskName = "Land Acquisition & Approvals", StartDate = new DateTime(2026, 1, 1), EndDate = new DateTime(2026, 1, 15), Duration = 11, Progress = 100, PlannedBudget = 1500000, ActualCost = 1400000 },
                new GanttFeatureTask { TaskID = 2, ParentID = 1, TaskName = "Site Survey", StartDate = new DateTime(2026, 1, 1), EndDate = new DateTime(2026, 1, 3), Duration = 3, Progress = 58, PlannedBudget = 250000, ActualCost = 220000 },
                new GanttFeatureTask { TaskID = 3, ParentID = 1, TaskName = "Environmental Clearance", StartDate = new DateTime(2026, 1, 6), EndDate = new DateTime(2026, 1, 10), Duration = 5, Progress = 26, PlannedBudget = 500000, ActualCost = 480000, Predecessor = "2FS" },
                new GanttFeatureTask { TaskID = 4, ParentID = 1, TaskName = "Land Registration", StartDate = new DateTime(2026, 1, 13), EndDate = new DateTime(2026, 1, 15), Duration = 3, Progress = 70, PlannedBudget = 750000, ActualCost = 700000, Predecessor = "3FS" },
                new GanttFeatureTask { TaskID = 5, TaskName = "Factory Infrastructure Development", StartDate = new DateTime(2026, 1, 16), EndDate = new DateTime(2026, 2, 17), Duration = 23, Progress = 60, PlannedBudget = 4000000, ActualCost = 3500000 },
                new GanttFeatureTask { TaskID = 6, ParentID = 5, TaskName = "Site Preparation", StartDate = new DateTime(2026, 1, 5), EndDate = new DateTime(2026, 1, 20), Duration = 5, Progress = 30, PlannedBudget = 500000, ActualCost = 450000 },
                new GanttFeatureTask { TaskID = 7, ParentID = 5, TaskName = "Foundation Construction", StartDate = new DateTime(2026, 1, 21), EndDate = new DateTime(2026, 1, 27), Duration = 5, Progress = 90, PlannedBudget = 950000, ActualCost = 820000, Predecessor = "6FS" },
                new GanttFeatureTask { TaskID = 8, ParentID = 5, TaskName = "Structural Framework", StartDate = new DateTime(2026, 1, 28), EndDate = new DateTime(2026, 2, 3), Duration = 5, Progress = 75, PlannedBudget = 1200000, ActualCost = 1100000, Predecessor = "7FS" },
                new GanttFeatureTask { TaskID = 9, ParentID = 5, TaskName = "Roofing Installation", StartDate = new DateTime(2026, 2, 4), EndDate = new DateTime(2026, 2, 10), Duration = 5, Progress = 60, PlannedBudget = 650000, ActualCost = 580000, Predecessor = "8FS" },
                new GanttFeatureTask { TaskID = 10, ParentID = 5, TaskName = "Interior Utilities Setup", StartDate = new DateTime(2026, 2, 11), EndDate = new DateTime(2026, 2, 17), Duration = 5, Progress = 35, PlannedBudget = 700000, ActualCost = 550000, Predecessor = "9FS" },
                new GanttFeatureTask { TaskID = 11, TaskName = "Battery Production Facility", StartDate = new DateTime(2026, 2, 18), EndDate = new DateTime(2026, 3, 11), Duration = 16, Progress = 60, PlannedBudget = 2500000, ActualCost = 2100000 },
                new GanttFeatureTask { TaskID = 12, ParentID = 11, TaskName = "Cell Manufacturing Area", StartDate = new DateTime(2026, 1, 9), EndDate = new DateTime(2026, 1, 11), Duration = 3, Progress = 100, PlannedBudget = 700000, ActualCost = 650000 },
                new GanttFeatureTask { TaskID = 13, ParentID = 11, TaskName = "Battery Pack Assembly Line", StartDate = new DateTime(2026, 2, 23), EndDate = new DateTime(2026, 2, 27), Duration = 5, Progress = 80, PlannedBudget = 800000, ActualCost = 700000, Predecessor = "12FS" },
                new GanttFeatureTask { TaskID = 14, ParentID = 11, TaskName = "Thermal Testing Lab", StartDate = new DateTime(2026, 2, 28), EndDate = new DateTime(2026, 3, 4), Duration = 3, Progress = 40, PlannedBudget = 500000, ActualCost = 380000, Predecessor = "13FS" },
                new GanttFeatureTask { TaskID = 15, ParentID = 11, TaskName = "Quality Validation Center", StartDate = new DateTime(2026, 3, 5), EndDate = new DateTime(2026, 3, 11), Duration = 5, Progress = 20, PlannedBudget = 500000, ActualCost = 370000, Predecessor = "14FS" },
                new GanttFeatureTask { TaskID = 16, TaskName = "Vehicle Assembly Line Setup", StartDate = new DateTime(2026, 3, 12), EndDate = new DateTime(2026, 4, 1), Duration = 15, Progress = 45, PlannedBudget = 2800000, ActualCost = 2300000 },
                new GanttFeatureTask { TaskID = 17, ParentID = 16, TaskName = "Equipment Procurement", StartDate = new DateTime(2026, 1, 19), EndDate = new DateTime(2026, 1, 21), Duration = 3, Progress = 100, PlannedBudget = 750000, ActualCost = 700000 },
                new GanttFeatureTask { TaskID = 18, ParentID = 16, TaskName = "Robotic Arm Installation", StartDate = new DateTime(2026, 3, 17), EndDate = new DateTime(2026, 3, 21), Duration = 5, Progress = 70, PlannedBudget = 650000, ActualCost = 550000, Predecessor = "17FS" },
                new GanttFeatureTask { TaskID = 19, ParentID = 16, TaskName = "Conveyor System Integration", StartDate = new DateTime(2026, 3, 22), EndDate = new DateTime(2026, 3, 26), Duration = 5, Progress = 50, PlannedBudget = 500000, ActualCost = 420000, Predecessor = "18FS" },
                new GanttFeatureTask { TaskID = 20, ParentID = 16, TaskName = "Paint Shop Setup", StartDate = new DateTime(2026, 3, 27), EndDate = new DateTime(2026, 3, 29), Duration = 3, Progress = 20, PlannedBudget = 450000, ActualCost = 300000, Predecessor = "19FS" },
                new GanttFeatureTask { TaskID = 21, ParentID = 16, TaskName = "Calibration & Dry Run", StartDate = new DateTime(2026, 3, 30), EndDate = new DateTime(2026, 4, 1), Duration = 3, Progress = 10, PlannedBudget = 450000, ActualCost = 330000, Predecessor = "20FS" },
                new GanttFeatureTask { TaskID = 22, TaskName = "Workforce Onboarding", StartDate = new DateTime(2026, 4, 2), EndDate = new DateTime(2026, 4, 22), Duration = 15, Progress = 60, PlannedBudget = 700000, ActualCost = 600000 },
                new GanttFeatureTask { TaskID = 23, ParentID = 22, TaskName = "Recruitment & Technical Training", StartDate = new DateTime(2026, 1, 28), EndDate = new DateTime(2026, 2, 5), Duration = 7, Progress = 70, PlannedBudget = 400000, ActualCost = 340000 },
                new GanttFeatureTask { TaskID = 24, ParentID = 22, TaskName = "Production Line Certification", StartDate = new DateTime(2026, 4, 13), EndDate = new DateTime(2026, 4, 22), Duration = 8, Progress = 50, PlannedBudget = 300000, ActualCost = 260000, Predecessor = "23FS" }
            };
        }

        public static object[] BaselineMenuItems()
        {
            return new object[]
            {
                new { text = "Set baseline 1", id = "set-baseline-1" },
                new { text = "Set baseline 2", id = "set-baseline-2" },
                new { text = "Set baseline 3", id = "set-baseline-3" }
            };
        }

        public static object[] BaselineOptions()
        {
            return new object[]
            {
                new { text = "Show baseline 1", value = "1" },
                new { text = "Show baseline 2", value = "2" },
                new { text = "Show baseline 3", value = "3" }
            };
        }

        public static List<GanttFeatureTask> MultipleBaselineData()
        {
            return new List<GanttFeatureTask>
            {
                new GanttFeatureTask
                {
                    TaskID = 1, TaskName = "Global product launch campaign", StartDate = new DateTime(2026, 3, 2), Duration = 24, Progress = 58,
                    SubTasks = new List<GanttFeatureTask>
                    {
                        new GanttFeatureTask { TaskID = 2, TaskName = "Market research", StartDate = new DateTime(2026, 3, 2), Duration = 3, Progress = 70, BaselineStartDate1 = new DateTime(2026, 3, 2), BaselineEndDate1 = new DateTime(2026, 3, 4), BaselineStartDate2 = new DateTime(2026, 3, 3), BaselineEndDate2 = new DateTime(2026, 3, 5), BaselineStartDate3 = new DateTime(2026, 3, 4), BaselineEndDate3 = new DateTime(2026, 3, 6) },
                        new GanttFeatureTask { TaskID = 3, TaskName = "Audience segmentation", StartDate = new DateTime(2026, 3, 5), Duration = 2, Progress = 50, BaselineStartDate1 = new DateTime(2026, 3, 4), BaselineEndDate1 = new DateTime(2026, 3, 5), BaselineStartDate2 = new DateTime(2026, 3, 5), BaselineEndDate2 = new DateTime(2026, 3, 6), BaselineStartDate3 = new DateTime(2026, 3, 6), BaselineEndDate3 = new DateTime(2026, 3, 7) },
                        new GanttFeatureTask { TaskID = 4, TaskName = "Campaign strategy", StartDate = new DateTime(2026, 3, 9), Duration = 0, Progress = 95, Milestone = true, BaselineStartDate1 = new DateTime(2026, 3, 9), BaselineEndDate1 = new DateTime(2026, 3, 8), BaselineDuration1 = 0, BaselineStartDate2 = new DateTime(2026, 3, 9), BaselineEndDate2 = new DateTime(2026, 3, 10), BaselineDuration2 = 0, BaselineStartDate3 = new DateTime(2026, 3, 9), BaselineEndDate3 = new DateTime(2026, 3, 11), BaselineDuration3 = 0 },
                        new GanttFeatureTask { TaskID = 5, TaskName = "Creative preparation", StartDate = new DateTime(2026, 3, 12), Duration = 4, Progress = 85, BaselineStartDate1 = new DateTime(2026, 3, 9), BaselineEndDate1 = new DateTime(2026, 3, 12), BaselineStartDate2 = new DateTime(2026, 3, 11), BaselineEndDate2 = new DateTime(2026, 3, 14), BaselineStartDate3 = new DateTime(2026, 3, 12), BaselineEndDate3 = new DateTime(2026, 3, 15) },
                        new GanttFeatureTask { TaskID = 6, TaskName = "Content production", StartDate = new DateTime(2026, 3, 17), Duration = 4, Progress = 72, BaselineStartDate1 = new DateTime(2026, 3, 13), BaselineEndDate1 = new DateTime(2026, 3, 16), BaselineStartDate2 = new DateTime(2026, 3, 16), BaselineEndDate2 = new DateTime(2026, 3, 19), BaselineStartDate3 = new DateTime(2026, 3, 17), BaselineEndDate3 = new DateTime(2026, 3, 20) },
                        new GanttFeatureTask { TaskID = 7, TaskName = "Brand approval", StartDate = new DateTime(2026, 3, 21), Duration = 0, Progress = 100, Milestone = true, BaselineStartDate1 = new DateTime(2026, 3, 17), BaselineEndDate1 = new DateTime(2026, 3, 17), BaselineStartDate2 = new DateTime(2026, 3, 19), BaselineEndDate2 = new DateTime(2026, 3, 19), BaselineStartDate3 = new DateTime(2026, 3, 21), BaselineEndDate3 = new DateTime(2026, 3, 21) }
                    }
                },
                new GanttFeatureTask
                {
                    TaskID = 8, TaskName = "Digital marketing preparation", StartDate = new DateTime(2026, 3, 22), Duration = 10, Progress = 60,
                    SubTasks = new List<GanttFeatureTask>
                    {
                        new GanttFeatureTask { TaskID = 9, TaskName = "Website updates", StartDate = new DateTime(2026, 3, 5), Duration = 3, Progress = 65, BaselineStartDate1 = new DateTime(2026, 3, 4), BaselineEndDate1 = new DateTime(2026, 3, 7), BaselineStartDate2 = new DateTime(2026, 3, 6), BaselineEndDate2 = new DateTime(2026, 3, 9), BaselineStartDate3 = new DateTime(2026, 3, 5), BaselineEndDate3 = new DateTime(2026, 3, 11) },
                        new GanttFeatureTask { TaskID = 10, TaskName = "Digital advertising setup", StartDate = new DateTime(2026, 3, 20), Duration = 3, Progress = 60, BaselineStartDate1 = new DateTime(2026, 3, 18), BaselineEndDate1 = new DateTime(2026, 3, 20), BaselineStartDate2 = new DateTime(2026, 3, 19), BaselineEndDate2 = new DateTime(2026, 3, 21), BaselineStartDate3 = new DateTime(2026, 3, 20), BaselineEndDate3 = new DateTime(2026, 3, 22) },
                        new GanttFeatureTask { TaskID = 11, TaskName = "Influencer coordination", StartDate = new DateTime(2026, 3, 21), Duration = 2, Progress = 55, BaselineStartDate1 = new DateTime(2026, 3, 19), BaselineEndDate1 = new DateTime(2026, 3, 20), BaselineStartDate2 = new DateTime(2026, 3, 20), BaselineEndDate2 = new DateTime(2026, 3, 21), BaselineStartDate3 = new DateTime(2026, 3, 21), BaselineEndDate3 = new DateTime(2026, 3, 22) },
                        new GanttFeatureTask { TaskID = 12, TaskName = "Media partner coordination", StartDate = new DateTime(2026, 3, 22), Duration = 2, Progress = 50, BaselineStartDate1 = new DateTime(2026, 3, 20), BaselineEndDate1 = new DateTime(2026, 3, 21), BaselineStartDate2 = new DateTime(2026, 3, 21), BaselineEndDate2 = new DateTime(2026, 3, 22), BaselineStartDate3 = new DateTime(2026, 3, 22), BaselineEndDate3 = new DateTime(2026, 3, 23) },
                        new GanttFeatureTask { TaskID = 13, TaskName = "PR announcement planning", StartDate = new DateTime(2026, 3, 23), Duration = 2, Progress = 45, BaselineStartDate1 = new DateTime(2026, 3, 21), BaselineEndDate1 = new DateTime(2026, 3, 22), BaselineStartDate2 = new DateTime(2026, 3, 22), BaselineEndDate2 = new DateTime(2026, 3, 23), BaselineStartDate3 = new DateTime(2026, 3, 23), BaselineEndDate3 = new DateTime(2026, 3, 24) }
                    }
                },
                new GanttFeatureTask
                {
                    TaskID = 14, TaskName = "Regional rollout", StartDate = new DateTime(2026, 3, 10), Duration = 12, Progress = 77,
                    SubTasks = new List<GanttFeatureTask>
                    {
                        new GanttFeatureTask { TaskID = 15, TaskName = "North America campaign", StartDate = new DateTime(2026, 3, 10), Duration = 3, Progress = 90, BaselineStartDate1 = new DateTime(2026, 3, 8), BaselineEndDate1 = new DateTime(2026, 3, 10), BaselineStartDate2 = new DateTime(2026, 3, 9), BaselineEndDate2 = new DateTime(2026, 3, 11), BaselineStartDate3 = new DateTime(2026, 3, 10), BaselineEndDate3 = new DateTime(2026, 3, 12) },
                        new GanttFeatureTask { TaskID = 16, TaskName = "Europe campaign", StartDate = new DateTime(2026, 3, 15), Duration = 3, Progress = 78, BaselineStartDate1 = new DateTime(2026, 3, 12), BaselineEndDate1 = new DateTime(2026, 3, 14), BaselineStartDate2 = new DateTime(2026, 3, 14), BaselineEndDate2 = new DateTime(2026, 3, 16), BaselineStartDate3 = new DateTime(2026, 3, 15), BaselineEndDate3 = new DateTime(2026, 3, 17) },
                        new GanttFeatureTask { TaskID = 17, TaskName = "Regional campaign sign-off", StartDate = new DateTime(2026, 3, 18), Duration = 0, Progress = 100, Milestone = true, BaselineStartDate1 = new DateTime(2026, 3, 15), BaselineEndDate1 = new DateTime(2026, 3, 15), BaselineStartDate2 = new DateTime(2026, 3, 17), BaselineEndDate2 = new DateTime(2026, 3, 17), BaselineStartDate3 = new DateTime(2026, 3, 18), BaselineEndDate3 = new DateTime(2026, 3, 18) },
                        new GanttFeatureTask { TaskID = 18, TaskName = "Asia campaign", StartDate = new DateTime(2026, 3, 19), Duration = 3, Progress = 63, BaselineStartDate1 = new DateTime(2026, 3, 16), BaselineEndDate1 = new DateTime(2026, 3, 18), BaselineStartDate2 = new DateTime(2026, 3, 18), BaselineEndDate2 = new DateTime(2026, 3, 20), BaselineStartDate3 = new DateTime(2026, 3, 19), BaselineEndDate3 = new DateTime(2026, 3, 21) }
                    }
                },
                new GanttFeatureTask
                {
                    TaskID = 19, TaskName = "Launch activities", StartDate = new DateTime(2026, 3, 21), Duration = 5, Progress = 30,
                    SubTasks = new List<GanttFeatureTask>
                    {
                        new GanttFeatureTask { TaskID = 20, TaskName = "Launch readiness review", StartDate = new DateTime(2026, 3, 21), Duration = 2, Progress = 40, BaselineStartDate1 = new DateTime(2026, 3, 19), BaselineEndDate1 = new DateTime(2026, 3, 20), BaselineStartDate2 = new DateTime(2026, 3, 20), BaselineEndDate2 = new DateTime(2026, 3, 21), BaselineStartDate3 = new DateTime(2026, 3, 21), BaselineEndDate3 = new DateTime(2026, 3, 22) },
                        new GanttFeatureTask { TaskID = 21, TaskName = "Sales enablement", StartDate = new DateTime(2026, 3, 4), Duration = 2, Progress = 32, BaselineStartDate1 = new DateTime(2026, 3, 6), BaselineEndDate1 = new DateTime(2026, 3, 7), BaselineStartDate2 = new DateTime(2026, 3, 5), BaselineEndDate2 = new DateTime(2026, 3, 7), BaselineStartDate3 = new DateTime(2026, 3, 7), BaselineEndDate3 = new DateTime(2026, 3, 11) },
                        new GanttFeatureTask { TaskID = 22, TaskName = "Launch monitoring", StartDate = new DateTime(2026, 3, 24), Duration = 2, Progress = 15, BaselineStartDate1 = new DateTime(2026, 3, 22), BaselineEndDate1 = new DateTime(2026, 3, 23), BaselineStartDate2 = new DateTime(2026, 3, 23), BaselineEndDate2 = new DateTime(2026, 3, 24), BaselineStartDate3 = new DateTime(2026, 3, 24), BaselineEndDate3 = new DateTime(2026, 3, 25) },
                        new GanttFeatureTask { TaskID = 23, TaskName = "Performance reporting", StartDate = new DateTime(2026, 3, 25), Duration = 0, Milestone = true, Progress = 0, BaselineStartDate1 = new DateTime(2026, 3, 23), BaselineEndDate1 = new DateTime(2026, 3, 23), BaselineStartDate2 = new DateTime(2026, 3, 24), BaselineEndDate2 = new DateTime(2026, 3, 24), BaselineStartDate3 = new DateTime(2026, 3, 25), BaselineEndDate3 = new DateTime(2026, 3, 25) }
                    }
                }
            };
        }

    }
}