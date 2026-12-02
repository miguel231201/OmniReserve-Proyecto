using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using OmniReserve.Application;
using OmniReserve.Infrastructure;
using OmniReserve.Infrastructure.Security;
using OmniReserve.Domain.Entities;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;
using Microsoft.OpenApi;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using HealthChecks.UI.Client;
using Serilog;
using Serilog.Formatting.Compact;

Log.Logger = new LoggerConfiguration()
    // Configuramos Serilog para usar el formateador JSON Compacto en la salida estándar
    .WriteTo.Console(new RenderedCompactJsonFormatter())
    .CreateLogger();

try
{
    Log.Information("Iniciando la aplicación web OmniReserve...");

    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog();

    var pgConnectionString = builder.Configuration.GetConnectionString("OmniReserveDb")
        ?? throw new InvalidOperationException(
        "Falta configurar la conexión OmniReserveDb.");
    var redisConnectionString = builder.Configuration.GetConnectionString("RedisConnection")
        ?? throw new InvalidOperationException(
        "Falta configurar la conexión RedisConnection.");

    // 1. Servicios base
    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(options =>
    {
        options.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "OmniReserve API",
            Version = "v1",
            Description = "API del Hotel OmniReserve para la gestión de habitaciones y reservas."
        });

        var xmlFilename = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
        options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));

        options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.ApiKey,
            Scheme = "Bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Ingrese 'Bearer' [espacio] y luego su token válido.\r\n\r\nEjemplo: \"Bearer eyJhbGciOiJIUzI1Ni...\""
        });

        // 2. Aplicar el Requisito Globalmente a todos los endpoints
        options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = new List<string>()
        });
    });

    builder.Services.AddApplication();
    builder.Services.AddInfrastructure(builder.Configuration);

    // 2. Autenticación JWT
    var jwtSettingsSection = builder.Configuration.GetSection(JwtSettings.SectionName);
    var secret = jwtSettingsSection["Secret"];
    var issuer = jwtSettingsSection["Issuer"];
    var audience = jwtSettingsSection["Audience"];

    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = issuer,

                ValidateAudience = true,
                ValidAudience = audience,

                ValidateLifetime = true,

                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret!))
            };
        });

    builder.Services.AddAuthorization();

    builder.Services.AddStackExchangeRedisCache(options =>
    {
        options.Configuration = builder.Configuration.GetConnectionString("RedisConnection");
        // Opcional: prefijo para las llaves, muy útil si varios microservicios usan el mismo Redis
        options.InstanceName = "OmniReserve_";
    });

    builder.Services.AddRateLimiter(options =>
    {
        // Devolver un HTTP 429 cuando el usuario choca con el límite
        options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

        // Crear la política global
        options.AddFixedWindowLimiter("GlobalLimit", opt =>
        {
            opt.PermitLimit = 100;
            opt.Window = TimeSpan.FromMinutes(1);
            opt.QueueLimit = 0; // Se rechaza inmediatamente el excedente
        });

        options.AddFixedWindowLimiter("AuthLimit", opt =>
    {
        opt.PermitLimit = 3; // Límite brutal: 3 intentos
        opt.Window = TimeSpan.FromSeconds(30); // Cada 30 segundos
        opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        opt.QueueLimit = 0; // Rechazo absoluto inmediato
    });

    });
    builder.Services.AddHealthChecks()
        .AddNpgSql(
            connectionString: pgConnectionString,
            name: "OmniReserve_Postgres",
            tags: new[] { "database", "sql" })
        .AddRedis(
            redisConnectionString: redisConnectionString,
            name: "OmniReserve_Redis",
            tags: new[] { "cache", "redis" });

    var app = builder.Build();

    app.UseSerilogRequestLogging();

    // 3. Pipeline HTTP
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseMiddleware<OmniReserve.Api.Middlewares.GlobalExceptionHandlingMiddleware>();

    app.UseHttpsRedirection();

    app.UseRateLimiter();

    app.UseAuthentication();   // SIEMPRE antes de UseAuthorization
    app.UseAuthorization();

    app.MapControllers();

    app.MapHealthChecks("/health", new HealthCheckOptions
    {
        // Reemplaza la salida de texto plano con un documento JSON detallado
        ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
    });

    app.Run();
}
catch (Exception ex)
{
    // Captura crasheos críticos durante el arranque (Ej. puerto ocupado, error de inyección)
    Log.Fatal(ex, "Terminación inesperada del host de la aplicación.");
}
finally
{
    // Asegurar que cualquier log en memoria se escriba antes de que el proceso muera
    Log.CloseAndFlush();
}
public partial class Program { }