using CityBreaks.Web.Data;
using CityBreaks.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CityBreaks.Web.Pages;

public class EditProperty : PageModel
{
    private readonly CityBreaksContext _context;
    
    public EditProperty(CityBreaksContext context)
    {
        _context = context;
    }
    
    [BindProperty]
    public Property Property { get; set; }
    
    public SelectList CitiesSelectList { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var cities = await _context.Cities.ToListAsync();
        CitiesSelectList = new SelectList(cities, "Id", "Name");
        Property = await _context.Properties.FindAsync(id);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var propertyParaAtualizar = await _context.Properties.FindAsync(id);

        if (await TryUpdateModelAsync(propertyParaAtualizar, nameof(Property), p => p.Name,
                p => p.CityId,
                p => p.Id,
                p => p.PricePerNight))
        {
            await _context.SaveChangesAsync();
            return RedirectToPage("Index");
        }
        return Page();
    }
}