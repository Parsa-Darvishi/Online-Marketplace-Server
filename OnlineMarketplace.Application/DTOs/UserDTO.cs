using HotChocolate.Types;
using OnlineMarketplace.Domain.DBModels;
using OnlineMarketplace.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace OnlineMarketplace.Application.DTOs;

[ObjectType]
public class UserDTO : BaseDTO
{
    public string Name { get; set; } = default!;
    public string? NameFa { get; set; } = default!;

    public string? Email { get; set; }
    public string MobilePhone { get; set; } = default!;

    public string? OTPCode { get; set; } = default!;
    public DateTime? OTPExpiry { get; set; }

    public UserActiveStatus Status { get; set; }

    public DateTime? LastLogin { get; set; }

    public virtual ICollection<LoginHistoryDTO> LoginHistories { get; set; } = [];

    public ICollection<UserRoleDTO> UserRoles { get; set; } = [];

    public int UserProfileId { get; set; }
    public UserProfileDTO UserProfile { get; set; } = default!;

    public int UserSettingId { get; set; }
    public UserSettingDTO UserSetting { get; set; } = default!;

    public ICollection<SystemLogDTO> SystemLogs { get; set; } = [];
    public ICollection<NotificationDTO> Notifications { get; set; } = [];
    public ICollection<AddressDTO> Addresses { get; set; } = [];    
}
