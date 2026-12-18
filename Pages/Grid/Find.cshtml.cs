using Microsoft.AspNetCore.Mvc.RazorPages;
using EJ2CoreSampleBrowser.Models;

namespace EJ2CoreSampleBrowser.Pages.Grid;

public class FindModel : PageModel
{
    public List<ProjectData> DataSource { get; set; }

    public void OnGet()
    {
        DataSource = ProjectData.GetAllRecords().ToList();
    }
}
