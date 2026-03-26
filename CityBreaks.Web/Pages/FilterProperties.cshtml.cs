using CityBreaks.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CityBreaks.Web.Pages;

public class FilterProperties : PageModel
{
    
    private readonly IPropertyService _propertyService;
    
    public FilterProperties(IPropertyService propertyService)
    {
        _propertyService = propertyService;
    }
    
    [BindProperty]
    public decimal? MinPrice { get; set; }
    
    [BindProperty]
    public decimal? MaxPrice { get; set; }
    
    [BindProperty]
    public string CityName { get; set; }
    
    [BindProperty]
    public string PropertyName { get; set; }

    public List<Property> Properties { get; set; } = new List<Property>();

    public async Task OnGetAsync()
    {
        Properties = await _propertyService.GetFilteredAsync(MinPrice, MaxPrice, CityName, PropertyName);
    }
}