using EJ2CoreSampleBrowser.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EJ2CoreSampleBrowser.Pages.Grid;

public class QueryFilterModel : PageModel
{
    public List<OrderQueryFilterData> DataSource { get; private set; } = new();

    public void OnGet()
    {
        DataSource = OrderQueryFilterData.GetAllRecords();
    }
}
