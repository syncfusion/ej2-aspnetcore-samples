using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EJ2CoreSampleBrowser.Pages.Chart
{
    public class DecimalIntervalsModel : PageModel
    {
        public List<MedalDataPoint> MedalData { get; set; } = new();

        public void OnGet()
        {
            MedalData = new List<MedalDataPoint>
            {
                new MedalDataPoint
                {
                    Country = "Australia",
                    Gold = 3,
                    Silver = 2,
                    Bronze = 1
                },
                new MedalDataPoint
                {
                    Country = "Great Britain",
                    Gold = 3,
                    Silver = 1,
                    Bronze = 1
                },
                new MedalDataPoint
                {
                    Country = "Czechia",
                    Gold = 2,
                    Silver = 2,
                    Bronze = 1
                },
                new MedalDataPoint
                {
                    Country = "Slovenia",
                    Gold = 2,
                    Silver = 1,
                    Bronze = 1
                }
            };
        }
    }

    public class MedalDataPoint
    {
        public string Country { get; set; } = string.Empty;

        public double Gold { get; set; }

        public double Silver { get; set; }

        public double Bronze { get; set; }
    }
}