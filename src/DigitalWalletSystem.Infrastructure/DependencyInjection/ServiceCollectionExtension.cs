
using DigitalWalletSystem.Application.Abstractions.Bcakground;
using DigitalWalletSystem.Application.Abstractions.Identity;
using DigitalWalletSystem.Application.Abstractions.Messaging.Email;
using DigitalWalletSystem.Application.Abstractions.Persistence;
using DigitalWalletSystem.Application.Abstractions.Security;
using DigitalWalletSystem.Application.Abstractions.Services;
using DigitalWalletSystem.Application.Abstractions.Services.files;
using DigitalWalletSystem.Application.Features.Admin.UserManagement.Interfaces;
using DigitalWalletSystem.Application.Features.Users.Interfaces;
using DigitalWalletSystem.Infrastructure.BackGround;
using DigitalWalletSystem.Infrastructure.EmailTemplates.Builder;
using DigitalWalletSystem.Infrastructure.Identity.Access;
using DigitalWalletSystem.Infrastructure.Identity.DataSeeding;
using DigitalWalletSystem.Infrastructure.Identity.Options;
using DigitalWalletSystem.Infrastructure.Identity.Security;
using DigitalWalletSystem.Infrastructure.Identity.Services.Implementations;
using DigitalWalletSystem.Infrastructure.Identity.Services.Interfaces;
using DigitalWalletSystem.Infrastructure.Messaging.Email;
using DigitalWalletSystem.Infrastructure.Options;
using DigitalWalletSystem.Infrastructure.Persistence.Context;
using DigitalWalletSystem.Infrastructure.Persistence.DataSeeding.DigitalWalletSystem.Infrastructure.Persistence.DataSeeding;
using DigitalWalletSystem.Infrastructure.Persistence.DataSeeding.Initialzer;
using DigitalWalletSystem.Infrastructure.Persistence.Repositories;
using DigitalWalletSystem.Infrastructure.Services.Authentication;
using DigitalWalletSystem.Infrastructure.Services.FileStorage;
using DigitalWalletSystem.Infrastructure.Services.Queries;
using DigitalWalletSystem.Infrastructure.Services.Wallets;
using DigitalWalletSystem.Shared.Options;
using Hangfire;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

namespace DigitalWalletSystem.Infrastructure.DependencyInjection
{
    public static class ServiceCollectionExtension
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services, IConfiguration configuration)
        {
          
            services.Configure<DataSeedingOptions>(
                configuration.GetSection("DataSeeding"));


            services.AddScoped<IAccountManagementService, AccountManagementService>();

            services.AddSingleton<IFileStorage, LocalFileStorage>();
            services.AddSingleton<IImageContentValidator, ImageContentValidator>();


            services.AddSingleton<IFileUrlGenerator, FileUrlGenerator>();

            services.Configure<FileStorageOptions>(
                configuration.GetSection("FileStorage"));

            services.AddScoped<IdentityCommandService>();
            services.AddScoped<UserQueryService>();
            services.AddSingleton<Hasher>();
            services.AddSingleton<CredentialValidator>();


            services.AddScoped<IAdminUserQueryService, AdminUserQueryService>();


            services.AddScoped<IUserClaimsFactory, UserClaimsFactory>();


            services.AddScoped<IDbInitiallizer, DbInitiallizer>();

            services.AddScoped<IWalletNumberGenerator,WalletNumberGenerator>();

            services.Configure<PasswordOptions>(configuration.GetSection("PasswordOptions"));

            services.AddHttpContextAccessor();
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.AddScoped<IEmailTemplateBuilder, EmailTemplateBuilder>();
            services.AddScoped<IAuthUrlBuilder,AuthUrlBuilder>();
            services.AddScoped<IBackgroundJobQueue, HangfireBackgroundJobQueue>();




            services.Configure<JwtOptions>(configuration.GetSection("JwtOptions"));

            services.Configure<AppUrlOptions>(configuration.GetSection("AppUrl"));


            services.AddScoped<IUserProfileQueryService, UserProfileQueryService>();

                services.AddHangfire(config =>
                {
                    config.UseSqlServerStorage(configuration.GetSection("ConnectionStrings")["DefaultConnection"]);
                });


            services.AddHangfireServer();


            services.Configure<SmtpOptions>(configuration.GetSection("SmtpOptions"));


            services.AddScoped<ICurrentUserService, CurrentUserService>();

            services.AddScoped<IAuthenticationService, AuthenticationService>();
            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<IEmailVerificationService, EmailVerificationService>();
            services.AddScoped<IPasswordService, PasswordService>();
            services.AddScoped<IRoleService, RoleService>();


            services.AddScoped<IEmailService, EmailService>();


            services.AddDbContext<ApplicationDbContext>(options =>
            {

                options.UseSqlServer(configuration.GetSection("ConnectionStrings")["DefaultConnection"]);
            });


            services.Configure<PasswordOptions>(
                configuration.GetSection("PasswordOptions"));

            services.AddScoped<IIdentityDbInitializer, IdentityDbInitializer>();


            ConfigureJwtOptions(services, configuration);

            return services;
        }


        private static void ConfigureJwtOptions(this IServiceCollection services, IConfiguration configuration)
        {

            var jwtOptions = configuration.GetSection("JwtOptions").Get<JwtOptions>();


            services.AddAuthentication(options =>
            {

                //{How to check if a user is logged in}
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;

                //{How to respond to unauthenticated requests}
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;


            }

                ).AddJwtBearer(options =>
                {




                    options.Events = new JwtBearerEvents
                    {
                        OnAuthenticationFailed = context =>
                        {
                            Console.WriteLine($"Authentication failed: {context.Exception.Message}");
                            return Task.CompletedTask;
                        },
                        OnChallenge = context =>
                        {
                            // prevent redirect to login page
                            context.HandleResponse();
                            context.Response.StatusCode = 401;
                            context.Response.ContentType = "application/json";
                            var result = System.Text.Json.JsonSerializer.Serialize(new { message = "Unauthorized yes or no" });
                            return context.Response.WriteAsync(result);
                        },


                        OnMessageReceived = context =>
                        {
                            var accessToken = context.Request.Query["access_token"];

                            // If the request is for our SignalR hub
                            var path = context.HttpContext.Request.Path;
                            if (!string.IsNullOrEmpty(accessToken) &&
                                path.StartsWithSegments("/hubs/notifications")) // make sure this matches your actual hub route
                            {
                                context.Token = accessToken;
                            }

                            return Task.CompletedTask;
                        }
                    };


                    options.TokenValidationParameters = new TokenValidationParameters
                    {

                        ValidateIssuer = true,
                        ValidateLifetime = true,
                        ValidateAudience = true,
                        ValidateIssuerSigningKey = true,


                        RoleClaimType = ClaimTypes.Role,


                        ValidAudience = jwtOptions?.Audiance??string.Empty,

                        ValidIssuer = jwtOptions?.Issuer??string.Empty,

                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions?.SecretKey ?? string.Empty)),
                        ClockSkew = TimeSpan.Zero,
                    };
                }





                );
        }

    }
}
