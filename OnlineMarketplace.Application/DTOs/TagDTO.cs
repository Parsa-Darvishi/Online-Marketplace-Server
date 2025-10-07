using HotChocolate.Types;
using OnlineMarketplace.Domain.Enums;

namespace OnlineMarketplace.Application.DTOs;

[ObjectType]
public class TagDTO : BaseDTO
{
    public string Name { get; set; } = default!;
    public ActiveStatus Status { get; set; } = ActiveStatus.Active;
    public ICollection<ProductDTO> Products { get; set; } = [];
}
