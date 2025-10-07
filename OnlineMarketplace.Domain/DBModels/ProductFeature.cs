namespace OnlineMarketplace.Domain.DBModels;

public class ProductFeature : BaseModel
{
    public int ProductId { get; set; }
    public virtual Product Product { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string Value { get; set; } = default!;
}
