
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;

namespace Oberio.Framework
{
    public class OberioDbContextFactory : IDesignTimeDbContextFactory<OberioDbContext>
    {
        public OberioDbContext CreateDbContext(string[] args)
        {
            // Walk upward to find the Basser.WPF project folder (so this works from different working directories)
            var current = new DirectoryInfo(Directory.GetCurrentDirectory());
            DirectoryInfo? wpfFolder = null;
            while (current != null)
            {
                var candidate = new DirectoryInfo(Path.Combine(current.FullName, "Oberio.WPF"));
                if (candidate.Exists)
                {
                    wpfFolder = candidate;
                    break;
                }
                current = current.Parent;
            }

            var basePath = wpfFolder?.FullName ?? Directory.GetCurrentDirectory();

            var config = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            var connectionString = config.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found in appsettings.json.");

            var optionsBuilder = new DbContextOptionsBuilder<OberioDbContext>();
            optionsBuilder.UseSqlServer(connectionString);

            return new OberioDbContext(optionsBuilder.Options);
        }
    }
}