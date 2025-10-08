using AutoMapper.Extensions.ExpressionMapping;
using HotChocolate.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using OnlineMarketplace.Api.AutoMapperProfiles;
using OnlineMarketplace.Api.Extentions;
using OnlineMarketplace.Application.Extentions;
using OnlineMarketplace.DataAccess.Extentions;
using OnlineMarketplace.Helpers.Errors;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpContextAccessor();

builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddExpressionMapping();
}
    , typeof(AutoMapperProfile).Assembly);

var server = builder.Configuration.GetConnectionString("Server");
var database = builder.Configuration.GetConnectionString("Database");

var connectionString = $"Server={server};Database={database};User Id=oms;Password=Notrika@developer;TrustServerCertificate=True";

builder.Services
    .RegisterApplicationLayer()
    .RegisterDataAccessLayer(connectionString);


builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(
        option =>
            option.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateLifetime = false,
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(builder.Configuration["jwt:key"] ?? "")
                ),
                //ClockSkew = TimeSpan.Zero
            }
    );

builder.Services.AddAuthorization();


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.AllowAnyOrigin()
          .AllowAnyHeader()
          .AllowAnyMethod();

    });
});

builder.Services
    .AddGraphQLServer()
    .AddAuthorization()
    .RegisterGraphQlConventionns()
     .AddErrorFilter<GraphQLErrorFilter>()
    .AddHttpRequestInterceptor<HttpRequestInterceptor>()
#if !DEBUG
    .DisableIntrospection(builder.Environment.IsProduction())
#endif
    ;

var app = builder.Build();

app.UseCors("AllowFrontend");

app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.MapGraphQL()
#if !DEBUG
    .WithOptions(new GraphQLServerOptions { Tool = { Enable = builder.Environment.IsDevelopment() } })
#endif
    ;

app.Run();
