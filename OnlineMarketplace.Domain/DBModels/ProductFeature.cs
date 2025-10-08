namespace OnlineMarketplace.Domain.DBModels;

public class ProductFeature : BaseModel
{
    public string Value { get; set; } = default!;

    public int ProductId { get; set; }
    public virtual Product Product { get; set; } = default!;

    public int FeatureId { get; set; }
    public virtual Feature Feature { get; set; } = default!; 

}
