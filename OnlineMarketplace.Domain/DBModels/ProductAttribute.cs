namespace OnlineMarketplace.Domain.DBModels;

public class ProductAttribute
{
    public virtual Product Product { get; set; } = default!;
    public int ProductId { get; set; } 
    public virtual Attribute Attribute { get; set; } = default!;
    public int AttributeId { get; set;}
    public string Value { get; set; } = default!;
}
