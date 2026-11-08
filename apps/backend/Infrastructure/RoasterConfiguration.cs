using CoffeeRoasting.Backend.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CoffeeRoasting.Backend.Infrastructure;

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
