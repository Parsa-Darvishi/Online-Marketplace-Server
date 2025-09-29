using OnlineMarketplace.Api.AutoMapperProfiles;
using OnlineMarketplace.Application.Extentions;
using OnlineMarketplace.DataAccess.Extentions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAutoMapper(cfg => { }
    , typeof(AutoMapperProfile).Assembly);

var server = builder.Configuration.GetConnectionString("Server");
var database = builder.Configuration.GetConnectionString("Database");

var connectionString = $"Server={server};Database={database};User Id=cios;Password=Notrika@developer;TrustServerCertificate=True";

builder.Services
    .RegisterApplicationLayer()
    .RegisterDataAccessLayer(connectionString);

var app = builder.Build();

app.Run();
