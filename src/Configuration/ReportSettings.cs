namespace AXPO_ETRMCodingChallenge_AlvaroGrafia.src.Configuration
{
    public class ReportSettings
    {
        public string CsvOutputFolder { get; set; } = Path.Combine(AppContext.BaseDirectory,"./PowerPosition_reports");
        public int ExtractIntervalMinutes { get; set; } = 15;
    }
}
