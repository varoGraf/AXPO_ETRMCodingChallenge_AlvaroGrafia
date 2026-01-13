using Axpo;
using AXPO_ETRMCodingChallenge_AlvaroGrafia.src.Models;

namespace AXPO_ETRMCodingChallenge_AlvaroGrafia.src.Services
{
    internal class AggregationService : IAggregationService
    {
        private readonly ILogger<AggregationService> _logger;
        public AggregationService(ILogger<AggregationService> logger) 
        {
            _logger = logger;
        }

        public async Task<IEnumerable<HourlyPowerPosition>> AggregateAsync(DateTime date, IEnumerable<PowerTrade> trades)
        {
            _logger.LogInformation("Starting aggregation for trading day {Date}", date.ToString("yyyy-MM-dd"));
            _logger.LogInformation("{Count} trades received for aggregation", trades.Count());

            //Creation of dictionary
            var hourlyVolumes = new Dictionary<int, double>();

            //Inizialization of hours from 0 to 23
            for (int i = 0; i < 24; i++) 
            {
                hourlyVolumes[i] = 0.0;
            }

            //Adding all volumes from the periods of all trades
            foreach (var trade in trades) 
            {
                foreach (var period in trade.Periods)
                {
                    //Converting the period (1-24) to hours (0-23)
                    //Being period 1 the hour 23
                    //i.e. (1+22)%24 = 23
                    int hour = (period.Period + 22)%24;
                    hourlyVolumes[hour] += period.Volume;
                }
            }
            //Creating an ordered list of HourlyPowerPosition being the first Hour 23
            var result = hourlyVolumes.OrderBy(x => (x.Key+1)%24).Select(x => new HourlyPowerPosition
            {
                Hour = TimeSpan.FromHours(x.Key),
                Volume = x.Value
            });

            _logger.LogInformation("Aggregation completed for {Date}.", date.ToString("yyyy-MM-dd"));

            return await Task.FromResult(result);
        }
    }
}
