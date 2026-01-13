namespace AXPO_ETRMCodingChallenge_AlvaroGrafia.src.Configuration
{
    public class CLIConfiguration
    {

        //Dictionary for allowed parameters, extensible in the future
        private static readonly IReadOnlyDictionary<string, string> AllowedParameters = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["CsvOutputFolder"] = "ReportSettings:CsvOutputFolder",
            ["ExtractIntervalMinutes"] = "ReportSettings:ExtractIntervalMinutes"
        };


        /// <summary>
        /// Parses the CLI args to a dictionary 
        /// </summary>
        /// <param name="args">Current Input arguments from the CLI</param>
        /// <returns>Dictionary<string, string?> being the second value nullable</string></returns>
        public static Dictionary<string, string?> ParseCLIArgs(string[] args)
        {
            var dict = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < args.Length; i++)
            {
                var arg = args[i];
                if (!arg.StartsWith("--")) continue;

                var key = arg.Substring(2); // Erases "--"
                if (!AllowedParameters.TryGetValue(key, out var configKey)) continue; // Only allowed keys

                string? value = null;
                if (i + 1 < args.Length && !args[i + 1].StartsWith("--"))
                {
                    value = args[i + 1];
                    i++;
                }

                if (value != null)
                {
                    dict[$"ReportSettings:{key}"] = value;
                }
            }

            return dict;
        }

    }
}
