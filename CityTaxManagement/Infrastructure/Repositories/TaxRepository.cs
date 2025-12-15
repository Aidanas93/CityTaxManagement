using CityTaxManagement.Application.Exceptions;
using CityTaxManagement.Application.Interfaces;
using CityTaxManagement.Application.Models;
using CityTaxManagement.Infrastructure.Mappers;
using CityTaxManagement.Infrastructure.Persistence;
using CityTaxManagement.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace CityTaxManagement.Infrastructure.Repositories;

public class TaxRepository(CityTaxManagementDbContext dbContext) : ITaxRepository
{
    public async Task<int> AddAsync(TaxScheduleDomain taxSchedule)
    {
        var entity = taxSchedule.ToEntity();
        await dbContext.TaxSchedules.AddAsync(entity);
        await dbContext.SaveChangesAsync();
        return entity.ToDomain().Id;
    }

    public async Task<TaxScheduleDomain[]> GetAllAsync(Expression<Func<TaxScheduleEntity, bool>>? filter = null)
    {
        IQueryable<TaxScheduleEntity> query = dbContext.TaxSchedules;

        if (filter != null)
        {
            query = query.Where(filter);
        }

        var entities = await query.ToListAsync();
        return [.. entities.Select(e => e.ToDomain())];
    }

    public async Task<TaxScheduleDomain> UpdateAsync(TaxScheduleDomain taxSchedule)
    {
        var entity = await dbContext.TaxSchedules.FindAsync(taxSchedule.Id) ?? throw new NotFoundException($"Tax rule with id {taxSchedule.Id} not found.");
        entity.City = taxSchedule.City;
        entity.Type = taxSchedule.Type;
        entity.Percentage = taxSchedule.Percentage;
        entity.Start = taxSchedule.Start;
        entity.End = taxSchedule.End;
        dbContext.TaxSchedules.Update(entity);
        await dbContext.SaveChangesAsync();
        return entity.ToDomain();
    }

    public async Task<TaxScheduleDomain?> GetByIdAsync(int id)
    {
        var entity = await dbContext.TaxSchedules.FindAsync(id);
        if (entity == null)
        {
            return null;
        }

        return entity.ToDomain();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await dbContext.TaxSchedules.FindAsync(id) ?? throw new NotFoundException($"Tax rule with id {id} not found.");
        dbContext.TaxSchedules.Remove(entity);
        await dbContext.SaveChangesAsync();
        return true;
    }

    public async Task<string[]> GetAllCitiesAsync() =>
        [.. await dbContext.TaxSchedules
            .Select(t => t.City)
            .Distinct()
            .ToListAsync()];
}
