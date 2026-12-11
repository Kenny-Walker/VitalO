using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace VitalO.Context;

public class VitalOContextFactory : IDesignTimeDbContextFactory<VitalOContext>
{
    public VitalOContext CreateDbContext(string[] args)
    {
        IConfigurationRoot config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.Development.json")
            .Build();
        var connectionString = config.GetConnectionString("VitalO");
        var optionsBuilder = new DbContextOptionsBuilder<VitalOContext>();
        optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
        return new VitalOContext(optionsBuilder.Options);
    }
}