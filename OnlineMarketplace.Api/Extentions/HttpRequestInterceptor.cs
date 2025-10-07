using HotChocolate.AspNetCore;
using HotChocolate.Execution;
using System.Security.Claims;

namespace OnlineMarketplace.Api.Extentions;

public class HttpRequestInterceptor : DefaultHttpRequestInterceptor
{
    public override ValueTask OnCreateAsync(HttpContext context,
        IRequestExecutor requestExecutor, OperationRequestBuilder requestBuilder,
        CancellationToken cancellationToken)
    {
        var claims = context.User.Claims.Select(x => $"{x.Type} : {x.Value}").ToList();
        string fullName = context.User.FindFirstValue(ClaimTypes.Name) ?? "";

        string? idValue = context.User.FindFirst(ClaimTypes.Sid)?.Value
                         ?? context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                         ?? context.User.FindFirst("sub")?.Value;

        int userId = 0;
        if (!string.IsNullOrEmpty(idValue) && int.TryParse(idValue, out int parsed))
        {
            userId = parsed;
        }

        requestBuilder.SetGlobalState("CurrentUser",
            new CurrentUser
            {
                UserId = userId,
                FullName = fullName,
                Claims = claims
            });

        return base.OnCreateAsync(context, requestExecutor, requestBuilder, cancellationToken);
    }
}


public class CurrentUserGlobalStateAttribute : GlobalStateAttribute
{
    public CurrentUserGlobalStateAttribute() : base("CurrentUser")
    {
    }
}
