using Microsoft.AspNetCore.Mvc.RazorPages;
using EJ2CoreSampleBrowser.Models;

namespace EJ2CoreSampleBrowser.Pages.Grid;

public class SearchModel : PageModel
{
    public List<Category> DataSource { get; set; } = new();
    public List<SearchModeItem> SearchModes { get; set; } = new();

    public void OnGet()
    {
        DataSource = Category.GetAllRecords().ToList();
        SearchModes = new()
        {
            new() { Id = "Default", Type = "Default" },
            new() { Id = "Immediate", Type = "Immediate" }
        };
    }
}

public class SearchModeItem
{
    public string Id { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
}