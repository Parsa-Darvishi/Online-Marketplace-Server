using Microsoft.EntityFrameworkCore;
using OnlineMarketplace.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineMarketplace.Domain.DBModels;

[Index(nameof(UserName), IsUnique = true)]
[Index(nameof(MobilePhone), IsUnique = true)]
[Index(nameof(Email), IsUnique = true)]
public class User : BaseModel
{
    public UserTypeEnum UserType { get; set; }
    public GenderEnum Gender { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; } 
    public string? UserName { get; set; } 
    public string? Password { get; set; } 
    public string? Email { get; set; }
    public bool EmailConfirmed { get; set; }
    [Length(minimumLength: 11, maximumLength:11)]
    public string? MobilePhone { get; set; } = default!;
    public bool MobilePhoneConfirmed { get; set; }
    public int AccessFailedCount { get; set; }
    public bool IsActive { get; set; } = true;
    public bool RequiredChangePassword { get; set; } = true;
    public DateOnly? DateOfBirth { get; set; }
    public virtual ICollection<Role> UserRoles { get; set; } = default!;
    public virtual Vendor? Vendor { get; set; } = default!;
    [ID(nameof(Vendor))]
    public int? VendorId { get; set; }
}
