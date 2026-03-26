using CityBreaks.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CityBreaks.Web.Pages;

public class CityDetails : PageModel
{
    
    private readonly ICityService _cityService;

    public CityDetails(ICityService cityService)
    {
        _cityService = cityService;
    }
    
    public City City { get; set; }

    public async Task<IActionResult> OnGetAsync(string name)
    {
        City = await _cityService.GetByNameAsync(name);

        if (City == null)
        {
            return NotFound();
        }
        
        return Page();
    }
}