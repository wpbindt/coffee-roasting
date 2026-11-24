using CoffeeRoasting.Roasting;
using CoffeeRoasting.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CoffeeRoasting.Backend.Infrastructure;

internal sealed class BeanConfiguration : IEntityTypeConfiguration<Bean>
{
    public void Configure(EntityTypeBuilder<Bean> bean)
    {
        bean.ToTable("Beans");
        bean.HasKey(r => r.Id);
        bean.Property(r => r.Id).ValueGeneratedNever();
        bean.Property(r => r.Name).IsRequired();

        bean.Property<Guid>(EFUoWAdapter<Guid>.TenantProperty);
        bean.HasOne<Roaster>().WithMany().HasForeignKey(EFUoWAdapter<Guid>.TenantProperty).IsRequired();
    }
}
