using HotChocolate.Types;

namespace OnlineMarketplace.Application.DTOs;

[ObjectType]
public class ProductFeatureDTO : BaseDTO
{
    public int ProductId { get; set; }
    public ProductDTO Product { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string Value { get; set; } = default!;
}
