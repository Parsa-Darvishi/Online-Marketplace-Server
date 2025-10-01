using HotChocolate.Types;

namespace OnlineMarketplace.Application.DTOs;

[ObjectType]
public class UnitDTO : BaseDTO
{
    public string UnitName { get; set; } = default!;
}
