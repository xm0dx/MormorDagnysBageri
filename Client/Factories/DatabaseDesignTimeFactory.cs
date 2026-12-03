using System.Reflection;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace Client.Factories;

// används av dotnet ef när vi gör migreringar
// utan den försöker verktyget starta hela appen för att hitta dbcontext
public class DatabaseDesignTimeFactory : IDesignTimeDbContextFactory<BakeryDbContext>
{
    public BakeryDbContext CreateDbContext(string[] args)
    {
        // anslutningssträngen ligger i user-secrets
        var host = Host.CreateApplicationBuilder();
        host.Configuration.AddUserSecrets(Assembly.GetExecutingAssembly());

        var connectionString = host.Configuration.GetConnectionString("pgsql");

        var builder = new DbContextOptionsBuilder<BakeryDbContext>();
        builder.UseNpgsql(connectionString);

        return new BakeryDbContext(builder.Options);
    }
}
