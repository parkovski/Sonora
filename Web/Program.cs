using dotenv.net;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Security.Claims;
using Npgsql;

DotEnv.Load();

var builder = WebApplication.CreateBuilder(args);
builder.Configuration
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json",
                 optional: true)
    .AddEnvironmentVariables()
    .AddCommandLine(args);
builder.Services.AddOpenApi();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new() {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SecretKey"]!)
            ),
            ClockSkew = new TimeSpan(0, 0, 30),
        };
    });
builder.Services.AddAuthorization();
builder.Services.AddNpgsqlDataSource(
    builder.Configuration.GetValue<string>("SONORA_DATABASE")
        ?? throw new ArgumentNullException(
            "SONORA_DATABASE",
            "Database connection string not set"
        ),
    ServiceLifetime.Scoped
);
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment()) {
    app.MapOpenApi();
}

if (app.Environment.IsProduction()) {
    app.UseHttpsRedirection();
}

app.MapGet("/hello", async (NpgsqlDataSource ds) => {
    var cmd = ds.CreateCommand("SELECT $1;");
    cmd.Parameters.AddWithValue("Hello world!");
    await using var reader = await cmd.ExecuteReaderAsync();
    await reader.ReadAsync();
    return reader.GetString(0);
})
.WithName("Hello");

app.MapGet("/secret", (ClaimsPrincipal user) => $"Hello {user.Identity?.Name}!")
.WithName("Secret");

app.Run();
