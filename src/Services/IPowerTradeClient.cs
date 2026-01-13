using Axpo;

namespace AXPO_ETRMCodingChallenge_AlvaroGrafia.src.Services
{
    public interface IPowerTradeClient
    {
        /// <summary>
        /// Retrieves the power trades for a given trading day from the external system.
        /// </summary>
        /// <param name="date">Trading day for which the trades should be retrieved</param>
        /// <returns>The task result contains a collection of <see cref="PowerTrade"/> 
        /// objects for the specified trading day.</returns>
        Task<IEnumerable<PowerTrade>> GetTradesAsync(DateTime date);
    }
}
