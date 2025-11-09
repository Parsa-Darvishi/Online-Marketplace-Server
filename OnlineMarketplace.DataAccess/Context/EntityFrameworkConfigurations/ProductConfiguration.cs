using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineMarketplace.Domain.DBModels;

namespace OnlineMarketplace.DataAccess.Context.EntityFrameworkConfigurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        //builder.HasOne(x => x.Unit)
        //    .WithMany(x => x.Products)
        //    .HasForeignKey(x => x.UnitId)
        //    .OnDelete(DeleteBehavior.Restrict);

        //builder.HasOne(x => x.Category)
        //    .WithMany(x => x.Products)
        //    .HasForeignKey(x => x.CategoryId)
        //    .OnDelete(DeleteBehavior.Restrict);

        //builder.HasOne(x => x.Color)
        //    .WithMany(x => x.Products)
        //    .HasForeignKey(x => x.ColorId)
        //    .OnDelete(DeleteBehavior.Restrict);

        //builder.HasMany(x => x.Tags)
        //    .WithMany(x => x.Products); 

        //builder.HasMany(x => x.ProductFeatures)
        //    .WithOne(x => x.Product)
        //    .HasForeignKey(x => x.ProductId)
        //    .OnDelete(DeleteBehavior.Restrict);

        //builder.HasIndex(x => x.Title).IsUnique();
        //builder.HasIndex(x => x.Slug).IsUnique();
    }
}
