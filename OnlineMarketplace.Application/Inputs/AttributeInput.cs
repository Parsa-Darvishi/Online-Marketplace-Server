namespace OnlineMarketplace.Application.Inputs;

public class AttributeInput
{
    public int AttributeId { get; set; }
    public int CategoryId { get; set; }
    public string Name { get; set; }
    public Enum Type { get; set; }
    public bool IsFilterable { get; set; }
}

public class CreateNewAttributeInput
{
    public int CategoryId { get; set; }
    public string Name { get; set; }
    public Enum Type { get; set; }
    public bool IsFilterable { get; set; }
}
public class UpdateAttributeInput
{
    public int AttributeId { get; set; }
    public int CategoryId { get; set; }
    public string Name { get; set; }
    public Enum Type { get; set; }
    public bool IsFilterable { get; set; }
}