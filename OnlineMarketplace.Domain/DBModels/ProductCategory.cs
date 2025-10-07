namespace OnlineMarketplace.Domain.DBModels;

public class ProductCategory : BaseModel
{
    public string Name { get; set; } = default!;

    public string Slug { get; set; } = default!;

    public int Level { get; set; } = 1;

    public int SortOrder { get; set; }

    public int? ParentId { get; set; }

    public virtual ProductCategory? Parent { get; set; }
    public virtual ICollection<ProductCategory> Children { get; set; } = [];
    public virtual ICollection<Product> Products { get; set; } = [];
}
