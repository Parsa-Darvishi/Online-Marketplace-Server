namespace OnlineMarketplace.Domain.DBModels;

public class Unit : BaseModel
{
    public string UnitName { get; set; } = default!;
    public virtual ICollection<Product> Products { get; set; } = [];
}
