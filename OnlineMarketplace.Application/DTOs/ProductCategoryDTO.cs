using HotChocolate.Types;

namespace OnlineMarketplace.Application.DTOs;

[ObjectType]
public class ProductCategoryDTO : BaseDTO
{
    public string Name { get; set; } = default!;

    public string Slug { get; set; } = default!;

    public int Level { get; set; } = 1;

    public int SortOrder { get; set; }

    public int? ParentId { get; set; }

    public string? ParentName { get; set; }

    public ProductCategorySimpleDTO? Parent { get; set; }
    public ICollection<ProductDTO> Products { get; set; } = [];
}

[ObjectType]
public class ProductCategoryTreeDTO : ProductCategoryDTO
{
    public ICollection<ProductCategoryTreeDTO> Children { get; set; } = [];
}

[ObjectType]
public class ProductCategorySimpleDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string Slug { get; set; } = default!;
}
