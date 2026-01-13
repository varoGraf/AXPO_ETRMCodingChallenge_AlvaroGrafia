using AXPO_ETRMCodingChallenge_AlvaroGrafia.src.Configuration;
using Microsoft.Extensions.Options;
using TimeZoneConverter;


namespace AXPO_ETRMCodingChallenge_AlvaroGrafia.src.Services
{
    internal class TimeService : ITimeService
    {
        private readonly ILogger<TimeService> _logger;
        private readonly TimeZoneInfo _timeZone;
        private readonly Func<DateTime> _utcNow;

        public TimeService(IOptions<TimeSettings> options, ILogger<TimeService> logger, Func<DateTime>? utcNow = null)
        {
            _logger = logger;
            _timeZone = TZConvert.GetTimeZoneInfo(options.Value.TimeZoneId);
            _utcNow = utcNow ?? (() => DateTime.UtcNow);

            _logger.LogInformation("TimeService initialized with timezone {TimeZoneId}", options.Value.TimeZoneId);
        }

        public DateTime GetDateTimeLocal()
        {
            return TimeZoneInfo.ConvertTimeFromUtc(_utcNow(), _timeZone);
        }

        /// <summary>
        /// Returns the trading day for power positions. 
        /// The trading day is defined such that the first period of the day
        /// starts at 23:00 on the previous calendar day.
        /// For example, if the current local time is 23:15 on 2026-01-13,
        /// the trading day returned will be 2026-01-14.
        /// </summary>
        /// <returns>DateTime object</returns>
        public DateTime GetTradingDay()
        {
            var now = GetDateTimeLocal();
            return now.Hour >= 23 ? now.Date.AddDays(1) : now.Date;
        }
    }
}
