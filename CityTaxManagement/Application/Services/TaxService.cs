using CityTaxManagement.Application.Exceptions;
using CityTaxManagement.Application.Interfaces;
using CityTaxManagement.Application.Models;

namespace CityTaxManagement.Application.Services;

public class TaxService(ITaxRepository taxRepository) : ITaxService
{
    public async Task<int> AddAsync(TaxScheduleDomain taxSchedule)
    {
        ValidateTaxScheduleDates(taxSchedule);
        await ValidateIfRuleExistsAsync(taxSchedule);
        return await taxRepository.AddAsync(taxSchedule);
    }

    public async Task<TaxScheduleDomain> UpdateAsync(TaxScheduleDomain taxSchedule)
    {
        ValidateTaxScheduleDates(taxSchedule);
        await ValidateIfTaxRuleRecordExistsAsync(taxSchedule.Id); try
        {
            return await taxRepository.UpdateAsync(taxSchedule);
        }
        catch (NotFoundException ex)
        {
            throw new ApplicationLayerNotFoundException(ex.Message);
        }
    }

    public async Task DeleteAsync(int id)
    {
        try
        {
            await taxRepository.DeleteAsync(id);
        }
        catch (NotFoundException ex)
        {
            throw new ApplicationLayerNotFoundException(ex.Message);
        }
    }

    public async Task<string[]> GetAllCitiesAsync() => await taxRepository.GetAllCitiesAsync();

    public async Task<TaxScheduleDomain[]> GetTaxRuleRangeByCityAsync(string city, DateTime start, DateTime end)
    {
        var taxRuleRangeByCity = await taxRepository.GetAllAsync(t => t.City == city && t.Start <= end && t.End >= start);
        if (taxRuleRangeByCity.Length == 0)
        {
            throw new ApplicationLayerNotFoundException($"Tax range for city {city} and range {start} - {end} doesn't exist.");
        }

        return [.. taxRuleRangeByCity.OrderBy(x => x.Type)];
    }

    public async Task<TaxScheduleDomain> GetTaxRuleByCityAsync(string city, DateTime date)
    {
        var taxRuleRangeByCity = await taxRepository.GetAllAsync(t => t.City == city && (t.Start <= date || t.End >= date));
        if (taxRuleRangeByCity.Length == 0)
        {
            throw new ApplicationLayerNotFoundException($"Tax for city {city} and date {date} doesn't exist.");
        }

        return taxRuleRangeByCity.OrderBy(x => x.Type).First();
    }

    public async Task<decimal> GetAverageTaxAsync(DateTime start, DateTime end)
    {
        var rules = await taxRepository.GetAllAsync(t => t.Start <= end && t.End >= start);
        if (rules.Length == 0)
        {
            return 0m;
        }

        return GetDailyRates(start, end, rules).Average();
    }

    private static void ValidateTaxScheduleDates(TaxScheduleDomain taxSchedule)
    {
        switch (taxSchedule.Type)
        {
            case TaxType.Daily:
                ValidateDailyTax(taxSchedule);
                break;
            case TaxType.Weekly:
                ValidateWeeklyTax(taxSchedule);
                break;
            case TaxType.Monthly:
                ValidateMonthly(taxSchedule);
                break;
            case TaxType.Yearly:
                ValidateYearly(taxSchedule);
                break;
            default:
                throw new ApplicationLayerException("Unknown tax type.");
        }
    }

    private static void ValidateDailyTax(TaxScheduleDomain taxSchedule)
    {
        if (taxSchedule.Start != taxSchedule.End)
        {
            throw new ApplicationLayerException($"Daily tax for the city {taxSchedule.City} must have the same start and end date.");
        }
    }

    private static void ValidateWeeklyTax(TaxScheduleDomain taxSchedule)
    {
        if (taxSchedule.Start.Year != taxSchedule.End.Year)
        {
            throw new ApplicationLayerException($"Weekly tax for the city {taxSchedule.City} cannot span multiple years.");
        }

        if (taxSchedule.Start.DayOfWeek != DayOfWeek.Monday)
        {
            throw new ApplicationLayerException($"Weekly tax for the city {taxSchedule.City} must start on Monday.");
        }

        if (taxSchedule.End.DayOfWeek != DayOfWeek.Sunday)
        {
            throw new ApplicationLayerException($"Weekly tax for the city {taxSchedule.City} must end on Sunday.");
        }

        if ((taxSchedule.End - taxSchedule.Start).TotalDays != 6)
        {
            throw new ApplicationLayerException($"Weekly tax for the city {taxSchedule.City} must cover exactly 7 days (Monday–Sunday).");
        }
    }

    private static void ValidateMonthly(TaxScheduleDomain taxSchedule)
    {
        if (taxSchedule.Start.Year != taxSchedule.End.Year)
        {
            throw new ApplicationLayerException($"Monthly tax for the city {taxSchedule.City} must be within the same year.");
        }
        if (taxSchedule.Start.Month != taxSchedule.End.Month)
        {
            throw new ApplicationLayerException($"Monthly tax for the city {taxSchedule.City} must be within the same month.");
        }

        int daysInMonth = DateTime.DaysInMonth(taxSchedule.Start.Year, taxSchedule.Start.Month);
        if (taxSchedule.Start.Day < 1 || taxSchedule.End.Day > daysInMonth)
        {
            throw new ApplicationLayerException($"Monthly tax for the city {taxSchedule.City} days must be between 1 and {daysInMonth} for the selected month.");
        }
    }

    private static void ValidateYearly(TaxScheduleDomain taxSchedule)
    {
        if (taxSchedule.Start.Year != taxSchedule.End.Year)
        {
            throw new ApplicationLayerException($"Yearly tax for the city {taxSchedule.City} must be within the same year.");
        }
    }

    private async Task ValidateIfRuleExistsAsync(TaxScheduleDomain taxSchedule)
    {
        var existingRules = await taxRepository.GetAllAsync(x => x.City == taxSchedule.City && x.Type == taxSchedule.Type && x.Start == taxSchedule.End && x.End == taxSchedule.Start);
        if (existingRules.Length != 0)
        {
            throw new ApplicationLayerException($"A tax rule for this city {taxSchedule.City}, type {taxSchedule.Type}, and date range {taxSchedule.Start} - {taxSchedule.End} already exists.");
        }
    }

    private async Task ValidateIfTaxRuleRecordExistsAsync(int id) =>
        _ = await taxRepository.GetByIdAsync(id) ?? throw new ApplicationLayerNotFoundException($"Requested tax rule with id {id} doesn't exist.");


    private static IEnumerable<decimal> GetDailyRates(DateTime start, DateTime end, TaxScheduleDomain[] rules)
    {
        for (var day = start.Date; day <= end.Date; day = day.AddDays(1))
        {
            yield return GetRateForDay(day, rules);
        }
    }

    private static decimal GetRateForDay(DateTime day, TaxScheduleDomain[] rules) =>
        GetRulesForDay(rules, TaxType.Daily, day)
        ?? GetRulesForDay(rules, TaxType.Weekly, day)
        ?? GetRulesForDay(rules, TaxType.Monthly, day)
        ?? GetRulesForDay(rules, TaxType.Yearly, day)
        ?? 0m;

    private static decimal? GetRulesForDay(TaxScheduleDomain[] rules, TaxType type, DateTime day)
    {
        var applicable = rules.Where(r => r.Type == type && r.Start <= day && r.End >= day).ToList();
        return applicable.Count != 0 ? applicable.Average(r => r.Percentage) : null;
    }
}
