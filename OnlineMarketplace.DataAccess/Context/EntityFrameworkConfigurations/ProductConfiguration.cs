using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineMarketplace.Domain.DBModels;

namespace OnlineMarketplace.DataAccess.Context.EntityFrameworkConfigurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasOne(x => x.Unit)
            .WithMany(x => x.Products)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Category)
            .WithMany(x => x.Products)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Color)
            .WithMany(x => x.Products)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Tags)
            .WithMany(x => x.Products);

        builder.HasMany(x => x.Features)
            .WithOne(x => x.Product)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.Title).IsUnique();
        builder.HasIndex(x => x.Slug).IsUnique();
        builder.HasIndex(x => x.Description).IsUnique(); //TODO: ask for this.
    }
}
