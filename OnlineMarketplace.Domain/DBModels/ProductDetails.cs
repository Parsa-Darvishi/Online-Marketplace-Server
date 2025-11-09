namespace OnlineMarketplace.Domain.DBModels;

public class ProductDetails : BaseModel
{
    public int DetailId { get; set; }
    public int ProductId { get; set; }
    public string Manufacture { get; set; } = default!;
    public int UnitId { get; set; }
    public int ManufactureCityId { get; set; }
    public int ManufactureProvinceId { get; set; }
    public string OriginCountry { get; set; } = default!;
    public DateTime ManufactureDate { get; set; }
    public DateTime ModelNumber { get; set; }
    public decimal Price { get; set; }
    public string Status { get; set; } = default!;
    public string Warranty { get; set; } = default!;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdateAt { get; set; }
}
