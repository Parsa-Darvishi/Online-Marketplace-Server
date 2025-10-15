namespace OnlineMarketplace.Application.DTOs;

[ObjectType]
public class LoginHistoryDTO : BaseDTO
{
    public int UserId { get; set; }
    public virtual UserDTO User { get; set; } = default!;

    public string? OTPCode { get; set; }
    public DateTime? OTPExpireAt { get; set; }
    public string? AuthToken { get; set; }
    public string? LoginIP { get; set; }
    public DateTime? LoggedOutAt { get; set; }
}
