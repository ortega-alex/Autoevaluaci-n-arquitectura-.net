using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Data;

public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var basePath = FindAppsettingsPath();
        
        var configuration = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection");

        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseSqlite(connectionString);

        return new AppDbContext(optionsBuilder.Options);
    }

    private static string FindAppsettingsPath()
    {
        var webApiPath = Environment.GetEnvironmentVariable("WEBAPI_PATH") 
            ?? Path.Combine(Directory.GetCurrentDirectory(), "..", "WebApi");
        
        var fullPath = Path.GetFullPath(webApiPath);
        
        if (File.Exists(Path.Combine(fullPath, "appsettings.json")))
        {
            return fullPath;
        }
        
        throw new FileNotFoundException($"appsettings.json not found in {fullPath}");
    }
}