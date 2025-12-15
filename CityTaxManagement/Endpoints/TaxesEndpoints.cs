using CityTaxManagement.Application.Interfaces;
using CityTaxManagement.Application.Models;
using Microsoft.AspNetCore.Authorization;

namespace CityTaxManagement.Endpoints;

public static class TaxesEndpoints
{
    public static void MapTaxesEndpoints(this WebApplication app)
    {
        app.MapPost("/taxes", [Authorize(Roles = "Admin")] async (TaxScheduleDomain taxSchedule, ITaxService taxService) =>
        {
            var result = await taxService.AddAsync(taxSchedule);
            return Results.Created($"/taxes/{result}", result);
        });

        app.MapPut("/taxes", [Authorize(Roles = "Admin")] async (TaxScheduleDomain taxSchedule, ITaxService taxService) =>
        {
            var updatedTaxes = await taxService.UpdateAsync(taxSchedule);
            return Results.Ok(updatedTaxes);
        });

        app.MapDelete("/taxes/{id}", [Authorize(Roles = "Admin")] async (int id, ITaxService taxService) =>
        {
            await taxService.DeleteAsync(id);
            return Results.Ok();
        });

        app.MapGet("/taxes/{city}/range", async (string city, DateTime start, DateTime end, ITaxService taxService) =>
        {
            var taxes = await taxService.GetTaxRuleRangeByCityAsync(city, start, end);
            return Results.Ok(taxes);
        });

        app.MapGet("/taxes/{city}/date", async (string city, DateTime date, ITaxService taxService) =>
        {
            var tax = await taxService.GetTaxRuleByCityAsync(city, date);
            return Results.Ok(tax);
        });

        app.MapGet("/taxes/average", async (DateTime start, DateTime end, ITaxService taxService) =>
        {
            var avg = await taxService.GetAverageTaxAsync(start, end);
            return Results.Ok(avg);
        });
    }
}
