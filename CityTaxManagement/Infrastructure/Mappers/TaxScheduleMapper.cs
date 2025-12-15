using CityTaxManagement.Application.Models;
using CityTaxManagement.Infrastructure.Persistence.Entities;

namespace CityTaxManagement.Infrastructure.Mappers;

public static class TaxScheduleMapper
{
    public static TaxScheduleDomain ToDomain(this TaxScheduleEntity entity) => new()
    {
        Id = entity.Id,
        City = entity.City,
        Type = entity.Type,
        Percentage = entity.Percentage,
        Start = entity.Start,
        End = entity.End
    };

    public static TaxScheduleEntity ToEntity(this TaxScheduleDomain domain) => new()
    {
        City = domain.City,
        Type = domain.Type,
        Percentage = domain.Percentage,
        Start = domain.Start,
        End = domain.End
    };
}
