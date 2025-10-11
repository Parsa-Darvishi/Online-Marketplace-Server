using HotChocolate.Types;

namespace OnlineMarketplace.Application.DTOs;

[ObjectType]
public class ProductFeatureDTO : BaseDTO
{
    public string Value { get; set; } = default!;

    public int ProductId { get; set; }
  //  public virtual ProductDTO? Product { get; set; }

    public int FeatureId { get; set; }
    public virtual FeatureDTO? Feature { get; set; }
}
