using System.Reflection;
using Blazor.Api.Auth;
using Blazor.Application.MediatR.Query.Api.CalendarEntry;
using Blazor.Contracts.IntegrationEvents;
using Blazor.Infrastructure.Data;
using MassTransit;
using MassTransit.RabbitMqTransport.Topology;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using RabbitMQ.Client;
using Serilog;


Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

Log.Information("Starting up!");


try
{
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

            configurator.Message<CalendarEntryTopicEvent>(e =>
            {
                e.SetEntityName(Exchanges.CalendarTopicExchange); // the custom exchange-name
            });

            configurator.Send<CalendarEntryTopicEvent>(x =>
            {
                x.UseRoutingKeyFormatter(ctx => ctx.Message.Topic);
            });

            configurator.Publish<CalendarEntryTopicEvent>(x =>
            {
                x.ExchangeType = ExchangeType.Topic;
            });

            #endregion


            configurator.ConfigureEndpoints(context);
        });
    });

    #endregion


    builder.Services.AddDbContextFactory<BlazorCalendarDbContext>(options =>
    {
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
                .EnableSensitiveDataLogging();
#else
			options
				.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTrackingWithIdentityResolution)
				.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
#endif
        }
    });

    builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(GetAllCalendarEntriesHandler).Assembly));

    builder.Services.AddCors(options =>
    {
        options.AddPolicy("CorsPolicy",
            corsPolicyBuilder => corsPolicyBuilder
                .AllowAnyOrigin()
                .AllowAnyHeader()
                .WithMethods("GET")
        );
    });
    builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(options =>
    {
        options.SwaggerDoc("v1", new OpenApiInfo
        {
            Version = "v1",
            Title = "Calendar Api",
            Description = "API",
            Contact = new OpenApiContact
            {
                Name = "dev-zone.ai",
                Url = new Uri("https://dev-zone.azurewebsites.net/")
            }
        });

        var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
        options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));

        options.AddSecurityDefinition("ApiKey", new OpenApiSecurityScheme
        {
            Description = "ApiKey must appear in header",
            Type = SecuritySchemeType.ApiKey,
            Name = ApiConstants.ApiKeyHeaderName,
            In = ParameterLocation.Header,
            Scheme = "ApiKeyScheme"
        });

        var key = new OpenApiSecurityScheme()
        {
            Reference = new OpenApiReference
            {
                Type = ReferenceType.SecurityScheme,
                Id = "ApiKey"
            },
            In = ParameterLocation.Header
        };

        var requirement = new OpenApiSecurityRequirement
        {
            { key, new List<string>() }
        };

        options.AddSecurityRequirement(requirement);
    });


    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
    builder.Services.AddAuthorization(options =>
    {
        options.DefaultPolicy = new AuthorizationPolicyBuilder()
            .AddRequirements(new RolesAuthorizationRequirement([ApiConstants.NullRole]))
            .Build();
    });

    builder.Services.AddTransient<IApiKeyValidation, ApiKeyValidation>();
    builder.Services.AddTransient<IAuthorizationHandler, ApiAuthorizationHandler>();
    builder.Services.AddHttpContextAccessor();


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

// Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.UseDeveloperExceptionPage();
    }

    app.UseSwagger();
    app.UseSwaggerUI();

    app.UseHttpsRedirection();

    // app.UseRateLimiter(); TODO : Add RateLimiter
    app.UseCors("CorsPolicy");

    app.UseAuthentication();
    app.UseAuthorization();

    app.MapControllers();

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