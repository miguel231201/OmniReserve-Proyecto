using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using OmniReserve.Infrastructure.Security;

var builder = WebApplication.CreateBuilder(args);

// ... (Otros servicios: Controladores, Swagger, Repositorios)

// 1. Extraer la configuración usando el nombre de la sección
var jwtSettingsSection = builder.Configuration.GetSection(JwtSettings.SectionName);
var secret = jwtSettingsSection["Secret"];
var issuer = jwtSettingsSection["Issuer"];
var audience = jwtSettingsSection["Audience"];

// 2. Configurar el Middleware de Autenticación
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

// Se asume Authorization configurado (generalmente por defecto o explícito)
builder.Services.AddAuthorization();

var app = builder.Build();

// ... (Middlewares iniciales como HttpsRedirection o Swagger)

// 3. Middlewares de Seguridad (EL ORDEN ES ESTRICTO)
app.UseAuthentication(); // <-- SIEMPRE PRIMERO
app.UseAuthorization();  // <-- DESPUÉS

app.MapControllers();
app.Run();