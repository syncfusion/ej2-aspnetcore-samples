using Microsoft.AspNetCore.Mvc.RazorPages;
using Syncfusion.EJ2.Ribbon;
using Syncfusion.EJ2.Navigations;
namespace EJ2CoreSampleBrowser.Pages.Ribbon;

public class OverflowPriorityModel : PageModel
{
    public List<MenuItem> pasteOptions { get; set; }
    public List<MenuItem> findOptions { get; set; }
    public List<MenuItem> editingFindOptions { get; set; }
    public List<MenuItem> selectOptions { get; set; }
    public List<MenuItem> dictateOptions { get; set; }
    public List<MenuItem> tableOptions { get; set; }
    public List<MenuItem> tableItems { get; set; }
    public List<MenuItem> borderItems { get; set; }
    public List<MenuItem> mergeItems { get; set; }
    public List<MenuItem> shapeOptions { get; set; }
    public List<MenuItem> headerOptions { get; set; }
    public List<MenuItem> footerOptions { get; set; }
    public List<MenuItem> pageOptions { get; set; }
    public List<MenuItem> linkOptions { get; set; }
    public List<MenuItem> fileOptions { get; set; }
    public string[] pictureOptions { get; set; }
    public List<string> fontSize { get; set; }
    public List<string> fontStyle { get; set; }
    public List<RibbonGroupButtonItem> groupButtonSingle { get; set; }
    public List<MenuItem> changeCaseOptions { get; set; }
    public List<MenuItem> bulletOptions { get; set; }
    public List<MenuItem> numberingOptions { get; set; }
    public List<MenuItem> specialIndentOptions { get; set; }
    public List<MenuItem> borderOptions { get; set; }
    public List<MenuItem> lineSpacingOptions { get; set; }
    public List<MenuItem> undoOptions { get; set; }
    public List<object> styleGalleryItems { get; set; }
    
