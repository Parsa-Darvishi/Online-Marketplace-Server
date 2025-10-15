namespace OnlineMarketplace.Application.DTOs;

[ObjectType]
public class RolePermissionDTO
{
    public int RoleId { get; set; }
    public RoleDTO Role { get; set; } = default!;

    public int PermissionId { get; set; }
    public PermissionDTO Permission { get; set; } = default!;

    public DateTime GrantedAt { get; set; }
    public int? GrantedByUserId { get; set; }
    public UserDTO? GrantedByUser { get; set; }
    }
