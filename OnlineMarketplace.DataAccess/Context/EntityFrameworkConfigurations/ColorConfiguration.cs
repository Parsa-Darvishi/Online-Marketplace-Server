using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineMarketplace.Domain.DBModels;

namespace OnlineMarketplace.DataAccess.Context.EntityFrameworkConfigurations;

public class ColorConfiguration : IEntityTypeConfiguration<Color>
{
    public void Configure(EntityTypeBuilder<Color> builder)
    {
        builder.Property(c => c.ColorCode)
       .IsRequired();

        builder.Property(c => c.ColorName)
            .IsRequired();

        builder.HasIndex(c => c.ColorCode)
            .IsUnique();

        builder.HasIndex(c => c.ColorName)
            .IsUnique();

    }
}
