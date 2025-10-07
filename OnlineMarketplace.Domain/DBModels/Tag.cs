using OnlineMarketplace.Domain.Enums;

namespace OnlineMarketplace.Domain.DBModels;

public class Tag : BaseModel
{
    public string Name { get; set; } = default!;
    public ActiveStatus Status { get; set; } = ActiveStatus.Active;
    public virtual ICollection<Product> Products { get; set; } = [];
}
