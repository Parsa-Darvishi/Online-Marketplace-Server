using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineMarketplace.Domain.DBModels;

namespace OnlineMarketplace.DataAccess.Context.EntityFrameworkConfigurations;

public class FeatureConfiguration : IEntityTypeConfiguration<Feature>
{
    public void Configure(EntityTypeBuilder<Feature> builder)
    {
        builder.Property(f => f.Name)
                    .IsRequired()
                    .HasMaxLength(256);

        builder.HasIndex(f => f.Name)
               .IsUnique();

        builder.HasMany(f => f.ProductFeatures)
            .WithOne(pf => pf.Feature)
            .HasForeignKey(pf => pf.FeatureId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
