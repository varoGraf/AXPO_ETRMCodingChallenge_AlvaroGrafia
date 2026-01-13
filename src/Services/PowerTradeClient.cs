using Axpo;

namespace AXPO_ETRMCodingChallenge_AlvaroGrafia.src.Services
{
    public class PowerTradeClient : IPowerTradeClient
    {
        private readonly ILogger<PowerTradeClient> _logger;
        public PowerTradeClient(ILogger<PowerTradeClient> logger) 
        {
            _logger = logger;
        }

        public async Task<IEnumerable<PowerTrade>> GetTradesAsync(DateTime date)
        {
            try 
            {
                _logger.LogInformation("Retrieving power trades for date {Date}", date.ToString("yyyy-MM-dd"));

                //Calling external system PowerService
                var service = new PowerService();
                var trades = await service.GetTradesAsync(date);
                
                _logger.LogInformation("Retrieved {Count} power trades for date {Date}", trades?.Count() ?? 0, date.ToString("yyyy-MM-dd"));

                return trades ?? Enumerable.Empty<PowerTrade>();

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve power trades for date {Date}", date.ToString("yyyy-MM-dd"));
                throw;
            }

            
        }

    }
}
