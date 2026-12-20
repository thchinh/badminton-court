using BadmintonCourt.Data.Seeding;
using BadmintonCourt.Extensions;
using BadmintonCourt.Middlewares;
using FluentValidation;
using Serilog;

// Bootstrap logger: captures errors that happen before the host (and appsettings) is built.
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    Log.Information("Starting BadmintonCourt API");

    var builder = WebApplication.CreateBuilder(args);

    // Replace the default logging with Serilog, configured from the "Serilog" section of appsettings.
    builder.Host.UseSerilog((context, services, configuration) => configuration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext());

    // Add services to the container.
    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();

    builder.Services
        .AddEFConfigurtion(builder.Configuration)
        .AddSwaggerConfiguration()
        .AddValidatorsFromAssembly(typeof(Program).Assembly)
        .RegisterApiEndpointsFromAssemblyContaining(typeof(Program));

    var app = builder.Build();

    // Catch global exception
    app.UseMiddleware<GlobalExceptionHandlerMiddleware>();

    // One structured log line per HTTP request (method, path, status code, elapsed time).
    app.UseSerilogRequestLogging();

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }
    else
    {
        app.UseHttpsRedirection();
    }

    //app.UseAuthorization();
    app.MapApiEndpoints();
    app.MapControllers();
    

    await app.SeedingDataAsync();
    await app.RunAsync();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "BadmintonCourt API terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
