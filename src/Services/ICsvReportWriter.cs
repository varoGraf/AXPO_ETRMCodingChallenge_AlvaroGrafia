using AXPO_ETRMCodingChallenge_AlvaroGrafia.src.Models;

public interface ICsvReportWriter
{
    /// <summary>
    /// Writes the aggregated data by the hour in a Csv file.
    /// </summary>
    /// <param name="data">Hourly power position collection</param>
    /// <returns>An asynchronous task</returns>
    internal Task WriteCsvAsync(string filename, IEnumerable<HourlyPowerPosition> data);
}