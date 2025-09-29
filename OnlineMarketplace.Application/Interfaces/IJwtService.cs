using OnlineMarketplace.Domain.DBModels;

namespace OnlineMarketplace.Application.Interfaces;

public interface IJwtService
{
    string GenerateToken(User user);
}
