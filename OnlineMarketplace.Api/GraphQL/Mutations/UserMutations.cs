using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Inputs;
using OnlineMarketplace.Application.Interfaces;

namespace OnlineMarketplace.Api.GraphQL.Mutations;

[MutationType]
public static class UserMutations
{
    [UseMutationConvention(
        InputTypeName = nameof(LoginByUserNameInput),
        PayloadFieldName = "result")]
    public static async Task<LoginResponse> LoginByUserName(
        LoginByUserNameInput input,
        [Service] IUserService service,
        CancellationToken ct)
        => await service.LoginByUserNameAsync(input, ct);
}
