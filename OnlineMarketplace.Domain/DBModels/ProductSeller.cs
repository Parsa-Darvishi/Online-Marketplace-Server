namespace OnlineMarketplace.Domain.DBModels;

public class ProductSeller : BaseModel
{
    public int ProductSellerId { get; set; }
    public int ProductId { get; set; }
    public int SellerId { get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public decimal DiscountPercent { get; set; }
    public int DiscountId { get; set; }
    public string Warranty { get; set; }
    public string Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdateAt { get; set; }
}
