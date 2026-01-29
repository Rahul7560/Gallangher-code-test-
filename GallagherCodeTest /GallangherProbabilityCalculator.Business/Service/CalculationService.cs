using GallangherProbabilityCalculator.Business.DTOs;
using GallangherProbabilityCalculator.Business.Enum;

namespace GallangherProbabilityCalculator.Business.Service;

public class CalculationService : ICalculationService
{
    public CalculationService()
    {
        
    }

    public async Task<double> CalculateProbabilityAsync(CalculationRequest request)
    {
        try
        {
            double prob = 0;

            if (request.calulationMethod == CalulationMethod.CombinedWith)
            {
                prob = request.probA * request.probB;
            }
            else if (request.calulationMethod == CalulationMethod.Either)
            {
                prob = request.probA + request.probB - (request.probA * request.probB);
            }
            else
            {
                throw new ArgumentException("Invalid calculation method");
            }
            

            return await Task.FromResult(prob);
        }
        catch (Exception)
        {
            throw;
        }
    }

    //Function without Aysnc as it's better to use there is not db call or load for calculation
    public double CalculateProbability(CalculationRequest request)
    {
        try
        {
            
            double prob = 0;

            if (request.calulationMethod == CalulationMethod.CombinedWith)
            {
                prob = request.probA * request.probB;
            }
            else if (request.calulationMethod == CalulationMethod.Either)
            {
                prob = request.probA + request.probB - (request.probA * request.probB);
            }
            else
            {
                throw new ArgumentException("Invalid calculation method");
            }


            return prob;
        }
        catch (Exception)
        {
            throw;
        }
    }
    
    
}