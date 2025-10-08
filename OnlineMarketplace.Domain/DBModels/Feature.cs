namespace OnlineMarketplace.Domain.DBModels;

public  class Feature : BaseModel
{
    public string Name { get; set; } = default!;

    public virtual ICollection<ProductFeature> ProductFeatures { get; set; } = new List<ProductFeature>();
}
