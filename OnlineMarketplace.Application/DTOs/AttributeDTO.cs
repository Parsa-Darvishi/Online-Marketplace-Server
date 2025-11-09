namespace OnlineMarketplace.Application.DTOs;

public class AttributeDTO
{
    public int AttributeId { get; set; }
    public int CategoryId { get; set; }
    public string Name { get; set; }
    public string Type { get; set; }
    public bool IsFilterable { get; set; }
}
