using Microsoft.AspNetCore.Mvc.RazorPages;
using EJ2CoreSampleBrowser.Models;

namespace EJ2CoreSampleBrowser.Pages.Grid;

public class FlashCellLiveModel : PageModel
{
    public List<SensorReading> datasource { get; set; }

    public void OnGet()
    {
        datasource = SensorReading.GetAllReadings();
    }
}
