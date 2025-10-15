using OnlineMarketplace.Domain.Enums;

namespace OnlineMarketplace.Application.DTOs;

[ObjectType]
public class UserSettingDTO : BaseDTO
{
    public string? Language { get; set; }
    public bool NotificationSMS { get; set; }
    public bool? NotificationEmail { get; set; }
    public bool? NotificationPush { get; set; }
    public Theme? Theme { get; set; }
    public string TimeZone { get; set; } = default!;

    public int UserId { get; set; }
    public UserDTO User { get; set; } = default!;

}
