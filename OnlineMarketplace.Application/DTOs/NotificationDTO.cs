using OnlineMarketplace.Domain.Enums;

namespace OnlineMarketplace.Application.DTOs;

[ObjectType]
public class NotificationDTO : BaseDTO
{
    public string Title { get; set; } = default!;
    public string Message { get; set; } = default!;
    public NotificationType Type { get; set; }
    public bool IsRead { get; set; }

    public int UserId { get; set; }
    public UserDTO User { get; set; } = default!;
}
