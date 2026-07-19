using System.Text;
using DotNetEnv;
using MiApiC.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

// Carga las variables del archivo .env
Env.Load();

string GetRequiredEnvironmentVariable(string variableName)
{
    string? value = Environment.GetEnvironmentVariable(variableName);

    if (string.IsNullOrWhiteSpace(value))
    {
        throw new InvalidOperationException(
            $"La variable de entorno {variableName} no está configurada."
        );
    }

    return value;
}

// PostgreSQL
string host = GetRequiredEnvironmentVariable("PG_HOST");
string database = GetRequiredEnvironmentVariable("PG_DATABASE");
string username = GetRequiredEnvironmentVariable("PG_USER");
string password = GetRequiredEnvironmentVariable("PG_PASSWORD");

// JWT
string jwtKey = GetRequiredEnvironmentVariable("JWT_KEY");
string jwtIssuer = GetRequiredEnvironmentVariable("JWT_ISSUER");
string jwtAudience = GetRequiredEnvironmentVariable("JWT_AUDIENCE");

string postgresConnectionString =
    $"Host={host};Database={database};Username={username};Password={password}";

var builder = WebApplication.CreateBuilder(args);

// Base de datos
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(postgresConnectionString)
);

// Autenticación JWT
builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme =
            JwtBearerDefaults.AuthenticationScheme;

        options.DefaultChallengeScheme =
            JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            // Valida que el token esté firmado con nuestra clave.
            ValidateIssuerSigningKey = true,

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey)
            ),

            // Valida quién generó el token.
            ValidateIssuer = true,
            ValidIssuer = jwtIssuer,

            // Valida para qué aplicación fue generado.
            ValidateAudience = true,
            ValidAudience = jwtAudience,

            // Valida que el token no haya expirado.
            ValidateLifetime = true,

            // Hace que expire exactamente en la fecha indicada.
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddOpenApi();
builder.Services.AddControllers();

// Servicios propios
builder.Services.AddScoped<UsuarioService>();
builder.Services.AddScoped<AuthService>();
//builder.Services.AddScoped<JwtService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// El orden es importante.
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();