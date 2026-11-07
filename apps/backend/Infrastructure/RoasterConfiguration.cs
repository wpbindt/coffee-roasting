using CoffeeRoasting.Backend.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CoffeeRoasting.Backend.Infrastructure;

/// <summary>
/// All EF knowledge about <see cref="Roaster"/> lives here, so the domain type
/// carries no attributes, no parameterless constructor and no public setters.
/// EF reaches the private setters by convention.
/// </summary>
internal sealed class RoasterConfiguration : IEntityTypeConfiguration<Roaster>
{
    public void Configure(EntityTypeBuilder<Roaster> roaster)
    {
        roaster.ToTable("Roasters");
        roaster.HasKey(r => r.Id);
        roaster.Property(r => r.Id).ValueGeneratedOnAdd();
        roaster.Property(r => r.Name).IsRequired();
    }
}
