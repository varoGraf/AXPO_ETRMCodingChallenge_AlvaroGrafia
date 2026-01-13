using Microsoft.Extensions.Options;

namespace AXPO_ETRMCodingChallenge_AlvaroGrafia.src.Configuration
{
    public class StartupValidation
    {

        /// <summary>
        /// Validates and resolve entry parameters in case they are not valid
        /// </summary>
        /// <param name="host">Current host</param>
        /// <returns>void</returns>
        public static void ValidateAndResolveEntryParameters(IHost host)
        {
            using var scope = host.Services.CreateScope();

            var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("Startup");
            var settings = scope.ServiceProvider.GetRequiredService<IOptions<ReportSettings>>().Value;

            var configuredFolder = settings.CsvOutputFolder;
            string defaultFolder = Path.Combine(AppContext.BaseDirectory, "PowerPosition_reports"); //Default csv output folder
            string resolvedFolder;

            if (string.IsNullOrWhiteSpace(configuredFolder))
            {
                logger.LogWarning("CsvOutputFolder not configured. Using default folder.");
                resolvedFolder = defaultFolder;
            }
            else
            {
                try
                {
                    Directory.CreateDirectory(configuredFolder);
                    using (FileStream fs = File.Create(
                    Path.Combine(
                        configuredFolder,
                        Path.GetRandomFileName()
                    ),
                    1,
                    FileOptions.DeleteOnClose)
                )
                    { }
                    resolvedFolder = configuredFolder;
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Invalid CsvOutputFolder '{Folder}'. Using default.", configuredFolder);
                    resolvedFolder = defaultFolder;
                }
            }

            Directory.CreateDirectory(resolvedFolder);
            settings.CsvOutputFolder = resolvedFolder;
            logger.LogInformation("CSV output folder resolved to '{Folder}'", resolvedFolder);


            const int defaultInterval = 15; // Default minute interval
            if (settings.ExtractIntervalMinutes <= 0)
            {
                logger.LogWarning("ExtractIntervalMinutes is not configured or invalid ({Value}). Using default: {Default} minutes.", settings.ExtractIntervalMinutes, defaultInterval);
                settings.ExtractIntervalMinutes = defaultInterval;
            }
            else
            {
                logger.LogInformation("ExtractIntervalMinutes set to {Interval} minutes.", settings.ExtractIntervalMinutes);
            }
        }
    }
}
