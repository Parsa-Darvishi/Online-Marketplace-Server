using HotChocolate.Types.Relay;

namespace OnlineMarketplace.Application.DTOs;

public abstract class BaseDTO
{
    [ID]
    public int Id { get; set; }
}
