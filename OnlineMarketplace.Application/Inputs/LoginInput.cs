using HotChocolate.Types;

namespace OnlineMarketplace.Application.Inputs;

//[InputObjectType]
public record LoginByUserNameInput
{
    public string UserName { get; set; } = default!;
    public string Password { get; set; } = default!;
}
