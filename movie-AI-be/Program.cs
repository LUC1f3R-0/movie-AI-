using System.Text.Json.Serialization;
using movie_AI_be.Extensions;
using movie_AI_BE.Authorization;
using movie_AI_BE.Exceptions;
using movie_AI_BE.Extensions;
using movie_AI_BE.Middleware;
using movie_AI_BE.Persistence;
using movie_AI_BE.Repository;
using movie_AI_BE.Repository.Interface;
using movie_AI_BE.Security.Interface;
using movie_AI_BE.Security.Services;
using movie_AI_BE.Service.Interface;
using movie_AI_BE.Services;
using movie_AI_BE.Services.Interface;
using movie_AI_BE.Services.Security;

// ==========================================
// 1. CREATE BUILDER
// ==========================================
var builder = WebApplication.CreateBuilder(args);

// ==========================================
// 2. CONFIGURATION & LOGGING
// ==========================================

// Configuration sources
// Environment variables
// Logging configuration
// Strongly typed options


// ==========================================
// 3. REGISTER SERVICES
// ==========================================

// Framework services
builder.Services.AddControllers().AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

// Exception handling
builder.Services.AddExceptionHandler<GlobalExceptionHanddler>();
builder.Services.AddProblemDetails();

// API documentation
builder.Services.AddOpenApi();

builder.Services.AddDatabaseConnection(builder.Configuration);

// External services
builder.Services.AddHttpClient();

// 3.4 Repository layer
builder.Services.AddScoped<IAuthRepository, AuthRepository>();
builder.Services.AddScoped<ISessionRepository, SessionRepository>();
builder.Services.AddScoped<IContentRepository, ContentRepository>();

// 3.5 Security services
builder.Services.AddScoped<IPasswordService, PasswordService>();
builder.Services.AddScoped<ITokenService>(provider => new TokenService(builder.Configuration));
builder.Services.AddScoped<ICookieService>(provider => new CookieService(builder.Configuration));
builder.Services.AddScoped<ITokenRefreshService, TokenRefreshService>();
// builder

// 3.6 Application / Business services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IPosterStorageService, LocalPosterStorageService>();
builder.Services.AddScoped<IContentService, ContentService>();

// CORS
builder.Services.AddCorsConfiguration(builder.Configuration);

builder.Services.AddJwtConfiguration(builder.Configuration);
builder.Services.AddAuthorizationPolicies();

builder.Services.AddHostedService<StartupInitializer>();

var app = builder.Build();

// ==========================================
// 5. ERROR HANDLING
// ==========================================
app.UseExceptionHandler();

// ==========================================
// 6. ENVIRONMENT-SPECIFIC CONFIGURATION
// ==========================================
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/openapi/v1.json", "v1");
        });
}

// ==========================================
// 7. HTTP REQUEST PIPELINE
// ==========================================
app.UseHttpsRedirection();

app.UseRouting();

app.UseCors("AngularClient");
app.UseAuthentication();
app.UseAuthorization();

app.UseMiddleware<ApiKeyMiddleware>();

// ==========================================
// 8. MAP ENDPOINTS
// ==========================================
app.MapControllers();

// ==========================================
// 9. RUN APPLICATION
// ==========================================
app.Run();
