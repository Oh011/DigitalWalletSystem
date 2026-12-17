using DigitalWalletSystem.Infrastructure.Identity.DataSeeding;
using DigitalWalletSystem.Infrastructure.Persistence.Context;
using DigitalWalletSystem.Infrastructure.Persistence.DataSeeding.Initialzer;

namespace DigitalWalletSystem.WebAPI.Extensions
{
    public static class WebApplicationExtensions
    {


        public static async Task<WebApplication> SeedDataBaseAsync(this WebApplication app)
        {



            using var scope = app.Services.CreateScope();
            var services = scope.ServiceProvider;
            var identityDbInitializer = services.GetRequiredService<IIdentityDbInitializer>();
            var DbInitializer = services.GetRequiredService<IDbInitiallizer>();
            await identityDbInitializer.InitilaizeAssync();
            await DbInitializer.InitiallizerAsync();

            return app;

        }

        

    }
}
