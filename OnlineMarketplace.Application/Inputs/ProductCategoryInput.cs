using HotChocolate.Types;

namespace OnlineMarketplace.Application.Inputs;

//[InputObjectType]
public record CreateNewProductCategoryInput
{
    public string Name { get; set; } = default!;

    public int SortOrder { get; set; }

    public int? ParentId { get; set; }
}

//[InputObjectType]
public record UpdateProductCategoryInput
{
    public int Id { get; set; }

    public string Name { get; set; } = default!;

    public int SortOrder { get; set; }

    public int? ParentId { get; set; }
}
