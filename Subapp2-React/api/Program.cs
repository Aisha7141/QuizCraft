using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using QuizCraft.Api.Data;
using QuizCraft.Api.Infrastructure;
using QuizCraft.Api.Models;
using QuizCraft.Api.Repositories;
using QuizCraft.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// ---------- Controllers + JSON ----------
builder.Services
    .AddControllers(options =>
    {
        // Validation errors use the JSON names ("question", not "Question"), so React can match them to fields.
        options.ModelMetadataDetailsProviders.Add(new SystemTextJsonValidationMetadataProvider());
    })
    .AddJsonOptions(options =>
    {
        // Enums travel as text: "Reading" instead of 2.
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });
builder.Services.AddRouting(options => options.LowercaseUrls = true);

// ---------- Databases (no lazy loading: it causes reference loops when serialising) ----------
builder.Services.AddDbContext<SpillDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("SpillDbContextConnection")
        ?? throw new InvalidOperationException("Connection string 'SpillDbContextConnection' was not found.")));
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.")));

// ---------- Identity (users + roles, no cookies) ----------
builder.Services
    .AddIdentityCore<ApplicationUser>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 6;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = false;
        options.Password.RequireNonAlphanumeric = false;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

// ---------- JWT authentication ----------
var jwtSection = builder.Configuration.GetSection(JwtSettings.SectionName);
builder.Services.Configure<JwtSettings>(jwtSection);
var jwt = jwtSection.Get<JwtSettings>() ?? throw new InvalidOperationException("The 'Jwt' section is missing in appsettings.json.");
if (string.IsNullOrWhiteSpace(jwt.Key))
{
    throw new InvalidOperationException(
        "Configuration 'Jwt:Key' is required. Set it with .NET user-secrets or the 'Jwt__Key' environment variable.");
}
if (Encoding.UTF8.GetByteCount(jwt.Key) < 32)
{
    throw new InvalidOperationException("Jwt:Key must be at least 32 characters long.");
}
IdentitySeeder.ValidateConfiguration(builder.Configuration);

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false; // keep the short claim names we wrote ("sub", "role", ...)
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1),
            NameClaimType = TokenClaims.UserName,
            RoleClaimType = TokenClaims.Role
        };
    });
builder.Services.AddAuthorization();

// ---------- CORS (only needed when the React app is NOT served through the Vite proxy) ----------
const string ClientCorsPolicy = "Client";
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? ["http://localhost:5173"];
builder.Services.AddCors(options =>
    options.AddPolicy(ClientCorsPolicy, policy =>
        policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod()));

// ---------- Repositories (DAL) ----------
builder.Services.AddScoped<IQuizRepository, QuizRepository>();
builder.Services.AddScoped<IFlashCardRepository, FlashCardRepository>();
builder.Services.AddScoped<IFillInBlankRepository, FillInBlankRepository>();
builder.Services.AddScoped<ISortMatchRepository, SortMatchRepository>();
builder.Services.AddScoped<IMaterialRepository, MaterialRepository>();
builder.Services.AddScoped<ITagRepository, TagRepository>();
builder.Services.AddScoped<IQuizAttemptRepository, QuizAttemptRepository>();

// ---------- Services (business logic) ----------
builder.Services.AddScoped<IQuizService, QuizService>();
builder.Services.AddScoped<IProgressService, ProgressService>();
builder.Services.AddScoped<IGameRoundService, GameRoundService>();
builder.Services.AddScoped<ISearchService, SearchService>();
builder.Services.AddSingleton<ITokenService, TokenService>();

// ---------- Error handling ----------
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// OpenAPI document at /openapi/v1.json (Development only)
builder.Services.AddOpenApi();

var app = builder.Build();

// ---------- Middleware pipeline (order matters) ----------
app.UseExceptionHandler();   // uses GlobalExceptionHandler
app.UseStatusCodePages();    // empty 401/403/404 responses get a ProblemDetails body too

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
else
{
    app.UseHttpsRedirection();
}

app.UseCors(ClientCorsPolicy);
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// ---------- Create/upgrade the databases and seed them ----------
await IdentitySeeder.SeedAsync(app.Services);
await DBInit.SeedAsync(app.Services);

app.Run();

public partial class Program { }