    public void OnGet()
    {
    pasteOptions = new List<MenuItem>() { new MenuItem { Text = "Keep Source Format" }, new MenuItem { Text = "Merge Format" }, new MenuItem { Text = "Keep Text Only" } };
    findOptions = new List<MenuItem>() { new MenuItem { Text = "Find", IconCss = "e-icons e-search" }, new MenuItem { Text = "Advanced Find", IconCss = "e-icons e-search" }, new MenuItem { Text = "Go to", IconCss = "e-icons e-arrow-right" } };
    editingFindOptions = new List<MenuItem>() { new MenuItem { Text = "Find", IconCss = "e-icons e-search" }, new MenuItem { Text = "Replace", IconCss = "e-icons e-replace" }, new MenuItem { Text = "Select", IconCss = "e-icons e-mouse-pointer" } };
    selectOptions = new List<MenuItem>() { new MenuItem { Text = "Select All" }, new MenuItem { Text = "Select Objects" } };
    dictateOptions = new List<MenuItem>() { new MenuItem { Text = "Chinese" }, new MenuItem { Text = "English" }, new MenuItem { Text = "German" }, new MenuItem { Text = "French" } };
    tableOptions = new List<MenuItem>() { new MenuItem { Text = "Insert Table" }, new MenuItem { Text = "Draw Table" }, new MenuItem { Text = "Convert Table" }, new MenuItem { Text = "Excel SpreadSheet" } };
    shapeOptions = new List<MenuItem>() { new MenuItem { Text = "Lines" }, new MenuItem { Text = "Rectangles" }, new MenuItem { Text = "Basic Arrows" }, new MenuItem { Text = "Basic Shapes" }, new MenuItem { Text = "FlowChart" } };
    headerOptions = new List<MenuItem>() { new MenuItem { Text = "Insert Header" }, new MenuItem { Text = "Edit Header" }, new MenuItem { Text = "Remove Header" } };
    footerOptions = new List<MenuItem>() { new MenuItem { Text = "Insert Footer" }, new MenuItem { Text = "Edit Footer" }, new MenuItem { Text = "Remove Footer" } };
    pageOptions = new List<MenuItem>() { new MenuItem { Text = "Insert Top of page" }, new MenuItem { Text = "Insert Bottom of page" }, new MenuItem { Text = "Format Page Number" }, new MenuItem { Text = "Remove Page Number" } };
    linkOptions = new List<MenuItem>() { new MenuItem { Text = "Insert Link", IconCss = "e-icons e-link" }, new MenuItem { Text = "Recent Links", IconCss = "e-icons e-clock" }, new MenuItem { Text = "Bookmarks", IconCss = "e-icons e-bookmark" } };
    pictureOptions = new string[] { "This Device", "Stock Images", "Online Images" };

    fontSize = new List<string>() { "8", "9", "10", "11", "12", "14", "16", "18", "20", "22", "24", "26", "28", "36", "48", "72", "96" };
    fontStyle = new List<string>() { "Algerian", "Arial", "Calibri", "Cambria", "Cambria Math", "Courier New", "Candara", "Georgia", "Impact", "Segoe Print", "Segoe Script", "Segoe UI", "Symbol", "Times New Roman", "Verdana", "Windings" };
    undoOptions = new List<MenuItem>() { new MenuItem { Text = "Undo", IconCss = "e-icons e-undo" }, new MenuItem { Text = "Redo", IconCss = "e-icons e-redo" } };
    changeCaseOptions = new List<MenuItem>() { new MenuItem { Text = "Sentence case" }, new MenuItem { Text = "lowercase" }, new MenuItem { Text = "UPPERCASE" }, new MenuItem { Text = "Capitalize Each Word" }, new MenuItem { Text = "tOGGLE cASE" } };
    bulletOptions = new List<MenuItem>() { new MenuItem { Text = "Bullets" }, new MenuItem { Text = "Change List Level" }, new MenuItem { Text = "None" } };
    numberingOptions = new List<MenuItem>() { new MenuItem { Text = "Numbering" }, new MenuItem { Text = "Change List Level" }, new MenuItem { Text = "None" } };
    specialIndentOptions = new List<MenuItem>() { new MenuItem { Text = "None" }, new MenuItem { Text = "First Line" }, new MenuItem { Text = "Hanging" } };
    borderOptions = new List<MenuItem>() { new MenuItem { Text = "Bottom Border" }, new MenuItem { Text = "Top Border" }, new MenuItem { Text = "Left Border" }, new MenuItem { Text = "Right Border" }, new MenuItem { Text = "No Border" }, new MenuItem { Text = "All Borders" } };
    lineSpacingOptions = new List<MenuItem>() { new MenuItem { Text = "1.0" }, new MenuItem { Text = "1.15" }, new MenuItem { Text = "1.5" }, new MenuItem { Text = "2.0" }, new MenuItem { Text = "2.5" }, new MenuItem { Text = "3.0" } };
    styleGalleryItems = new List<object>() {
        new { content = "Normal" }, new { content = "No Spacing" }, new { content = "Heading 1" },
        new { content = "Heading 2" }, new { content = "Heading 3" }, new { content = "Title" },
        new { content = "Subtitle" }, new { content = "Quote" }
    };

    fileOptions = new List<MenuItem>() {
        new MenuItem { Text = "New", IconCss = "e-icons e-file-new", Id="new" },
        new MenuItem { Text = "Open", IconCss = "e-icons e-folder-open", Id="Open" },
        new MenuItem { Text = "Rename", IconCss = "e-icons e-rename", Id="rename" },
        new MenuItem { Text = "Save as", IconCss = "e-icons e-save", Id="save",
            Items= new List<MenuItem>() {
                    new MenuItem { Text = "Microsoft Word (.docx)", IconCss = "e-icons e-export-word-1", Id="word" },
                    new MenuItem { Text = "Microsoft Word 97-2003(.doc)", IconCss = "e-icons e-export-word-1", Id="word97" },
                    new MenuItem { Text = "Download as PDF", IconCss = "e-icons e-export-pdf", Id="pdf" },
                }
            }
        };
    
    groupButtonSingle = new List<RibbonGroupButtonItem>() {

      new RibbonGroupButtonItem { IconCss = "e-icons e-align-left", Content = "Align Left", Selected = true, RibbonTooltipSettings = new RibbonTooltipSettings { Title = "Align Left", Content = "overflowPriority: Critical" }, Click="function(){updateContent('Align Left')}" },
      new RibbonGroupButtonItem { IconCss = "e-icons e-align-center", Content = "Align Center", RibbonTooltipSettings = new RibbonTooltipSettings { Title = "Align Center", Content = "overflowPriority: Critical" }, Click="function(){updateContent('Align Center')}" },
      new RibbonGroupButtonItem { IconCss = "e-icons e-align-right", Content = "Align Right", RibbonTooltipSettings = new RibbonTooltipSettings { Title = "Align Right", Content = "overflowPriority: Critical" }, Click="function(){updateContent('Align Right')}" },
      new RibbonGroupButtonItem { IconCss = "e-icons e-justify", Content = "Justify", RibbonTooltipSettings = new RibbonTooltipSettings { Title = "Justify", Content = "overflowPriority: Critical" }, Click="function(){updateContent('Justify')}" }
    };
    }
}