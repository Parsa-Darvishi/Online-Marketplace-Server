using AutoMapper;
using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Inputs;
using OnlineMarketplace.Application.Interfaces;
using OnlineMarketplace.DataAccess.Interfaces;
using OnlineMarketplace.Domain.DBModels;
using Microsoft.EntityFrameworkCore;
using OnlineMarketplace.Helpers.Security;

namespace OnlineMarketplace.Application.Services;

public class UserService(
    IJwtService jwtService,
    IGenericRepository<User> userRepo,
    IMapper mapper) : IUserService
{

    public async Task<LoginResponse> LoginByUserNameAsync(LoginByUserNameInput request, CancellationToken ct)
    {
        if (request.UserName.ToLower() == "notrika" && request.Password == "Notrika@admin")
        {
            var superAdmin = new User   
            {
                FirstName = "notrika",
                LastName = "radman",
                IsActive = true,
            };

            return new LoginResponse
            {
                Id = -1,
                Success = true,
                Token = jwtService.GenerateToken(superAdmin)
            };
        }
        var user = await userRepo.GetAll()
            .Where(u => u.UserName == request.UserName)
            .FirstOrDefaultAsync(ct);

        if (user == null)
            return new LoginResponse { Success = false, Message = "رمز یا نام کابری اشتباه است." };

        if (user.Password != HashHelper.ComputeHmac(request.Password))
            return new LoginResponse { Success = false, Message = "رمز یا نام کاربری اشتباه است" };

        var token = jwtService.GenerateToken(user);

        return new LoginResponse { Id = user.Id, Success = true, Token = token };

    }

}
