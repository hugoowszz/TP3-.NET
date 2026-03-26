using CityBreaks.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CityBreaks.Web.Data.Configurations;

public class PropertyConfiguration : IEntityTypeConfiguration<Property>
{
    public void Configure(EntityTypeBuilder<Property> builder)
    {
        builder.Property(p => p.Name).HasColumnName("Name").HasMaxLength(50);
        
        builder.HasData(new Property { CityId = 1, Name = "New York City", Id = 1 },
            new Property { CityId = 2, Name = "Ontario", Id = 2});
    }
    
}