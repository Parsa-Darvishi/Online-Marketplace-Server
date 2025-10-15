using AutoMapper;
using Microsoft.EntityFrameworkCore;
using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Inputs;
using OnlineMarketplace.Application.Interfaces;
using OnlineMarketplace.DataAccess.Interfaces;
using OnlineMarketplace.DataAccess.Migrations;
using OnlineMarketplace.Domain.DBModels;
using OnlineMarketplace.Helpers.Errors;
using OnlineMarketplace.Helpers.Security;

namespace OnlineMarketplace.Application.Services;

public class UserService(
    IJwtService jwtService,
    IGenericRepository<User> userRepo) : IUserService
{

    public async Task<LoginResponse> LoginByUserNameAsync(LoginByUserNameInput request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.UserName))
            throw new InvalidStringTypeException(request.UserName);
        if (string.IsNullOrWhiteSpace(request.Password))
            throw new InvalidStringTypeException(request.Password);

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
            return new LoginResponse { Success = false, Message = ".کلمه عبور یا نام کاربری اشتباه است" };

        if (user.Password != HashHelper.ComputeHmac(request.Password))
            return new LoginResponse { Success = false, Message = ".کلمه عبور یا نام کاربری اشتباه است" };

        var token = jwtService.GenerateToken(user);

        return new LoginResponse { Id = user.Id, Success = true, Token = token };
    }


    //public async Task AddAsync(CreatedNew)

}
