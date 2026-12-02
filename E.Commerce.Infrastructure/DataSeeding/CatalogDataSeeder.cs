using E.Commerce.Domain.Common;
using E.Commerce.Domain.Contract;
using E.Commerce.Domain.Entities.Orders;
using E.Commerce.Domain.Entities.Products;
using E.Commerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace E.Commerce.Infrastructure.DataSeeding
{
    public class CatalogDataSeeder(StoreDbContext context,ILogger<CatalogDataSeeder> Logger  ) : IDataSeeder
    {
        public async Task SeedDataAsync(CancellationToken ct = default)
        {
			try
			{
                // Check Database  => Create and Update
                var PendingMigrations = await context.Database.GetPendingMigrationsAsync();

                if (PendingMigrations.Any())
                {
                    await context.Database.MigrateAsync();
                }

                //Seeding
                var SeedRootPath  =  Path.Combine(AppContext.BaseDirectory,"DataSeed");
                //brand
                await SeedIfEmpty<ProductBrand,int>(SeedRootPath,"brands.json",ct);
                //type
                await SeedIfEmpty<ProductType, int>(SeedRootPath, "types.json", ct);
                //product
                await SeedIfEmpty<Product, int>(SeedRootPath, "products.json", ct);
                //Delivery Method
                await SeedIfEmpty<DeliveryMethod, int>(SeedRootPath, "delivery.json", ct);


                var count = await  context.SaveChangesAsync(ct);
                if (count > 0)
                    Logger.LogInformation($"{count} Rows Added");
                else
                    Logger.LogInformation($"Database Already Seeded");


            }
            catch (Exception ex)
			{

				Logger.LogError(ex.Message);    
			}
        }

        private async Task SeedIfEmpty<TEntity, TKey>(string rootPath, string filename, CancellationToken ct) where TEntity : BaseEntity<TKey>
        {
            if (await context.Set<TEntity>().AnyAsync(ct))
            {
                var tabelname = typeof(TEntity).Name;
                Logger.LogWarning($"Table{tabelname} Already Has Data");
                return;
            }
           
            var filepath=Path.Combine(rootPath, filename);
            if (!File.Exists(filepath))
            {
                
                Logger.LogWarning($"file{filename} not exist");
                return;
            }

            //seeding
            using var filestream = File.OpenRead(filepath);
            var option = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };

        

            var data = await JsonSerializer.DeserializeAsync<List<TEntity>>(filestream,option);
            if (data is not null && data.Any())
            {
                await context.Set<TEntity>().AddRangeAsync(data, ct);
            }

        }
    }
}
