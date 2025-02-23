using Blazor.Application.MediatR.Query.Ui.List;
using Blazor.Application.Sanitizer;
using Blazor.Application.Services;
using Blazor.Application.ViewModels.CalendarEntry;
using Blazor.Contracts;
using Blazor.Contracts.Sanitizer;
using Blazor.Contracts.Services;
using Blazor.Infrastructure.Data;
using Blazor.Infrastructure.Data.Seeder;
using Blazor.UI.Components;
using Blazor.UI.State;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Serilog;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;


async Task CreateDatabaseWithUser()
{
	// Release: Docker Compose (currently)
#if RELEASE
	var connectionString =
		"Server=sqlserver;Database=master;User Id=sa;Password=yourStrong(!)Password;TrustServerCertificate=true;Encrypt=False";
#endif

#if DEBUG
	var connectionString =
		"Server=BRUNNER-I7-1470;Database=BlazorCalendarDB;User Id=blazor_admin;Password=my_blazor_calendar_$1;TrustServerCertificate=true;Encrypt=False";
#endif

#if DEBUG_DOCKER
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
				var sqlCommand = new SqlCommand("CREATE DATABASE BlazorCalendarDB", connection);
				await sqlCommand.ExecuteNonQueryAsync();
				Console.WriteLine("SQL Server reachable - BlazorCalendarDB created!");

				sqlCommand = new SqlCommand("CREATE LOGIN blazor_admin WITH PASSWORD = 'my_blazor_calendar_$1'", connection);
				await sqlCommand.ExecuteNonQueryAsync();
				Console.WriteLine("SQL Server reachable - LOGIN blazor_admin created!");

				sqlCommand = new SqlCommand("USE BlazorCalendarDB", connection);
				await sqlCommand.ExecuteNonQueryAsync();
				Console.WriteLine("SQL Server reachable - USE BlazorCalendarDB!");

				sqlCommand = new SqlCommand("CREATE USER blazor_admin FOR LOGIN blazor_admin", connection);
				await sqlCommand.ExecuteNonQueryAsync();
				Console.WriteLine("SQL Server reachable - USER blazor_admin for login blazor_admin created!");

				sqlCommand = new SqlCommand("ALTER ROLE db_owner ADD MEMBER blazor_admin", connection);
				await sqlCommand.ExecuteNonQueryAsync();
				Console.WriteLine("SQL Server reachable - ROLE db_owner ADD MEMBER blazor_admin!");

			}
			catch (Exception ex)
			{
				Console.WriteLine($"An error occurred: {ex.Message}");
			}


			// used from EF Tools at Design Time 
			var blazorContextFactory = new BlazorCalendarEntryDbContextFactory();
			await using BlazorCalendarDbContext context = blazorContextFactory.CreateDbContext(null!);


			//need to create a database


			Console.WriteLine("SQL Server BlazorCalendarDbContext createable :-)");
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

// Add services to the container.
	builder.Services.AddRazorComponents()
		.AddInteractiveServerComponents();

	builder.Services.AddDbContextFactory<BlazorCalendarDbContext>(options =>
	{
#if DEBUG
		options
			.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTrackingWithIdentityResolution)
			.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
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


		if (context.Database.CanConnect())
		{
			Console.WriteLine("BlazorCalendarDb database exists");
		}
		else
		{
			Console.WriteLine("BlazorCalendarDb database does not exist");
		}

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