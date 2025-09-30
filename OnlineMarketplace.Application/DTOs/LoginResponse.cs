namespace OnlineMarketplace.Application.DTOs;

public class LoginResponse : BaseDTO
{
    public bool Success { get; set; }
    public string? Token { get; set; }
    public string? Message { get; set; }
}
