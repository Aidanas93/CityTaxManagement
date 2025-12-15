using CityTaxManagement.Application.Interfaces;
using CityTaxManagement.Application.Models;
using CityTaxManagement.Application.Services;
using CityTaxManagement.Infrastructure.Persistence.Entities;
using FluentAssertions;
using Moq;
using System.Linq.Expressions;
using Xunit;

namespace CityTaxManagement.Tests;

public class TaxServiceTests
{
    private readonly Mock<ITaxRepository> taxRepositoryMock;
    private readonly TaxService taxService;

    public TaxServiceTests()
    {
        taxRepositoryMock = new Mock<ITaxRepository>();
        taxService = new TaxService(taxRepositoryMock.Object);
    }

    [Fact]
    public async Task AddAsync_ValidDailyTax_ShouldCallRepository()
    {
        // Arrange
        var date = new DateTime(2025, 1, 1);
        var tax = new TaxScheduleDomain
        {
            Id = 1,
            Percentage = 3.2m,
            City = "Vilnius",
            Type = TaxType.Daily,
            Start = date,
            End = date
        };

        taxRepositoryMock
            .Setup(r => r.GetAllAsync(It.IsAny<Expression<Func<TaxScheduleEntity, bool>>>()))
            .ReturnsAsync([]); taxRepositoryMock.Setup(r => r.AddAsync(tax)).ReturnsAsync(1);

        // Act
        var result = await taxService.AddAsync(tax);

        // Assert
        result.Should().Be(1);
        taxRepositoryMock.Verify(r => r.AddAsync(tax), Times.Once);
    }

    [Fact]
    public async Task AddAsync_DailyTaxWithDifferentStartEnd_ShouldThrow()
    {
        // Arrange
        var tax = new TaxScheduleDomain
        {
            Id = 1,
            Percentage = 3.2m,
            City = "Vilnius",
            Type = TaxType.Daily,
            Start = new DateTime(2025, 1, 1),
            End = new DateTime(2025, 1, 2)
        };

        // Act
        Func<Task> act = () => taxService.AddAsync(tax);

        // Assert
        await act.Should().ThrowAsync<Exception>().WithMessage("*Daily tax*");
        taxRepositoryMock.Verify(r => r.AddAsync(It.IsAny<TaxScheduleDomain>()), Times.Never);
    }

    [Fact]
    public async Task AddAsync_WeeklyTax_NotStartingMonday_ShouldThrow()
    {
        // Arrange
        var tax = new TaxScheduleDomain
        {
            Id = 1,
            Percentage = 3.2m,
            City = "Vilnius",
            Type = TaxType.Weekly,
            Start = new DateTime(2025, 1, 7),
            End = new DateTime(2025, 1, 12)
        };

        // Act
        Func<Task> act = () => taxService.AddAsync(tax);

        // Assert
        await act.Should().ThrowAsync<Exception>()
            .WithMessage("*must start on Monday*");
    }

    [Fact]
    public async Task AddAsync_MonthlyTax_DifferentMonth_ShouldThrow()
    {
        // Arrange
        var tax = new TaxScheduleDomain
        {
            Id = 1,
            Percentage = 3.2m,
            City = "Vilnius",
            Type = TaxType.Monthly,
            Start = new DateTime(2025, 1, 1),
            End = new DateTime(2025, 2, 28)
        };

        // Act
        Func<Task> act = () => taxService.AddAsync(tax);

        // Assert
        await act.Should().ThrowAsync<Exception>()
            .WithMessage("*must be within the same month*");
    }

    [Fact]
    public async Task AddAsync_YearlyTax_DifferentYear_ShouldThrow()
    {
        // Arrange
        var tax = new TaxScheduleDomain
        {
            Id = 1,
            Percentage = 3.2m,
            City = "Vilnius",
            Type = TaxType.Yearly,
            Start = new DateTime(2025, 1, 1),
            End = new DateTime(2026, 12, 31)
        };

        // Act
        Func<Task> act = () => taxService.AddAsync(tax);

        // Assert
        await act.Should().ThrowAsync<Exception>()
            .WithMessage("*must be within the same year*");
    }

