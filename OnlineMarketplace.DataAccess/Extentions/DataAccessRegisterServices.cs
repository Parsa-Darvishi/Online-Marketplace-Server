using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OnlineMarketplace.DataAccess.Context;
using OnlineMarketplace.DataAccess.Interfaces;
using OnlineMarketplace.DataAccess.Repositories;

namespace OnlineMarketplace.DataAccess.Extentions;

public static class DataAccessRegisterServices
{
    public static IServiceCollection RegisterDataAccessLayer(
        this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(connectionString,
            o => o.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery))
            /*.UseLazyLoadingProxies()*/);

        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

        return services;
    }
}
