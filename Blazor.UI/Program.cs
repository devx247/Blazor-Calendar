using Blazor.Application.MediatR.Query.Ui.List;
using Blazor.Application.Sanitizer;
using Blazor.Application.Services;
using Blazor.Application.ViewModels.CalendarEntry;
using Blazor.Contracts;
using Blazor.Contracts.IntegrationEvents;
using Blazor.Contracts.Sanitizer;
using Blazor.Contracts.Services;
using Blazor.Infrastructure.Data;
using Blazor.Infrastructure.Data.Seeder;
using Blazor.UI.Components;
using Blazor.UI.IntegrationEvents;
using Blazor.UI.State;
using MassTransit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;
using Serilog;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;


async Task CreateDatabaseWithUser()
{
#if RELEASE // use-case: docker image built and running in k8s cluster
	var connectionString =
		"Server=sqlserver;Database=master;User Id=sa;Password=yourStrong(!)Password;TrustServerCertificate=true;Encrypt=False";
#endif

#if DEBUG // use-case: application running locally
    var connectionString =
        "Server=localhost;Database=master;User Id=sa;Password=yourStrong(!)Password;TrustServerCertificate=true;Encrypt=False";
#endif

#if DEBUG_DOCKER // use-case: infrastructure running locally with docker-compose
    var connectionString =
        "Server=tcp:localhost,1433;Database=master;User Id=sa;Password=yourStrong(!)Password;TrustServerCertificate=true;Encrypt=False";
#endif

    bool isServerUpandRunning = false;

    while (!isServerUpandRunning)
    {
        await using var connection = new SqlConnection(connectionString);
        try
        {
            Console.WriteLine($"SQL Server CNS: {connectionString}");
            await connection.OpenAsync();
            Console.WriteLine("SQL Server reachable - Connection successful!");


            try
            {
                var checkDbCommand =
                    new SqlCommand("SELECT CAST(IIF(DB_ID('BlazorCalendarDB') IS NOT NULL, 1, 0) AS BIT)", connection);
                var exists = (bool?)await checkDbCommand.ExecuteScalarAsync();

                if (!exists.HasValue || !exists.Value)
                {
                    await CreateDatabase(connection);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }

            // used from EF Tools at Design Time 
            var blazorContextFactory = new BlazorCalendarEntryDbContextFactory();
            await using BlazorCalendarDbContext context = blazorContextFactory.CreateDbContext(null!);

            Console.WriteLine($"SQL Server {nameof(BlazorCalendarDbContext)} creatable :-)");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Connection failed: {ex.Message}");
            await Task.Delay(1000);

            continue;
        }

        isServerUpandRunning = true;
    }
}

async Task CreateDatabase(SqlConnection sqlConnection)
{
    var sqlCommand = new SqlCommand("CREATE DATABASE BlazorCalendarDB", sqlConnection);
    await sqlCommand.ExecuteNonQueryAsync();
    Console.WriteLine("SQL Server reachable - BlazorCalendarDB created!");

    sqlCommand = new SqlCommand("CREATE LOGIN blazor_admin WITH PASSWORD = 'my_blazor_calendar_$1'", sqlConnection);
    await sqlCommand.ExecuteNonQueryAsync();
    Console.WriteLine("SQL Server reachable - LOGIN blazor_admin created!");

    sqlCommand = new SqlCommand("USE BlazorCalendarDB", sqlConnection);
    await sqlCommand.ExecuteNonQueryAsync();
    Console.WriteLine("SQL Server reachable - USE BlazorCalendarDB!");

    sqlCommand = new SqlCommand("CREATE USER blazor_admin FOR LOGIN blazor_admin", sqlConnection);
    await sqlCommand.ExecuteNonQueryAsync();
    Console.WriteLine("SQL Server reachable - USER blazor_admin for login blazor_admin created!");

    sqlCommand = new SqlCommand("ALTER ROLE db_owner ADD MEMBER blazor_admin", sqlConnection);
    await sqlCommand.ExecuteNonQueryAsync();
    Console.WriteLine("SQL Server reachable - ROLE db_owner ADD MEMBER blazor_admin!");
}

// The initial "bootstrap" logger is able to log errors during start-up. It's completely replaced by the
// logger configured in `UseSerilog()` below, once configuration and dependency-injection have both been
// set up successfully.
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

Log.Information("Starting up!");

try
{
    await CreateDatabaseWithUser();

    var builder = WebApplication.CreateBuilder(args);

    #region Add Event Bus

    builder.Services.AddMassTransit(busConfigurator =>
    {
        busConfigurator.SetKebabCaseEndpointNameFormatter();

        busConfigurator.UsingRabbitMq((context, configurator) =>
        {
#if RELEASE // use-case: docker image running in k8s cluster
            var rabbitmqHostname = "rabbitmq";
#endif

#if DEBUG // use-case: application running locally 
            var rabbitmqHostname = "localhost";
#endif

#if DEBUG_DOCKER // use-case: infrastructure running locally with docker-compose
            var rabbitmqHostname = "localhost";
#endif
            configurator.Host(rabbitmqHostname, "/", h =>
            {
                h.Username("guest");
                h.Password("guest");
            });

            #region CalendarEntryTopicEvent sent to a Topic Exchange

            configurator.ReceiveEndpoint(Queues.RegularCalendarEventsForUi, x =>
            {
                x.ConfigureConsumeTopology = false; // This prevents MassTransit from automatically binding
                x.Consumer<CalendarEntryRegularTopicUiConsumer>();
                x.Bind(Exchanges.CalendarTopicExchange, s =>
                {
                    s.RoutingKey = Topics.Regular; // Make sure this matches the publisher’s routing key
                    s.ExchangeType = ExchangeType.Topic;
                });
            });

            configurator.ReceiveEndpoint(Queues.IrregularCalendarEvents, x =>
            {
                x.ConfigureConsumeTopology = false; // This prevents MassTransit from automatically binding
                x.Consumer<CalendarEntryIrregularTopicUiConsumer>();
                x.Bind(Exchanges.CalendarTopicExchange, s =>
                {
                    s.RoutingKey = Topics.Irregular; // Make sure this matches the publisher’s routing key
                    s.ExchangeType = ExchangeType.Topic;
                });
            });
            #endregion
            configurator.ConfigureEndpoints(context);
        });

        busConfigurator.AddConsumer<CalendarEntryGetAllConsumer>();
        busConfigurator.AddConsumer<CalendarEntryCreatedConsumer>();
    });

    #endregion

// Add services to the container.
    builder.Services.AddRazorComponents()
        .AddInteractiveServerComponents();

    builder.Services.AddDbContextFactory<BlazorCalendarDbContext>(options =>
    {
#if DEBUG || DEBUG_DOCKER
        options
            .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTrackingWithIdentityResolution)

#if DEBUG
            .UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
#endif

#if DEBUG_DOCKER
            .UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnectionDockerSqlDatabase"))
#endif
            .EnableSensitiveDataLogging()
            .EnableDetailedErrors();

        var loggerFactory = LoggerFactory.Create(config => config.AddSerilog());
        options.UseLoggerFactory(loggerFactory);
#else
    options
        .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTrackingWithIdentityResolution)
        .UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
#endif
    });


    builder.Services.AddHttpClient();

    builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(ListHandler).Assembly));
    builder.Services.AddSingleton<IHtmlSanitizerAdapter, HtmlSanitizerAdapter>();
    builder.Services.AddSingleton<IHolidayService, HolidayService>();

    builder.Services.AddTransient<ListViewModel>();
    builder.Services.AddTransient<CardViewModel>();
    builder.Services.AddTransient<DetailViewModel>();

    builder.Services.AddScoped<StateContainer>(); // scoped in server == per signalr-circuit == per session
    builder.Logging.ClearProviders();

    builder.Host.UseSerilog((context, services, configuration) =>
    {
        configuration
            .ReadFrom.Configuration(context.Configuration)
            .ReadFrom.Services(services)
            .Enrich.FromLogContext()
            .WriteTo.Console()
            .WriteTo.Debug();
    });


    var app = builder.Build();

    IoC.Services = app.Services;


    if (app.Environment.IsDevelopment())
    {
        app.UseWebAssemblyDebugging();

        // Apply migrations
        using var scope = app.Services.CreateScope();
        var dbContextFactory =
            scope.ServiceProvider.GetRequiredService<IDbContextFactory<BlazorCalendarDbContext>>();
        await using var context = dbContextFactory.CreateDbContext();


        Console.WriteLine(context.Database.CanConnect()
            ? "BlazorCalendarDb database exists"
            : "BlazorCalendarDb database does not exist");

        try
        {
            // Apply pending migrations
            await context.Database.MigrateAsync();

            var logger = scope.ServiceProvider.GetRequiredService<ILogger<DbSeeder>>();
            var dbSeeder = new DbSeeder(logger, context);
            await dbSeeder.SeedAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "An error occurred while applying migrations.");
            throw;
        }
    }
    else
    {
        app.UseExceptionHandler("/Error", createScopeForErrors: true);
        app.UseHsts();

        app.UseHttpsRedirection();
    }

    app.UseStaticFiles();
    app.UseAntiforgery();


    app.MapRazorComponents<App>()
        .AddInteractiveServerRenderMode();


    app.MapGet("/holidays/{year:int}", async (
        [FromRoute] int year,
        [FromQuery] string locale,
        [FromServices] IHolidayService holidayService) =>
    {
        try
        {
            var response = await holidayService.GetPublicHolidays(year, locale);

            return response != null
                ? Results.Ok(response)
                : Results.Problem("sorry, yet no holidays retrieved.");
        }
        catch (Exception e)
        {
            Log.Error(e, e.Message);
        }

        return Results.Empty;
    });

    app.Run();


    Log.Information("Stopped cleanly");
}
catch (Exception ex)
{
    Log.Fatal(ex, "An unhandled exception occurred during bootstrapping");
}
finally
{
    Log.CloseAndFlush();
}