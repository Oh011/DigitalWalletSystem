using DigitalWalletSystem.Domain.Entities;
using DigitalWalletSystem.Infrastructure.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace DigitalWalletSystem.Infrastructure.Persistence.DataSeeding.Seeders
{
    public static class CurrencySeeder
    {
        public static async Task SeedAsync(ApplicationDbContext context, string filePath)
        {
            if (! context.Currencies.Any())
            {
                var currencyData = await File.ReadAllTextAsync(filePath);
                var currencies = JsonSerializer.Deserialize<List<Currency>>(currencyData);

                if (currencies != null && currencies.Count > 0)
                {
                    context.Currencies.AddRange(currencies);
                    await context.SaveChangesAsync();
                }
            }
        }
    }
}
