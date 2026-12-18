using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;

namespace EJ2CoreSampleBrowser.Pages.Chart
{
    public class EmptyPointModel : PageModel
    {
        public List<MedalRecord> Records { get; set; }
        public string[] SeriesTypes { get; set; }
        public string[] YModes { get; set; }
        public string[] XModes { get; set; }
        public string DefaultXValueText { get; set; }

        public void OnGet()
        {
            // A null Country is a missing X value and a null Medals is a missing Y value.
            Records = new List<MedalRecord>
            {
                new MedalRecord { Country = "United States", Medals = 113 },
                new MedalRecord { Country = "China", Medals = 89 },
                new MedalRecord { Country = "Japan", Medals = 58 },
                new MedalRecord { Country = null, Medals = 64 },
                new MedalRecord { Country = "ROC", Medals = 71 },
                new MedalRecord { Country = "Australia", Medals = 46 },
                new MedalRecord { Country = "Netherlands", Medals = null },
                new MedalRecord { Country = "France", Medals = 33 },
                new MedalRecord { Country = "Germany", Medals = 37 },
                new MedalRecord { Country = "Italy", Medals = 40 }
            };
            SeriesTypes = new string[] { "Column", "Bar", "Area", "Line", "Spline" };
            YModes = new string[] { "Gap", "Drop", "Average", "Zero" };
            XModes = new string[] { "Gap", "Drop", "Show" };
            DefaultXValueText = "Unknown country";
        }
    }

    public class MedalRecord
    {
        public string Country { get; set; }
        public double? Medals { get; set; }
    }
}
