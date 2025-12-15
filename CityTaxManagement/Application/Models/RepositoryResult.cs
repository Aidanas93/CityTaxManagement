namespace CityTaxManagement.Application.Models;

public enum RepositoryResultStatus
{
    Success,
    NotFound,
    Error
}

public class RepositoryResult<T>
{
    public RepositoryResultStatus Status { get; init; }

    public T? Value { get; init; }

    public string? ErrorMessage { get; init; }
}