using Microsoft.AspNetCore.Mvc.RazorPages;
using EJ2CoreSampleBrowser.Models;

namespace EJ2CoreSampleBrowser.Pages.Grid;

public class StatusBarCustomModel : PageModel
{
    public List<MarketStockData> DataSource { get; private set; } = new();

    public void OnGet()
    {
        DataSource = MarketStockData.GetAllRecords();
    }
}
