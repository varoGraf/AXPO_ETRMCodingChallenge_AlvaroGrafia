# AXPO_ETRMCodingChallenge_AlvaroGrafia

Solution to the backebnd coding challenge proposed by axpo  submitted by myself, Álvaro Grafiá Pérez.
Developed in Visual Studio Community 2026 with .NET 8.0 compatible with .netstandard 2.0.

## Overview

This application is a .NET Core background/console service that periodically produces an intra-day power position report for traders.
On startup, and then repeatedly at a configurable interval (every X minutes, with +/-1 minute tolerance), the application runs an extract. No scheduled extract may be skipped.
For each extract, it determines the current trading day, where the trading day starts at 23:00 (11 pm) on the previous calendar day, using Europe/London local time.

After all the volumes of the trading day have been aggregated per period (hour), the application creates a csv file with the columns: Local Time and Volume for each extract.

The application provides console and file logging to record startup, configuration, successful extracts, and errors for production support.

## Architecture:

The developed architecture is based on a dotnet new worker service. It implements Dependency Injection (DI) in order to make the application 
maintainable, testable, and extensible; and also because I wanted to showcase my abilities and potential as a backend developer.

- Program.cs -> Main.
- appsettings.json -> Config file
- /Configuration -> Config classes.
- /Models -> Data models.
- /Services -> Service classes and interfaces.
- /Scheduling -> Worker type logic. Core app behavior.

```
AXPO_ETRMCodingChallenge_AlvaroGrafia
│
├── Program.cs
├── appsettings.json
│
├── Configuration
│   └── CLIConfiguration.cs
│   └── ReportSettings.cs
│   └── StartupValidation.cs
│   └── TimeSettings.cs
│
├── Services
│   ├── PowerTradeClient.cs
│   ├── IPowerTradeClient.cs
│   ├── AggregationService.cs
│   ├── IAggregationService.cs
│   ├── CsvReportWriter.cs
│   ├── ICsvReportWriter.cs
│   └── TimeService.cs
│   └── ITimeService.cs
│
├── Scheduling
│   └── ReportSchedulerWorker.cs
│
├── Models
    └── HourlyPowerPosition.cs
```
## Output folders

Default output folders in release:
- CSV FOLDER ->  .\AXPO_ETRMCodingChallenge_AlvaroGrafia\bin\Debug\net8.0\PowerPosition_reports
- LOGS FOLDER -> .\AXPO_ETRMCodingChallenge_AlvaroGrafia\bin\Debug\net8.0\Logs

Default output folders in release:
- CSV FOLDER  -> .\AXPO_ETRMCodingChallenge_AlvaroGrafia\bin\Release\net8.0\PowerPosition_reports
- LOGS FOLDER -> .\AXPO_ETRMCodingChallenge_AlvaroGrafia\bin\Release\net8.0\Logs

## Configuration

Default values for appsettings.json:
```
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning",
      "Microsoft.Hosting.Lifetime": "Information",
      "PowerPositionReport": "Information"
    }
  },
  "ReportSettings": {
    "CsvOutputFolder": "",
    "ExtractIntervalMinutes": 15
  },
  "TimeSettings": {
    "TimeZone": "Europe/London"
  }
}
```

## Execution

Example of app build and execution through terminal CLI.
```
 dotnet build
 dotnet run -- --CsvOutputFolder "D:\PowerPosition_reports" --ExtractIntervalMinutes 15
```