    [Fact]
    public async Task AddAsync_WhenRuleAlreadyExists_ShouldThrow()
    {
        // Arrange
        var date = new DateTime(2025, 1, 1);
        var tax = new TaxScheduleDomain
        {
            Id = 1,
            Percentage = 3.2m,
            City = "Vilnius",
            Type = TaxType.Daily,
            Start = date,
            End = date
        };

        // Act
        taxRepositoryMock
            .Setup(r => r.GetAllAsync(It.IsAny<Expression<Func<TaxScheduleEntity, bool>>>()))
            .ReturnsAsync([tax]);

        Func<Task> act = () => taxService.AddAsync(tax);

        // Assert
        await act.Should().ThrowAsync<Exception>().WithMessage("*already exists*");
        taxRepositoryMock.Verify(r => r.AddAsync(It.IsAny<TaxScheduleDomain>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_ValidTax_ShouldCallRepository()
    {
        // Arrange
        var tax = new TaxScheduleDomain
        {
            Id = 1,
            Percentage = 3.2m,
            City = "Vilnius",
            Type = TaxType.Daily,
            Start = new DateTime(2025, 1, 1),
            End = new DateTime(2025, 1, 1)
        };

        taxRepositoryMock.Setup(r => r.GetByIdAsync(tax.Id)).ReturnsAsync(tax);
        taxRepositoryMock.Setup(r => r.UpdateAsync(tax)).ReturnsAsync(tax);

        // Act
        var result = await taxService.UpdateAsync(tax);

        // Assert
        result.Should().Be(tax);
        taxRepositoryMock.Verify(r => r.UpdateAsync(tax), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_DailyTaxWithDifferentStartEnd_ShouldThrow()
    {
        // Arrange
        var tax = new TaxScheduleDomain
        {
            Id = 1,
            Percentage = 3.2m,
            City = "Vilnius",
            Type = TaxType.Daily,
            Start = new DateTime(2025, 1, 1),
            End = new DateTime(2025, 1, 2)
        };

        // Act
        Func<Task> act = () => taxService.UpdateAsync(tax);

        // Assert
        await act.Should().ThrowAsync<Exception>().WithMessage("*Daily tax*");
        taxRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<TaxScheduleDomain>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_NonExistentRecord_ShouldThrow()
    {
        // Arrange
        var tax = new TaxScheduleDomain
        {
            Id = 66666,
            Percentage = 3.2m,
            City = "Vilnius",
            Type = TaxType.Daily,
            Start = new DateTime(2025, 1, 1),
            End = new DateTime(2025, 1, 1)
        };

        taxRepositoryMock.Setup(r => r.GetByIdAsync(tax.Id)).ReturnsAsync((TaxScheduleDomain)null!);

        // Act
        Func<Task> act = () => taxService.UpdateAsync(tax);

        // Assert
        await act.Should().ThrowAsync<Exception>().WithMessage("*doesn't exist*");
        taxRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<TaxScheduleDomain>()), Times.Never);
    }

    [Fact]
    public async Task GetTaxRuleRangeByCityAsync_ValidRange_ShouldReturnOrderedRules()
    {
        // Arrange
        var city = "Vilnius";
        var start = new DateTime(2025, 1, 1);
        var end = new DateTime(2025, 1, 7);

        var taxRules = new[]
        {
            new TaxScheduleDomain { Id = 1, Percentage = 3.2m, City = city, Type = TaxType.Monthly, Start = start, End = end },
            new TaxScheduleDomain { Id = 2, Percentage = 3.2m, City = city, Type = TaxType.Daily, Start = start, End = start }
        };

        taxRepositoryMock.Setup(r => r.GetAllAsync(It.IsAny<System.Linq.Expressions.Expression<Func<TaxScheduleEntity, bool>>>()))
                 .ReturnsAsync(taxRules);

        // Act
        var result = await taxService.GetTaxRuleRangeByCityAsync(city, start, end);

        // Assert
        result.Should().HaveCount(2);
        result[0].Type.Should().Be(TaxType.Daily);
        result[1].Type.Should().Be(TaxType.Monthly);
    }

    [Fact]
    public async Task GetTaxRuleRangeByCityAsync_NoRules_ShouldThrowException()
    {
        // Arrange
        var city = "Berlin";
        var start = new DateTime(2025, 1, 1);
        var end = new DateTime(2025, 1, 7);

        taxRepositoryMock.Setup(r => r.GetAllAsync(It.IsAny<Expression<Func<TaxScheduleEntity, bool>>>())).ReturnsAsync([]);

        // Act
        Func<Task> act = () => taxService.GetTaxRuleRangeByCityAsync(city, start, end);

        // Assert
        await act.Should().ThrowAsync<Exception>().WithMessage($"Tax range for city {city} and range {start} - {end}*");
    }

    [Fact]
    public async Task GetTaxRuleByCityAsync_ValidDate_ShouldReturnFirstOrderedByType()
    {
        // Arrange
        var city = "Vilnius";
        var date = new DateTime(2025, 1, 5);

        var taxRules = new[]
        {
            new TaxScheduleDomain {Id = 1, Percentage = 3.2m, City = city, Type = TaxType.Monthly, Start = date.AddDays(-2), End = date.AddDays(2) },
            new TaxScheduleDomain {Id = 2, Percentage = 3.2m, City = city, Type = TaxType.Daily, Start = date, End = date }
         };

        taxRepositoryMock.Setup(r => r.GetAllAsync(It.IsAny<Expression<Func<TaxScheduleEntity, bool>>>())).ReturnsAsync(taxRules);

        // Act
        var result = await taxService.GetTaxRuleByCityAsync(city, date);

        // Assert
        result.Type.Should().Be(TaxType.Daily);
    }

    [Fact]
    public async Task GetTaxRuleByCityAsync_NoRules_ShouldThrowException()
    {
        // Arrange
        var city = "Vilnius";
        var date = new DateTime(2025, 1, 5);

        taxRepositoryMock.Setup(r => r.GetAllAsync(It.IsAny<Expression<Func<TaxScheduleEntity, bool>>>())).ReturnsAsync([]);

        // Act
        Func<Task> act = () => taxService.GetTaxRuleByCityAsync(city, date);

        // Assert
        await act.Should().ThrowAsync<Exception>().WithMessage($"Tax for city {city} and date {date}*");
    }

    [Fact]
    public async Task GetAverageTaxAsync_ShouldReturnCorrectAverage()
    {
        // Arrange
        var start = new DateTime(2024, 6, 1);
        var end = new DateTime(2024, 9, 1);

        var taxRules = new[]
        {
            new TaxScheduleDomain { Id = 1, City = "Kaunas", Type = TaxType.Yearly, Start = new DateTime(2024, 1, 1), End = new DateTime(2024, 12, 31), Percentage = 3.3m },
            new TaxScheduleDomain { Id = 2, City = "Kaunas", Type = TaxType.Monthly, Start = new DateTime(2024, 6, 1), End = new DateTime(2024, 6, 30), Percentage = 5m },
            new TaxScheduleDomain { Id = 3, City = "Kaunas", Type = TaxType.Monthly, Start = new DateTime(2024, 7, 1), End = new DateTime(2024, 7, 31), Percentage = 4m },
            new TaxScheduleDomain { Id = 4, City = "Kaunas", Type = TaxType.Monthly, Start = new DateTime(2024, 8, 1), End = new DateTime(2024, 8, 31), Percentage = 6m },
            new TaxScheduleDomain { Id = 5, City = "Kaunas", Type = TaxType.Weekly, Start = new DateTime(2024, 2, 9), End = new DateTime(2024, 2, 15), Percentage = 2.5m },
            new TaxScheduleDomain { Id = 6, City = "Kaunas", Type = TaxType.Weekly, Start = new DateTime(2024, 3, 2), End = new DateTime(2024, 3, 8), Percentage = 2.5m },
            new TaxScheduleDomain { Id = 7, City = "Kaunas", Type = TaxType.Daily, Start = new DateTime(2024, 6, 1), End = new DateTime(2024, 6, 1), Percentage = 1.5m },
            new TaxScheduleDomain { Id = 8, City = "Kaunas", Type = TaxType.Daily, Start = new DateTime(2024, 10, 23), End = new DateTime(2024, 10, 23), Percentage = 1.2m }
        };

        taxRepositoryMock.Setup(r => r.GetAllAsync(It.IsAny<System.Linq.Expressions.Expression<Func<TaxScheduleEntity, bool>>>())).ReturnsAsync(taxRules);

        // Act
        var average = await taxService.GetAverageTaxAsync(start, end);

        // Assert
        average.Should().BeApproximately(4.94m, 0.01m);
    }
}
