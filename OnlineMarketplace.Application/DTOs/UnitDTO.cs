using HotChocolate.Types;

namespace OnlineMarketplace.Application.DTOs;

[ObjectType]
public class UnitDTO : BaseDTO
{
    public int UnitId { get; set; }
    public string Name { get; set; } = default!;
    public DateTime CreateAt { get; set; }
    public DateTime UpdateAt { get; set; }
}
