using GallangherProbabilityCalculator.Business.DTOs;

namespace GallangherProbabilityCalculator.Business.Service;

public interface ICalculationService
{
    Task<double> CalculateProbabilityAsync(CalculationRequest request);
    double CalculateProbability(CalculationRequest  request);


}