using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineMarketplace.Domain.DBModels;

namespace OnlineMarketplace.DataAccess.Context.EntityFrameworkConfigurations;

public class TagConfiguration : IEntityTypeConfiguration<Tag>
{
    public void Configure(EntityTypeBuilder<Tag> builder )
    {
        builder.Property(t => t.Name)
           .IsRequired()
           .HasMaxLength(128);

        builder.HasIndex(t => t.Name)
            .IsUnique();
    }
}
