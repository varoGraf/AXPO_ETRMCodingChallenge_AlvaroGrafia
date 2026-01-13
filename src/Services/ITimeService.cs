public interface ITimeService
{
    /// <summary>
    /// Gets the current local date and time based on the configured time zone.
    /// </summary>
    /// <returns>A DateTime representing the current local time.</returns>
    DateTime GetDateTimeLocal();

    /// <summary>
    /// Gets the trading day corresponding to the current local time.
    /// The trading day starts at 23:00 (11 PM) of the previous calendar day.
    /// </summary>
    /// <returns>A DateTime representing the trading day (date only, local time).</returns>
    DateTime GetTradingDay();
}