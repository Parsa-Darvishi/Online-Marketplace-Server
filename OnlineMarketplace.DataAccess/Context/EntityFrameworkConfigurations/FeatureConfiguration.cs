using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineMarketplace.Domain.DBModels;

namespace OnlineMarketplace.DataAccess.Context.EntityFrameworkConfigurations;

public class FeatureConfiguration : IEntityTypeConfiguration<Feature>
{
    public void Configure(EntityTypeBuilder<Feature> builder)
    {
        builder.Property(f => f.Name)
            .IsRequired();

        builder.HasIndex(f => f.Name);

        builder.HasMany(f => f.ProductFeatures)
            .WithOne(f => f.Feature)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
