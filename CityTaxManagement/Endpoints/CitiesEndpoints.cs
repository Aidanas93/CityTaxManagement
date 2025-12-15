using CityTaxManagement.Application.Interfaces;

namespace CityTaxManagement.Endpoints;

public static class CitiesEndpoints
{
    public static void MapCitiesEndpoints(this WebApplication app)
    {
        app.MapGet("/cities", async (ITaxService taxService) =>
        {
            var cities = await taxService.GetAllCitiesAsync();
            return Results.Ok(cities);
        });
    }
}
