using LoveCalculator.Models;

namespace LoveCalculator.Services
{
    public interface ILoveCalculatorService
    {
        /// <summary>
        /// Calculates a deterministic score (0-100) for the pair of names and stores the result.
        /// </summary>
        Task<LoveResult> CalculateAsync(string nameA, string nameB);
    }
}
