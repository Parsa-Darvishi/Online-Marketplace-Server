using OnlineMarketplace.Domain.Enums;

namespace OnlineMarketplace.Application.DTOs;

[ObjectType]
public class RoleDTO : BaseDTO
{
    public string RoleName { get; set; } = default!;
    public string? RoleNameFa { get; set; }
    public int? Level { get; set; }
    public ActiveStatus Status { get; set; }
    public string? Description { get; set; }

    public ICollection<UserRoleDTO> UserRoles { get; set; } = [];
    public ICollection<RolePermissionDTO> RolePermissions { get; set; } = [];
}
