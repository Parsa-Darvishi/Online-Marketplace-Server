namespace OnlineMarketplace.Application.Inputs;

public class CreateNewProductAttributeInput
{
    public int ProductId { get; set; }
    public int AttributeId { get; set; }
    public string Value { get; set; }
}

public class UpdateProductAttributeInput
{
    public int ProductId { get; set; }
    public int AttributeId { get; set; }
    public string Value { get; set; }
}