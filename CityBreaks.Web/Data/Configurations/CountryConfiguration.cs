using CityBreaks.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CityBreaks.Web.Data.Configurations;

public class CountryConfiguration : IEntityTypeConfiguration<Country>
{
    public void Configure(EntityTypeBuilder<Country> builder)
    {
        builder.Property(c => c.CountryName).HasColumnName("CountryName").HasMaxLength(50);

        builder.HasData(
            new Country { CountryName = "USA", CountryCode = "USA", Id = 1},
            new Country { CountryName = "Canada", CountryCode = "CA", Id = 2});
    }
}