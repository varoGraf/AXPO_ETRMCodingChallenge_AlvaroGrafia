using AXPO_ETRMCodingChallenge_AlvaroGrafia.src.Configuration;
using AXPO_ETRMCodingChallenge_AlvaroGrafia.src.Services;
using Microsoft.Extensions.Options;

namespace AXPO_ETRMCodingChallenge_AlvaroGrafia.src.SchedulingWorker
{
    public class ReportSchedulerWorker : BackgroundService
    {
        private readonly ILogger<ReportSchedulerWorker> _logger;
        private readonly ReportSettings _reportSettings;
        private readonly ITimeService _timeService;
        private readonly IPowerTradeClient _powerTradeClient;
        private readonly IAggregationService _aggregationService;
        private readonly ICsvReportWriter _csvReportWriter;

        private const int MaxRetries = 5;
        private readonly TimeSpan RetryDelay = TimeSpan.FromSeconds(10);

        public ReportSchedulerWorker(
            ILogger<ReportSchedulerWorker> logger,
            IOptions<ReportSettings> reportOptions,
            ITimeService timeService,
            IPowerTradeClient powerTradeClient,
            IAggregationService aggregationService,
            ICsvReportWriter csvReportWriter)
        {
            _logger = logger;
            _reportSettings = reportOptions.Value;
            _timeService = timeService;
            _powerTradeClient = powerTradeClient;
            _aggregationService = aggregationService;
            _csvReportWriter = csvReportWriter;
        }

        /// <summary>
        /// Worker service logic. Calls method RunExtractAsync up to 5 times
        /// in case it fails.
        /// </summary>
        /// <param name="stoppingToken"></param>
        /// <returns></returns>
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("ReportSchedulerWorker started");

            while (!stoppingToken.IsCancellationRequested)
            {
                int attempt;
                var extractCompleted = false;
                for (attempt=1; attempt < MaxRetries && !extractCompleted; attempt++) 
                {
                    try
                    {
                        await RunExtractAsync(stoppingToken);
                        extractCompleted = true;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Extract attempt {Attempt} of {MaxRetries} failed", attempt, MaxRetries);

                        if (attempt == MaxRetries)
                        {
                            _logger.LogCritical(ex,"Maximum retry attempts reached. Extract will be retried on next loop iteration.");
                            break;
                        }

                        await Task.Delay(RetryDelay, stoppingToken);
                    }
                }

                var interval = TimeSpan.FromMinutes(_reportSettings.ExtractIntervalMinutes);
                _logger.LogInformation("Next extraction scheduled in {Interval} minutes", interval.TotalMinutes);

                try
                {
                    await Task.Delay(interval, stoppingToken);
                }
                catch (TaskCanceledException)
                {
                    //Host is stopping
                    break;
                }
            }

            _logger.LogInformation("ReportSchedulerWorker stopped");
        }

        /// <summary>
        /// Core application behavior. Gets current date from the Time
        /// service, extracts power trades from PowerTradeClient service, aggregates 
        /// them with the Aggregation service and finally writes Csv with the
        /// aggregate data. 
        /// </summary>
        /// <param name="stoppingToken"></param>
        /// <returns></returns>
        private async Task RunExtractAsync(CancellationToken stoppingToken) 
        {
            var nowLocal = _timeService.GetDateTimeLocal();
            var tradingDay = _timeService.GetTradingDay();

            _logger.LogInformation("Starting power position extraction at {Now}, trading day {TradingDay}", nowLocal, tradingDay.ToString("yyyy-MM-dd"));

            var trades = await _powerTradeClient.GetTradesAsync(tradingDay);
            var hourlyPositions = await _aggregationService.AggregateAsync(tradingDay, trades);

            string fileName = "PowerPosition_" + nowLocal.ToString(@"yyyyMMdd") + "_" + nowLocal.ToString(@"HHmm") + ".csv";
            await _csvReportWriter.WriteCsvAsync(fileName, hourlyPositions);

            _logger.LogInformation("Power position extraction completed successfully at {Now}", _timeService.GetDateTimeLocal());
        }

    }
}
