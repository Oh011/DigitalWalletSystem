using DigitalWalletSystem.Domain.Entities;
using DigitalWalletSystem.Infrastructure.Options;
using DigitalWalletSystem.Infrastructure.Persistence.Context;
using DigitalWalletSystem.Infrastructure.Persistence.DataSeeding.Initialzer;
using DigitalWalletSystem.Infrastructure.Persistence.DataSeeding.Seeders;
using DigitalWalletSystem.Shared.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Security.AccessControl;
using System.Text;
using System.Text.Json;

namespace DigitalWalletSystem.Infrastructure.Persistence.DataSeeding
{


    namespace DigitalWalletSystem.Infrastructure.Persistence.DataSeeding
    {
      


            internal class DbInitiallizer : IDbInitiallizer
            {
                private readonly ApplicationDbContext _context;
                private readonly ILogger<DbInitiallizer> _logger;
                private readonly string _seedDataPath;

                public DbInitiallizer(ApplicationDbContext context, ILogger<DbInitiallizer> logger, IOptions<DataSeedingOptions> options)
                {
                    _context = context;
                    _logger = logger;
                _seedDataPath = options.Value.PathFile;
            }

                public async Task<bool> InitiallizerAsync()
                {
                    try
                    {
                        if ((await _context.Database.GetPendingMigrationsAsync()).Any())
                        {
                            await _context.Database.MigrateAsync();
                        }

                        // Seed currencies
                        var currencyFile = Path.Combine(_seedDataPath, "currency.json");
                        await CurrencySeeder.SeedAsync(_context, currencyFile);

                        return true;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error initializing database");
                        return false;
                    }
                }
            }
        }


    


}
