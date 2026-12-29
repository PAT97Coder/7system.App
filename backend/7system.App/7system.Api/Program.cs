using _7system.Api.Extensions;
using _7system.Api.Middlewares;
using _7system.Application.Interfaces;
using _7system.Application.Services;
using _7system.Infrastructure.Auth;
using _7system.Infrastructure.Persistence;
using _7system.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApiResponseHandling()
    .AddApiRateLimiting()
    .AddDbContext<AppDbContext>(options =>
        options.UseSqlServer(
            builder.Configuration.GetConnectionString("DefaultConnection")))
    .AddScoped<IAuthService, AuthService>()
    .AddScoped<IAuthRepository, AuthRepository>()
    .AddScoped<IDeviceService, DeviceService>()
    .AddScoped<IDeviceRepository, DeviceRepository>()
    .AddScoped<IGroupService, GroupService>()
    .AddScoped<IGroupRepository, GroupRepository>()
    .AddScoped<IGroupUserService, GroupUserService>()
    .AddScoped<IGroupUserRepository, GroupUserRepository>()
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
