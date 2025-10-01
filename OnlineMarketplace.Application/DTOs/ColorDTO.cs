using HotChocolate.Types;

namespace OnlineMarketplace.Application.DTOs;

[ObjectType]
public class ColorDTO : BaseDTO
{
    public string ColorName { get; set; } = default!;
    public string ColorCode { get; set; } = default!;
}
