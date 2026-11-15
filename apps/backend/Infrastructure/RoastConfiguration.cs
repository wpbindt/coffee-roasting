using CoffeeRoasting.Backend.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CoffeeRoasting.Backend.Infrastructure;

internal sealed class RoastConfiguration : IEntityTypeConfiguration<Roast>
{
    public const string RoasterId = "RoasterId";

    public void Configure(EntityTypeBuilder<Roast> roast)
    {
        roast.ToTable("Roasts");
        roast.HasKey(r => r.Id);
        roast.Property(r => r.Id).ValueGeneratedNever();
        roast.Property(r => r.Duration).IsRequired();
        roast.Property(r => r.Heat).IsRequired();
        roast.Property(r => r.RoastedAt).IsRequired();

        roast.Property<Guid>(RoasterId);
        roast.HasOne<Roaster>().WithMany().HasForeignKey(RoasterId).IsRequired();
    }
}
