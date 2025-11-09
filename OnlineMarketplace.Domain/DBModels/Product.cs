namespace OnlineMarketplace.Domain.DBModels;

public class Product : BaseModel
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string NameFa { get; set; } = default!;
    public string Description { get; set; } = default!;
    public bool IsReturnable { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int CategoryId { get; set; }
    public virtual ProductCategory Category { get; set; } = default!;
    public int BrandId { get; set; }
    public virtual Brand Brand { get; set; } = default!;
}


//public class Product : BaseModel
//{
//    public string Title { get; set; } = default!;
//    public string Description { get; set; } = default!;
//    public string Slug { get; set; } = default!;

//    public virtual ICollection<ProductFeature> ProductFeatures { get; set; } = [];

//    public int CategoryId { get; set; }
//    public virtual ProductCategory Category { get; set; } = default!;

//    public int ColorId { get; set; }
//    public virtual Color Color { get; set; } = default!;

//    public int UnitId { get; set; }
//    public virtual Unit Unit { get; set; } = default!;

//    public virtual ICollection<Tag> Tags { get; set; } = default!;

//    public ICollection<string> ImageAddresses { get; set; } = [];

//    public string ThumbnailAddress { get; set; } = default!;

//}