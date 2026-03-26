using CityBreaks.Web.Data;
using CityBreaks.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CityBreaks.Web.Pages;

public class CreateProperty : PageModel
{
    private readonly CityBreaksContext _context;

    public CreateProperty(CityBreaksContext context)
    {
        _context = context;
    }
    
    [BindProperty]
    public Property Property { get; set; }

    public SelectList CitiesSelectList { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        var cities = await _context.Cities.ToListAsync();
        CitiesSelectList = new SelectList(cities, "Id", "Name");

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            Console.WriteLine("deu erro");
            return Page();
        }
        
        await _context.Properties.AddAsync(Property);
        await _context.SaveChangesAsync();
        return RedirectToPage("./Index");
    }
    
}