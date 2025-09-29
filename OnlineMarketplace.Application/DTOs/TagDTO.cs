using OnlineMarketplace.Domain.Enums;

namespace OnlineMarketplace.Application.DTOs;

public class TagDTO
{
    public string Name { get; set; } = default!;
    public ActiveStatus Status { get; set; } = ActiveStatus.Active;
}
