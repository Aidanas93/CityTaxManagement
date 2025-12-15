namespace CityTaxManagement.Application.Models;

public record TaxScheduleDomain
{
    public required int Id { get; init; }

    public required string City { get; init; }

    public required TaxType Type { get; init; }

    public required decimal Percentage { get; init; }

    public required DateTime Start { get; init; }

    public required DateTime End { get; init; }
}
