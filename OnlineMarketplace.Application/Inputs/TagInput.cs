using OnlineMarketplace.Domain.Enums;

namespace OnlineMarketplace.Application.Inputs;

//[InputObjectType]
public record CreateNewTagInput
{
    public string Name { get; set; } = default!;
    public ActiveStatus Status { get; set; } = ActiveStatus.Active;
}

//[InputObjectType]
public record UpdateTagInput
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public ActiveStatus Status { get; set; } = ActiveStatus.Active;
}
