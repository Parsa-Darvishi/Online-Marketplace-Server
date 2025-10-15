namespace OnlineMarketplace.Application.Inputs;

internal class ProductImageInput
{
}

public class CreateNewProductImageInput
{
    public int ImageId { get; set; }
    public int ProductId { get; set; }
    public string ImageUrl { get; set; }
    public bool IsPrimary { get; set; }
}

public class UpdateProductImageInput
{
    public int ImageId { get; set; }
    public int ProductId { get; set; }
    public string ImageUrl { get; set; }
    public bool IsPrimary { get; set; }
}