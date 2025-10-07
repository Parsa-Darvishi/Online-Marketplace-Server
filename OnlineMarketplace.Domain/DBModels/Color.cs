namespace OnlineMarketplace.Domain.DBModels;

public class Color : BaseModel
{
    public string ColorName { get; set; } = default!;
    public string ColorCode { get; set; } = default!;
    public virtual ICollection<Product> Products { get; set; } = [];
}
