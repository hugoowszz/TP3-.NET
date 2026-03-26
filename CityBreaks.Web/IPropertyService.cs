using CityBreaks.Web.Models;

namespace CityBreaks.Web;

public interface IPropertyService
{
    Task<List<Property>> GetFilteredAsync(decimal? minPrice, decimal? maxPrice, string cityName, string propertyName);
}