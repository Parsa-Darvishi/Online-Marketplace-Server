namespace OnlineMarketplace.Api.Extentions;

public class CurrentUser(int userId, string fullName, List<string> claims)
{
    public int UserId { get; } = userId;
    public string? FullName { get; set; } = fullName;
    public List<string> Claims { get; } = claims;
}
