using CityBreaks.Web.Data;
using CityBreaks.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace CityBreaks.Web;

public class PropertyService : IPropertyService
{
    private readonly CityBreaksContext _context;
    
    public PropertyService(CityBreaksContext context)
    {
        _context = context;
    }
    
    public Task<List<Property>> GetFilteredAsync(decimal? minPrice, decimal? maxPrice, string cityName,
        string propertyName)
    {
        IQueryable<Property> query = _context.Properties
            .Include(p => p.City)
            .Where(p => p.DeletedAt == null);

        if (minPrice.HasValue)
        {
            query = query.Where(p => p.PricePerNight >= minPrice.Value);
        }
        if (maxPrice.HasValue)
        {
            query = query.Where(p => p.PricePerNight <= maxPrice.Value);
        }
        if (!string.IsNullOrWhiteSpace(cityName))
        {
            query = query.Where(p => p.City.Name == cityName);
        }
        if (!string.IsNullOrWhiteSpace(propertyName))
        {
            query = query.Where(p => p.Name == cityName);
        }

        return query.ToListAsync();
    }
}