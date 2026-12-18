using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EJ2CoreSampleBrowser.Pages.Chart
{
    public class WebGLRenderingModel : PageModel
    {
        public string[] PointCounts { get; } = new string[] { "100K", "500K", "1M", "5M" };

        public string[] SeriesTypes { get; } = new string[] { "Scatter", "Line", "Area" };

        public string[] SeriesCounts { get; } = new string[] { "1", "2", "3", "5" };

        public void OnGet()
        {
        }
    }
}
