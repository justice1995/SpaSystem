using BookingSystem.API.Common;
using BookingSystem.Domain.Common;
using BookingSystem.Domain.Enums;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using System.Security.Cryptography;

namespace BookingSystem.API.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddJwtAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<JwtSettings>(configuration.GetSection("Jwt"));
        var jwtSettings = configuration.GetSection("Jwt").Get<JwtSettings>() ?? new JwtSettings();

        var rsa = RSA.Create();
        rsa.ImportFromPem(jwtSettings.RsaPublicKey);
        // `rsa` is intentionally not disposed — RsaSecurityKey must keep it alive for the app's lifetime.

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.RequireHttpsMetadata = true;
            options.SaveToken = true;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = !string.IsNullOrEmpty(jwtSettings.Issuer),
                ValidIssuer = jwtSettings.Issuer,
                ValidateAudience = !string.IsNullOrEmpty(jwtSettings.Audience),
                ValidAudience = jwtSettings.Audience,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new RsaSecurityKey(rsa),
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };
            options.Events = new JwtBearerEvents
            {
                OnChallenge = async context =>
                {
                    context.HandleResponse();
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    context.Response.ContentType = "application/json";

                    var error = new Error(ErrorType.Unauthorized, "Bạn không có quyền vào hệ thống");
                    await context.Response.WriteAsJsonAsync(new APIErrorResponse(error, StatusCodes.Status401Unauthorized));
                },
                OnForbidden = async context =>
                {
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    context.Response.ContentType = "application/json";

                    var error = new Error(ErrorType.Forbidden, "Bạn không có role vào chức năng này");
                    await context.Response.WriteAsJsonAsync(new APIErrorResponse(error, StatusCodes.Status403Forbidden));
                }
            };
        });

        services.AddAuthorization(options =>
        {
            var adminOnly = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .RequireRole("Admin")
                .Build();

            options.DefaultPolicy = adminOnly;
            options.FallbackPolicy = adminOnly;
        });

        return services;
    }
}
