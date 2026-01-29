using GallangherProbabilityCalculator.Business.DTOs;
using GallangherProbabilityCalculator.Business.Service;
using Microsoft.AspNetCore.Mvc;

namespace GallangherProbabilityCalculator.Controller;

[ApiController]
[Route("[controller]")] 
public class ProbabilityCalculator : ControllerBase
{
    private readonly ILogger<ProbabilityCalculator> _logger;
    private readonly ICalculationService  _calculationService;

    public ProbabilityCalculator(ILogger<ProbabilityCalculator> logger, ICalculationService calculationService)
    {
        _logger = logger;
        _calculationService = calculationService;
    }
    
    
    [HttpPost("/probability")]
    public async Task<IActionResult>  CalculateProbability(CalculationRequest request)
    {

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            double result = await _calculationService.CalculateProbabilityAsync(request);
            string logLine = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss},{request.probA},{request.probB},{request.calulationMethod},{result}";

            string logFilePath = Path.Combine(Directory.GetCurrentDirectory(), "ProbabilityLog.txt");
            await System.IO.File.AppendAllTextAsync(logFilePath, logLine + Environment.NewLine);

            _logger.LogInformation("Calculation logged to file: {LogLine}", logLine);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            return BadRequest(ex);
        }
        
        
    }
    
}