using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EJ2CoreSampleBrowser.Pages.Chart
{
    public class AxisBreakModel : PageModel
    {
        public List<ElectricityData>? ChartPoints { get; set; }

        public void OnGet()
        {
            ChartPoints = new List<ElectricityData>
            {
                new ElectricityData { Country = "China", Generation = 10583.36 },
                new ElectricityData { Country = "United States", Generation = 4519.79 },
                new ElectricityData { Country = "India", Generation = 2081.60 },
                new ElectricityData { Country = "Russia", Generation = 1192.79 },
                new ElectricityData { Country = "Japan", Generation = 1029.86 },
                new ElectricityData { Country = "Brazil", Generation = 750.53 },
                new ElectricityData { Country = "Canada", Generation = 652.44 },
                new ElectricityData { Country = "South Korea", Generation = 624.66 },
                new ElectricityData { Country = "France", Generation = 569.98 },
                new ElectricityData { Country = "Germany", Generation = 500.47 }
            };
        }
    }

    public class ElectricityData
    {
        public string Country { get; set; } = string.Empty;

        public double Generation { get; set; }
    }
}
