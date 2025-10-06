using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineMarketplace.Domain.DBModels;

namespace OnlineMarketplace.DataAccess.Context.EntityFrameworkConfigurations;

public class ProductCategoryConfiguration : IEntityTypeConfiguration<ProductCategory>
{
    public void Configure(EntityTypeBuilder<ProductCategory> builder)
    {
        builder.HasMany(x => x.Children)
            .WithOne(x => x.Parent)
            .HasForeignKey(x => x.ParentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Parent)
            .WithMany(x => x.Children)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.Name, x.ParentId }).IsUnique()
            .HasFilter("[ParentId] IS NOT NULL");

        builder.HasIndex(x => x.Name).IsUnique()
               .HasFilter("[ParentId] IS NULL");

        builder.HasIndex(x => new { x.Slug, x.ParentId }).IsUnique()
            .HasFilter("[ParentId] IS NOT NULL");

        builder.HasIndex(x => x.Slug).IsUnique()
               .HasFilter("[ParentId] IS NULL");
    }
}
