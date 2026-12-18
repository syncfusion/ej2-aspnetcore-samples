using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EJ2CoreSampleBrowser.Pages.ListBox;

public class VirtualizationModel : PageModel
{
    public List<string> Data { get; private set; } = new();

    public void OnGet()
    {
        Data = Enumerable.Range(1, 1000)
            .Select(index => $"Item {index}")
            .ToList();
    }
}
