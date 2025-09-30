using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Inputs;

namespace OnlineMarketplace.Application.Interfaces;

public interface IUserService
{
    Task<LoginResponse> LoginByUserNameAsync(LoginByUserNameInput request, CancellationToken ct);
}
