using HotChocolate.Types;
using OnlineMarketplace.Domain.Enums;

namespace OnlineMarketplace.Application.Inputs;

//[InputObjectType]
public class CreateNewTagInput
{
    public string Name { get; set; } = default!;
    public ActiveStatus Status { get; set; } = ActiveStatus.Active;
}

//[InputObjectType]
public class UpdateTagInput
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public ActiveStatus Status { get; set; } = ActiveStatus.Active;
}
