using AXPO_ETRMCodingChallenge_AlvaroGrafia.src.Configuration;
using AXPO_ETRMCodingChallenge_AlvaroGrafia.src.Models;
using Microsoft.Extensions.Options;
using System.Text;

namespace AXPO_ETRMCodingChallenge_AlvaroGrafia.src.Services
{
    internal class CsvReportWriter : ICsvReportWriter
    {
        private readonly ILogger<CsvReportWriter> _logger;
        private readonly ReportSettings _settings;

        public CsvReportWriter(IOptions<ReportSettings> options, ILogger<CsvReportWriter> logger)
        {
            _settings = options.Value;
            _logger = logger;
        }

        public async Task WriteCsvAsync(string filename, IEnumerable<HourlyPowerPosition> data)
        {
            var folder = _settings.CsvOutputFolder;
            var fullpath = Path.Combine(folder, filename);

            try 
            {
                _logger.LogInformation("Writing CSV report to {Path}", fullpath);

                var csv = new StringBuilder();
                csv.AppendLine("Local Time;Volume"); //Header

                foreach (var pair in data)
                {
                    csv.AppendLine(string.Format("{0};{1}", pair.Hour.ToString(@"hh\:mm"), pair.Volume.ToString()));
                }

                await File.WriteAllTextAsync(fullpath, csv.ToString());

                _logger.LogInformation("CSV report successfully written: {Path}", fullpath);
            }
            catch (Exception ex) 
            {
                _logger.LogError(ex, "Failed to write CSV report: {Path}", fullpath);
                throw;
            }

            
        }
    }
}
