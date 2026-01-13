using AXPO_ETRMCodingChallenge_AlvaroGrafia.src.Configuration;
using AXPO_ETRMCodingChallenge_AlvaroGrafia.src.SchedulingWorker;
using AXPO_ETRMCodingChallenge_AlvaroGrafia.src.Services;


var builder = Host.CreateApplicationBuilder(args);

//Configutation of the app
builder.Configuration.AddJsonFile("./src/appsettings.json", optional: false).AddEnvironmentVariables();

//Parse CLI parameters
//CLI i.e. dotnet run -- --CsvOutputFolder "C:\PowerReports" --ExtractIntervalMinutes 10
var cliDict = CLIConfiguration.ParseCLIArgs(args);
builder.Configuration.AddInMemoryCollection(cliDict);

//Binding configuration
builder.Services.Configure<ReportSettings>(builder.Configuration.GetSection("ReportSettings"));
builder.Services.Configure<TimeSettings>(builder.Configuration.GetSection("TimeSettings"));

//Logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddFile(Path.Combine(AppContext.BaseDirectory, "Logs/Scheduler_PowerPositionReports_{Date}.log"));

//Dependency Injection of Services
builder.Services.AddSingleton<IAggregationService, AggregationService>();
builder.Services.AddSingleton<ICsvReportWriter, CsvReportWriter>();
builder.Services.AddSingleton<IPowerTradeClient, PowerTradeClient>();
builder.Services.AddSingleton<ITimeService, TimeService>();

//Adding the hosted service worker
builder.Services.AddHostedService<ReportSchedulerWorker>();

//Build host
var host = builder.Build();

//Validate configurable parameters 
StartupValidation.ValidateAndResolveEntryParameters(host);

//Run host
await host.RunAsync();