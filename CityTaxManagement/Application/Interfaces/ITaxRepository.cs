using CityTaxManagement.Application.Models;
using CityTaxManagement.Infrastructure.Persistence.Entities;
using System.Linq.Expressions;

namespace CityTaxManagement.Application.Interfaces;

public interface ITaxRepository
{
    Task<int> AddAsync(TaxScheduleDomain taxSchedule);

    Task<TaxScheduleDomain[]> GetAllAsync(Expression<Func<TaxScheduleEntity, bool>>? filter = null);

    Task<TaxScheduleDomain?> GetByIdAsync(int id);

    Task<TaxScheduleDomain> UpdateAsync(TaxScheduleDomain taxSchedule);

    Task<bool> DeleteAsync(int id);

    Task<string[]> GetAllCitiesAsync();
}
