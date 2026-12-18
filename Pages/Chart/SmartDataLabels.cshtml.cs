using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EJ2CoreSampleBrowser.Pages.Chart
{
    public class SmartDataLabelsModel : PageModel
    {
        public List<SolarShareData>? ChartPoints { get; set; }

        public string[] OverlapActions { get; } = new string[] { "Hide", "None" };

        public string[] PointerShapes { get; } = new string[] { "Arrow", "None" };

        public void OnGet()
        {
            ChartPoints = new List<SolarShareData>
            {
                new SolarShareData { Year = "2015", China = 0.7, India = 0.5, Japan = 3.4, Brazil = 0.0, UnitedKingdom = 2.2 },
                new SolarShareData { Year = "2016", China = 1.1, India = 0.9, Japan = 4.1, Brazil = 0.0, UnitedKingdom = 3.1 },
                new SolarShareData { Year = "2017", China = 1.8, India = 1.5, Japan = 5.0, Brazil = 0.1, UnitedKingdom = 3.4 },
                new SolarShareData { Year = "2018", China = 2.5, India = 2.4, Japan = 5.7, Brazil = 0.6, UnitedKingdom = 3.8 },
                new SolarShareData { Year = "2019", China = 3.0, India = 2.3, Japan = 6.4, Brazil = 1.1, UnitedKingdom = 3.8 },
                new SolarShareData { Year = "2020", China = 3.4, India = 3.4, Japan = 7.5, Brazil = 1.7, UnitedKingdom = 4.0 },
                new SolarShareData { Year = "2021", China = 3.8, India = 3.9, Japan = 8.1, Brazil = 2.6, UnitedKingdom = 3.9 },
                new SolarShareData { Year = "2022", China = 4.8, India = 5.3, Japan = 8.8, Brazil = 4.4, UnitedKingdom = 4.1 },
                new SolarShareData { Year = "2023", China = 6.2, India = 6.0, Japan = 9.6, Brazil = 7.2, UnitedKingdom = 4.7 },
                new SolarShareData { Year = "2024", China = 8.3, India = 7.0, Japan = 9.5, Brazil = 9.6, UnitedKingdom = 5.2 },
                new SolarShareData { Year = "2025", China = 11.1, India = 9.4, Japan = 9.8, Brazil = 11.8, UnitedKingdom = 6.6 }
            };
        }
    }

    public class SolarShareData
    {
        public string Year { get; set; } = string.Empty;

        public double China { get; set; }

        public double India { get; set; }

        public double Japan { get; set; }

        public double Brazil { get; set; }

        public double UnitedKingdom { get; set; }
    }
}
