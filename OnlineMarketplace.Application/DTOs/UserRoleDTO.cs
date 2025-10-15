namespace OnlineMarketplace.Application.DTOs;

[ObjectType]
public class UserRoleDTO : BaseDTO
{
    public int UserId { get; set; }
    public virtual UserDTO User { get; set; } = default!;

    public int RoleId { get; set; }
    public virtual RoleDTO Role { get; set; } = default!;

    public int? AssignedByUserId { get; set; }
    public virtual UserDTO? AssignedByUser { get; set; }
    public DateTime AssignedAt { get; set; }
}
