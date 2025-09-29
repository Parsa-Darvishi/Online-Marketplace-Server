using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineMarketplace.Domain.DBModels;

namespace OnlineMarketplace.DataAccess.Context.EntityFrameworkConfigurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasMany(x => x.UserRoles)
            .WithMany(x => x.UsersInRoles);

        builder.HasData(
            new User()
            {
                Id = 1,
                AccessFailedCount = 0,
                IsActive = true,
                UserName = "admin",
                Password = "1234"
            }
            );
    }
}
