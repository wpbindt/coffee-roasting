using CoffeeRoasting.Roasting;
using CoffeeRoasting.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CoffeeRoasting.Backend.Infrastructure;

internal sealed class RoastConfiguration : IEntityTypeConfiguration<Roast>
{
    public void Configure(EntityTypeBuilder<Roast> roast)
    {
        roast.ToTable("Roasts");
        roast.HasKey(r => r.Id);
        roast.Property(r => r.Id).ValueGeneratedNever();
        roast.Property(r => r.Duration).IsRequired();
        roast.Property(r => r.Heat).IsRequired();
        roast.Property(r => r.RoastedAt).IsRequired();
        roast.HasOne<Bean>().WithMany().HasForeignKey(r => r.BeanId);

        roast.Property<Guid>(EFUoWAdapter<Guid>.TenantProperty);
        roast.HasOne<Roaster>().WithMany().HasForeignKey(EFUoWAdapter<Guid>.TenantProperty).IsRequired();
    }
}
