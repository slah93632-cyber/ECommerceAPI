using E.Commerce.Domain.Contract;

namespace E_Commerce.API.Extentions
{
    public static class WepApplicationExtentions
    {
        public static async Task<WebApplication> SeedAndMigrationDataAsync(this WebApplication app)
        {
           using var scope = app.Services.CreateScope();
           var dataseader = scope.ServiceProvider.GetRequiredKeyedService<IDataSeeder>("Catalog");
            var IdentityDataseader = scope.ServiceProvider.GetRequiredKeyedService<IDataSeeder>("Identity");

            await dataseader.SeedDataAsync();
            await IdentityDataseader.SeedDataAsync();


            return app;
        }

    }
}
