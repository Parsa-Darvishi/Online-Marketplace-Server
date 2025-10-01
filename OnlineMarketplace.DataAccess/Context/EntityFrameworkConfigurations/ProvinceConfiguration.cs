using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineMarketplace.Domain.DBModels;

namespace OnlineMarketplace.DataAccess.Context.EntityFrameworkConfigurations;

public class ProvinceConfiguration : IEntityTypeConfiguration<Province>
{
    public void Configure(EntityTypeBuilder<Province> builder)
    {
        builder.HasMany(x => x.Cities)
            .WithOne(x => x.Province)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.Name).IsUnique();
        builder.HasIndex(x => x.PrefixNumber).IsUnique();
    }
}
