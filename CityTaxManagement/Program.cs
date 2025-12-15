using CityTaxManagement.Application.Interfaces;
using CityTaxManagement.Application.Services;
using CityTaxManagement.Endpoints;
using CityTaxManagement.Infrastructure.Persistence;
using CityTaxManagement.Infrastructure.Repositories;
using CityTaxManagement.Middleware;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using static CityTaxManagement.Infrastructure.Persistence.CityTaxManagementDbContext;

var builder = WebApplication.CreateBuilder(args);
ConfigureServices(builder);
var app = builder.Build();
ConfigurePipeline(app);
if (app.Environment.IsDevelopment())
{
    await SeedDatabaseAsync(app);
}

app.Run();

static void ConfigureServices(WebApplicationBuilder builder)
{
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();
    builder.Services.AddAuthorization();
    builder.Services.AddAuthentication("FakeScheme").AddScheme<AuthenticationSchemeOptions, FakeAuthHandler>("FakeScheme", options => { });
    builder.Services.AddScoped<ITaxRepository, TaxRepository>();
    builder.Services.AddScoped<ITaxService, TaxService>();
    builder.Services.AddDbContext<CityTaxManagementDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("PostgreSqlConnection")));
}

static void ConfigurePipeline(WebApplication app)
{
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseHttpsRedirection();
    app.UseMiddleware<ExceptionHandlingMiddleware>();
    app.UseMiddleware<FakeAuthenticationMiddleware>();
    app.UseAuthorization();
    app.MapTaxesEndpoints();
    app.MapCitiesEndpoints();
}

static async Task SeedDatabaseAsync(WebApplication app) => await DatabaseSeeder.SeedAsync(app.Services);