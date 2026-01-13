using Axpo;
using AXPO_ETRMCodingChallenge_AlvaroGrafia.src.Models;

namespace AXPO_ETRMCodingChallenge_AlvaroGrafia.src.Services
{
    public interface IAggregationService
    {
        /// <summary>
        /// Async method which takes a list of PowerTrades, adds the volume of each one per period
        /// and converts them in a list of HourlyPowerPosition.
        /// </summary>
        /// <param name="date">Date to filter with if necessary</param>
        /// <param name="trades">List of PowerTrades for a given day</param>
        /// <returns>List of HourlyPowerPosition with the volumes aggregated</returns>
        Task<IEnumerable<HourlyPowerPosition>> AggregateAsync(DateTime date, IEnumerable<PowerTrade> trades);
    }
}
