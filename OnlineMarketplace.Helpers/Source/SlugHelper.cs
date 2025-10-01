namespace OnlineMarketplace.Helpers.Source;

public static class SlugHelper
{    
    public static string GenerateSlug(string name)
    {
        var slug = name.Trim().ToLower();
        slug = slug.Replace(" ", "_");
        return slug;
    }
}
