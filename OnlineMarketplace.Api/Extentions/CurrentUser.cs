 namespace OnlineMarketplace.Api.Extentions;

public class CurrentUser
{
    public int UserId { get; set; }
    public string? FullName { get; set; }
    public List<string> Claims { get; set; } = new();

    public CurrentUser()
    {
    }

    public CurrentUser(int userId, string fullName, List<string> claims)
    {
        UserId = userId;
        FullName = fullName;
        Claims = claims;
    }
} 