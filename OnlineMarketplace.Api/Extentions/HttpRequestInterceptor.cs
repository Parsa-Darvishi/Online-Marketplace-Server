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
        _ = int.TryParse(context.User.FindFirst(ClaimTypes.Sid)?.Value, out int userId);
        string fullName = context.User.FindFirstValue(ClaimTypes.Name) ?? "";

        //int? companyId = null;

        //var userData = context.User.FindFirstValue(ClaimTypes.UserData);

        //if (userData is not null and not "")
        //{
        //    companyId = int.Parse(userData);
        //}



        requestBuilder.SetGlobalState("CurrentUser",
            new CurrentUser(userId, fullName,
                context.User.Claims.Select(x => $"{x.Type} : {x.Value}").ToList())
            );

        return base.OnCreateAsync(context, requestExecutor, requestBuilder,
            cancellationToken);
    }
}
public class CurrentUserGlobalStateAttribute : GlobalStateAttribute
{
    public CurrentUserGlobalStateAttribute() : base("CurrentUser")
    {
    }
}
