using OnlineMarketplace.Domain.Enums;

namespace OnlineMarketplace.Application.DTOs;

[ObjectType]
public class PermissionDTO : BaseDTO
{
    public ICollection<RolePermissionDTO> RolePermissions { get; set; } = [];
    public string Key { get; set; } = default!; 
    public string Name { get; set; } = default!;
    public string? NameFa { get; set; }
    public string Module { get; set; } = default!;
    public Actions Action { get; set; }
    public string? Description { get; set; }
}
