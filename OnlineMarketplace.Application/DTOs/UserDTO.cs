using HotChocolate.Types;
using OnlineMarketplace.Domain.DBModels;
using OnlineMarketplace.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace OnlineMarketplace.Application.DTOs;

[ObjectType]
public class UserDTO : BaseDTO
{
    public UserTypeEnum UserType { get; set; }
    public GenderEnum Gender { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? UserName { get; set; }
    public string? Password { get; set; }
    public string? Email { get; set; }
    public bool EmailConfirmed { get; set; }
    [Length(minimumLength: 11, maximumLength: 11)]
    public string? MobilePhone { get; set; } = default!;
    public bool MobilePhoneConfirmed { get; set; }
    public int AccessFailedCount { get; set; }
    public bool IsActive { get; set; } = true;
    public bool RequiredChangePassword { get; set; } = true;
    public DateOnly? DateOfBirth { get; set; }
    public virtual ICollection<Role> UserRoles { get; set; } = [];
    public virtual VendorDTO? Vendor { get; set; } = default!;
    public int? VendorId { get; set; }
}
