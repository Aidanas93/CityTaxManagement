using CityTaxManagement.Application.Models;

namespace CityTaxManagement.Application.Interfaces;

public interface ITaxService
{
    Task<int> AddAsync(TaxScheduleDomain taxSchedule);

    Task<TaxScheduleDomain> UpdateAsync(TaxScheduleDomain taxSchedule);

    Task DeleteAsync(int id);

    Task<string[]> GetAllCitiesAsync();

    Task<TaxScheduleDomain[]> GetTaxRuleRangeByCityAsync(string city, DateTime start, DateTime end);

    Task<TaxScheduleDomain> GetTaxRuleByCityAsync(string city, DateTime date);

    Task<decimal> GetAverageTaxAsync(DateTime start, DateTime end);
}
