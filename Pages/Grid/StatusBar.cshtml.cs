using Microsoft.AspNetCore.Mvc.RazorPages;
using EJ2CoreSampleBrowser.Models;

namespace EJ2CoreSampleBrowser.Pages.Grid;

public class StatusBarModel : PageModel
{
    public List<LandBookingData> datasource { get; set; }

    public List<object> statusBarItems { get; set; }
    public List<object> filterColumns { get; set; }

    public void OnGet()
    {
        datasource = LandBookingData.GetAllBookings();
        statusBarItems = new List<object>
        {
            new { key = "totalRows", type = "TotalRowCount" },
            new { key = "filteredRows", type = "FilteredRowCount", position = "Right" },
            new { key = "selectedCount", type = "SelectedRowCount", position = "Right" }
        };
        filterColumns = new List<object>
        {
            new { field = "PaymentStatus", @operator = "equal", value = "Paid" }
        };
    }
}
