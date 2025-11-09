namespace OnlineMarketplace.Application.Inputs;

public class CreateNewProductDetailsInput
{
    public int DetailId { get; set; }
    public int ProductId { get; set; }
    public string Manufacture { get; set; }
    public int UnitId { get; set; }
    public int ManufactureCityId { get; set; }
    public int ManufactureProvinceId { get; set; }
    public string OriginCountry { get; set; }
    public DateTime ManufactureDate { get; set; }
    public DateTime ModelNumber { get; set; }
    public decimal Price { get; set; }
    public string Status { get; set; }
    public string Warranty { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdateAt { get; set; }
}

public class UpdateProductDetailsInput
{
    public int DetailId { get; set; }
    public int ProductId { get; set; }
    public string Manufacture { get; set; }
    public int UnitId { get; set; }
    public int ManufactureCityId { get; set; }
    public int ManufactureProvinceId { get; set; }
    public string OriginCountry { get; set; }
    public DateTime ManufactureDate { get; set; }
    public DateTime ModelNumber { get; set; }
    public decimal Price { get; set; }
    public string Status { get; set; }
    public string Warranty { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdateAt { get; set; }
}