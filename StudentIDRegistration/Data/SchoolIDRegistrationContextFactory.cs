using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace SchoolIDRegistrationApp.Data
{
    public class SchoolIDRegistrationContextFactory : IDesignTimeDbContextFactory<SchoolIDSchoolIDRegistration>
    {
        public SchoolIDSchoolIDRegistration CreateDbContext(string[] args)
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            var optionsBuilder = new DbContextOptionsBuilder<SchoolIDSchoolIDRegistration>();
            optionsBuilder.UseSqlServer(config.GetConnectionString("DefaultConnection"));

            return new SchoolIDSchoolIDRegistration(optionsBuilder.Options);
        }
    }
}
