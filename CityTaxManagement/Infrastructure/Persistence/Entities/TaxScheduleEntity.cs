using CityTaxManagement.Application.Models;

namespace CityTaxManagement.Infrastructure.Persistence.Entities;

public record TaxScheduleEntity
{
    public int Id { get; set; }
    public required string City { get; set; }
    public required TaxType Type { get; set; }
    public required decimal Percentage { get; set; }
    public required DateTime Start { get; set; }
    public required DateTime End { get; set; }
}
