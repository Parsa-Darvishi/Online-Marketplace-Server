using Microsoft.Extensions.DependencyInjection;
using OnlineMarketplace.Application.Interfaces;
using OnlineMarketplace.Application.Services;

namespace OnlineMarketplace.Application.Extentions;

public static class ApplicationRegisterServices
{
    public static IServiceCollection RegisterApplicationLayer(
        this IServiceCollection services)
    {
        services
            .AddScoped<ICityService, CityService>()
            .AddScoped<IProvinceService, ProvinceService>();

        return services;
    }
}
