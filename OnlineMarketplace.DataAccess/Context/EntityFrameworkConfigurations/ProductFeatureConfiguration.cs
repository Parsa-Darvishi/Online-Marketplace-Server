using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineMarketplace.Domain.DBModels;

namespace OnlineMarketplace.DataAccess.Context.EntityFrameworkConfigurations;

public class ProductFeatureConfiguration : IEntityTypeConfiguration<ProductFeature>
{
    public void Configure(EntityTypeBuilder<ProductFeature> builder)
    {
        builder.Property(pf => pf.Value)
               .IsRequired()
               .HasMaxLength(256);

        builder.HasOne(pf => pf.Product)
               .WithMany(p => p.ProductFeatures)
               .HasForeignKey(pf => pf.ProductId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(pf => pf.Feature)
               .WithMany(f => f.ProductFeatures)
               .HasForeignKey(pf => pf.FeatureId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(pf => new { pf.ProductId, pf.FeatureId })
                .IsUnique();

        builder.HasIndex(pf => pf.Value);
    }
}
