using HotChocolate.Types;

namespace OnlineMarketplace.Application.DTOs;

[ObjectType]
public class FeatureDTO : BaseDTO
{
    public string Name { get; set; } = default!;
}
