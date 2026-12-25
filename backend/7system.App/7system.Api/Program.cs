using _7system.Api.Extensions;
using _7system.Api.Middlewares;
using _7system.Application.Interfaces;
using _7system.Application.Services;
using _7system.Infrastructure.Auth;
using _7system.Infrastructure.Persistence;
using _7system.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")
    ?? Environments.Production;

// Chỉ đọc biến môi trường cục bộ khi development; production sử dụng cấu hình được quản lý.
if (string.Equals(environment, Environments.Development, StringComparison.OrdinalIgnoreCase))
{
    DotNetEnv.Env.TraversePath().Load();
}

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApiResponseHandling()
    .AddApiRateLimiting()
    .AddDbContext<AppDbContext>(options =>
        options.UseSqlServer(
            builder.Configuration.GetConnectionString("DefaultConnection")))
    .AddScoped<IAuthService, AuthService>()
    .AddScoped<IAuthRepository, AuthRepository>()
    .AddScoped<ITokenService, JwtTokenGenerator>()
    .AddScoped<IPasswordVerifier, PasswordHasher>()
    .AddJwtAuthentication(builder.Configuration)
    .AddApiDocumentation();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<GlobalExceptionMiddleware>();
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}
// Rate limiting chạy trước authentication/authorization để từ chối sớm các request lạm dụng.
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
