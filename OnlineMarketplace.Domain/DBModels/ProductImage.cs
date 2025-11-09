using Azure.Identity;

namespace OnlineMarketplace.Domain.DBModels;

public class ProductImage : BaseModel
{
    public virtual Image Image { get; set; }
    public int ImageId { get; set; }
    public virtual Product Product { get; set; }
    public int ProductId { get; set; }
    public string ImageUrl { get; set; } = default!;
    public bool IsPrimary { get; set; }
}
