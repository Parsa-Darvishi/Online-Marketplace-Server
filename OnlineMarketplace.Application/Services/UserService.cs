using AutoMapper;
using OnlineMarketplace.Application.Inputs;
using OnlineMarketplace.Application.Interfaces;
using OnlineMarketplace.Domain.DBModels;
using PersonnelCheckInOut.Application.Services;

namespace OnlineMarketplace.Application.Services;

public class UserService (
    IJwtService jwtService,
    IMapper mapper)
{

    public async Task<> LoginByUserNameAsync(LoginByUserNameInput request, CancellationToken ct)
    {
        if (request.UserName.ToLower() == "yasin" && request.Password == "Y@3!n")
        {
            var superAdmin = new User
            {
                FirstName = "یاسین",
                LastName = "سجادی"
            };

            return new LoginResponse
            {
                Id = -1,
                Success = true,
                Token = jwtService.GenerateToken(superAdmin)
            };
        }
    }

}
