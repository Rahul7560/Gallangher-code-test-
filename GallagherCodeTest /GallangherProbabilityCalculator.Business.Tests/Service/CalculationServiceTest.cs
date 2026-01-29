using System;
using System.Threading.Tasks;
using GallangherProbabilityCalculator.Business.DTOs;
using GallangherProbabilityCalculator.Business.Enum;
using GallangherProbabilityCalculator.Business.Service;
using Xunit;

namespace GallangherProbabilityCalculator.Business.Tests.Service;

public class CalculationServiceTest
{
    
    
    // Generated all unit cases using Co-piolt and verified the scenarios are correct  by manually 
    private readonly CalculationService _service;

    public CalculationServiceTest()
    {
        _service = new CalculationService();
    }

    #region Sync Method Tests

    [Fact]
    public void CalculateProbability_CombinedWith_ReturnsCorrectResult()
    {
        var request = new CalculationRequest
        {
            probA = 0.5,
            probB = 0.5,
            calulationMethod = CalulationMethod.CombinedWith
        };

        var result = _service.CalculateProbability(request);

        Assert.Equal(0.25, result);
    }

    [Fact]
    public void CalculateProbability_Either_ReturnsCorrectResult()
    {
        var request = new CalculationRequest
        {
            probA = 0.5,
            probB = 0.5,
            calulationMethod = CalulationMethod.Either
        };

        var result = _service.CalculateProbability(request);

        Assert.Equal(0.75, result);
    }

    [Fact]
    public void CalculateProbability_InvalidMethod_ThrowsArgumentException()
    {
        var request = new CalculationRequest
        {
            probA = 0.5,
            probB = 0.5,
            calulationMethod = (CalulationMethod)99 
        };

        Assert.Throws<ArgumentException>(() => _service.CalculateProbability(request));
    }

    #endregion

    #region Async Method Tests

    [Fact]
    public async Task CalculateProbabilityAsync_CombinedWith_ReturnsCorrectResult()
    {
        var request = new CalculationRequest
        {
            probA = 0.6,
            probB = 0.5,
            calulationMethod = CalulationMethod.CombinedWith
        };

        var result = await _service.CalculateProbabilityAsync(request);

        Assert.Equal(0.3, result, 3); 
    }

    [Fact]
    public async Task CalculateProbabilityAsync_Either_ReturnsCorrectResult()
    {
        var request = new CalculationRequest
        {
            probA = 0.6,
            probB = 0.5,
            calulationMethod = CalulationMethod.Either
        };

        var result = await _service.CalculateProbabilityAsync(request);

        Assert.Equal(0.8, result, 3); 
    }

    [Fact]
    public async Task CalculateProbabilityAsync_InvalidMethod_ThrowsArgumentException()
    {
        var request = new CalculationRequest
        {
            probA = 0.6,
            probB = 0.5,
            calulationMethod = (CalulationMethod)99
        };

        await Assert.ThrowsAsync<ArgumentException>(async () =>
        {
            await _service.CalculateProbabilityAsync(request);
        });
    }

    #endregion
}
