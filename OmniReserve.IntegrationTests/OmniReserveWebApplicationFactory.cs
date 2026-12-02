using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OmniReserve.Infrastructure.Persistence;

namespace OmniReserve.IntegrationTests;

public class OmniReserveWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // TODO PARA TI: reemplaza IDistributedCache de Redis por AddDistributedMemoryCache()
            // para que las pruebas no dependan de Redis.
            // 1. Identificar el DbContext configurado por Npgsql
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));

            // 2. Removerlo
            if (descriptor != null)
            {
                services.Remove(descriptor);
            }

            // 3. Agregar el DbContext usando InMemory con un Guid único por instancia del Factory
            var dbName = Guid.NewGuid().ToString();
            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseInMemoryDatabase(dbName);
            });

            // 4. (Opcional pero recomendado) Asegurar la creación y sembrar datos base
            var sp = services.BuildServiceProvider();
            using var scope = sp.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            db.Database.EnsureCreated();

            // Si se desea sembrar una habitación usando el constructor de Dominio del Día 03:
            // db.Rooms.Add(new Room("101", RoomType.Single, 100m));
            // db.SaveChanges();
        });
    }
}
