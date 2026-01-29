using System.ComponentModel.DataAnnotations;
using GallangherProbabilityCalculator.Business.Enum;

namespace GallangherProbabilityCalculator.Business.DTOs;

public class CalculationRequest
{
    [Required]
    [Range(0,1,ErrorMessage = "Probability must be between 0 and 1")]
    public double probA {get; set;}
    [Required]
    [Range(0,1,ErrorMessage = "Probability must be between 0 and 1")]
    public double probB {get; set;}
    [Required]
    [EnumDataType(typeof(CalulationMethod), ErrorMessage = "Invalid calculation method")]
    public CalulationMethod  calulationMethod {get; set;}
}