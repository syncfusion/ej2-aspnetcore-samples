using Microsoft.AspNetCore.Mvc.RazorPages;
using EJ2CoreSampleBrowser.Models;

namespace EJ2CoreSampleBrowser.Pages.Grid;

public class SidebarToolpanelModel : PageModel
{
    public List<SalesOrderRecord> datasource { get; set; }

    public void OnGet()
    {
        datasource = SalesOrderRecord.GetAllRecords();
    }
}
