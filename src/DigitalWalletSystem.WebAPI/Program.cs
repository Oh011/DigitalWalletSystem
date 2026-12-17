
using DigitalWalletSystem.Api.Extensions;
using DigitalWalletSystem.Application.DependecnyInjcetion;
using DigitalWalletSystem.Infrastructure.DependencyInjection;
using DigitalWalletSystem.Shared.Options;
using DigitalWalletSystem.WebAPI.Extensions;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using NotificationService.Api.Middlewares;

namespace DigitalWalletSystem.WebAPI
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.


            builder.Services.AddInfrastructure(builder.Configuration);

            builder.Services.AddApplication();

            builder.Services.AddPresenation();


            builder.Services.Configure<WalletSystemOptions>(
            builder.Configuration.GetSection("WalletSystem"));




          

            var app = builder.Build();

            app.UseRouting();

            app.UseMiddleware<GlobalErrorHandleMiddleware>();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {

                app.UseSwagger();
                //app.MapOpenApi();


                var provider = app.Services.GetRequiredService<IApiVersionDescriptionProvider>();

                app.UseSwaggerUI(options =>
                {
                    foreach (var description in provider.ApiVersionDescriptions)
                    {
                        options.SwaggerEndpoint($"/swagger/{description.GroupName}/swagger.json",
                                                $"Digital Wallet system {description.GroupName.ToUpperInvariant()}");
                    }

                    //options.RoutePrefix = string.Empty; // Swagger at root
                });

            }




            app.UseHttpsRedirection();

            app.UseAuthentication();

            app.UseAuthorization();


            app.MapControllers();

          await  app.SeedDataBaseAsync();

            app.Run();
        }
    }
}
