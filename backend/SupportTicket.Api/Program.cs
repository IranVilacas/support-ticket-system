using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SupportTicket.Api.Data;
using SupportTicket.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Chave JWT: variável de ambiente JWT_KEY. O fallback abaixo é SOMENTE para
// desenvolvimento local — em produção defina JWT_KEY com um valor forte.
var jwtKey = Environment.GetEnvironmentVariable("JWT_KEY")
    ?? builder.Configuration["Jwt:Key"]
    ?? "chave-de-desenvolvimento-local-troque-em-producao-123456";
builder.Configuration["Jwt:Key"] = jwtKey;

// Banco: PostgreSQL se DATABASE_URL estiver definida; senão SQLite local.
var databaseUrl = Environment.GetEnvironmentVariable("DATABASE_URL");
builder.Services.AddDbContext<AppDbContext>(options =>
{
    if (!string.IsNullOrWhiteSpace(databaseUrl))
        options.UseNpgsql(ToNpgsqlConnectionString(databaseUrl));
    else
        options.UseSqlite(builder.Configuration.GetConnectionString("Default")
            ?? "Data Source=tickets.db");
});

builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<TicketService>();

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    });

// Erros de validação no mesmo formato dos demais erros: { message, errors }.
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState
            .Where(e => e.Value?.Errors.Count > 0)
            .ToDictionary(
                e => e.Key,
                e => e.Value!.Errors.Select(err => err.ErrorMessage).ToArray());
        return new BadRequestObjectResult(new
        {
            message = "Dados inválidos. Verifique os campos destacados.",
            errors
        });
    };
});

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "support-ticket-api",
            ValidAudience = builder.Configuration["Jwt:Audience"] ?? "support-ticket-web",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });
builder.Services.AddAuthorization();

builder.Services.AddCors(options =>
{
    options.AddPolicy("frontend", policy => policy
        .WithOrigins("http://localhost:5173", "http://127.0.0.1:5173")
        .AllowAnyHeader()
        .AllowAnyMethod());
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Support Ticket API",
        Version = "v1",
        Description = "API de chamados de suporte de TI (ASP.NET Core + EF Core + JWT)."
    });
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Informe o token obtido em POST /api/auth/login."
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// Middleware de erros padronizados em pt-BR.
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (TicketNotFoundException ex)
    {
        await WriteError(context, StatusCodes.Status404NotFound, ex.Message);
    }
    catch (InvalidStatusTransitionException ex)
    {
        await WriteError(context, StatusCodes.Status422UnprocessableEntity, ex.Message);
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Erro inesperado");
        await WriteError(context, StatusCodes.Status500InternalServerError,
            "Ocorreu um erro inesperado. Tente novamente.");
    }

    static async Task WriteError(HttpContext context, int status, string message)
    {
        context.Response.StatusCode = status;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(new { message });
    }
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("frontend");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// Cria o banco (SQLite/PostgreSQL) e semeia usuário demo + chamados de exemplo.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await SeedData.InitializeAsync(db);
}

app.Run();

static string ToNpgsqlConnectionString(string databaseUrl)
{
    // Aceita tanto "Host=...;Database=..." quanto URI postgres://user:pass@host:port/db.
    if (!databaseUrl.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase) &&
        !databaseUrl.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase))
        return databaseUrl;

    var uri = new Uri(databaseUrl);
    var userInfo = uri.UserInfo.Split(':', 2);
    var builder = new Npgsql.NpgsqlConnectionStringBuilder
    {
        Host = uri.Host,
        Port = uri.Port > 0 ? uri.Port : 5432,
        Database = uri.AbsolutePath.TrimStart('/'),
        Username = Uri.UnescapeDataString(userInfo[0]),
        Password = userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : string.Empty
    };
    return builder.ConnectionString;
}
