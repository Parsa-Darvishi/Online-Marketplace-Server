namespace OnlineMarketplace.Domain.DBModels;

public class City : BaseModel
{
    public virtual Province Province { get; set; } = default!;
    public int ProvinceId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string PrefixNumber { get; set; } = default!;
    public virtual ICollection<Vendor> Vendors { get; set; } = [];
}
