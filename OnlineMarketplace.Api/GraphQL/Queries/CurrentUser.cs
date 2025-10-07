using HotChocolate.Authorization;
using OnlineMarketplace.Api.Extentions;

namespace OnlineMarketplace.Api.GraphQL.Queries;

[QueryType]
public  class CurrentUserQuery
{
    [Authorize]
    public  CurrentUser GetCurrentUser(
        [CurrentUserGlobalState] CurrentUser currentUser)
    {
        return currentUser;
    }
}
