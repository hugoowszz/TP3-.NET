using CityBreaks.Web.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CityBreaks.Web.Pages;

public class DeleteProperty : PageModel
{
    private readonly CityBreaksContext _context;
    public DeleteProperty(CityBreaksContext context)
    {
        _context = context;
    }
    
    public async Task<IActionResult> OnGetAsync(int id)
    {
        var property = await _context.Properties.FindAsync(id);
        property.DeletedAt = DateTime.UtcNow;
        
        await  _context.SaveChangesAsync();
        return RedirectToPage("Index");
    }
}