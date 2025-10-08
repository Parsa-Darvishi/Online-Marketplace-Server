using HotChocolate.Types;

namespace OnlineMarketplace.Application.Inputs;

//[InputObjectType]
public class LoginByUserNameInput
{
    public string UserName { get; set; } = default!;
    public string Password { get; set; } = default!;
}
