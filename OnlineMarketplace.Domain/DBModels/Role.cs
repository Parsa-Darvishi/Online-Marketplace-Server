namespace OnlineMarketplace.Domain.DBModels;

public class Role : BaseModel
{
    public string RoleName { get; set; } = null!;
    public bool IsActive { get; set; }
    public virtual ICollection<User> UsersInRoles { get; set; } = default!;
}
 