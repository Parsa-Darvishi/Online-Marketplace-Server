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
            .AddScoped<ITagService, TagService>()
            .AddScoped<IJwtService, JwtService>()
            .AddScoped<ICityService, CityService>()
            .AddScoped<IUserService, UserService>()
            .AddScoped<IUnitService, UnitService>()
            .AddScoped<IColorService, ColorService>()
            .AddScoped<IProductService, ProductService>()
            .AddScoped<IProvinceService, ProvinceService>()
            .AddScoped<IImageStorageService, ImageStorageService>()
            .AddScoped<IProductFeatureService, ProductFeatureService>()
            .AddScoped<IFeatureService,FeatureService>()
            .AddScoped<IProductCategoryService, ProductCategoryService>();

        return services;
    }
}
