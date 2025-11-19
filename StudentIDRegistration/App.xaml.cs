using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SchoolIDRegistrationApp.Data;
using SchoolIDRegistrationApp.ViewModels;
using System.IO;
using System.Windows;

namespace Register
{
    public partial class App : Application
    {
        public static IConfiguration Configuration { get; private set; }
        public static SchoolIDSchoolIDRegistration DbContext { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Load configuration from appsettings.json
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            Configuration = builder.Build();

            // Setup DbContext
            var optionsBuilder = new DbContextOptionsBuilder<SchoolIDSchoolIDRegistration>();
            optionsBuilder.UseSqlServer(Configuration.GetConnectionString("DefaultConnection"));

            DbContext = new SchoolIDSchoolIDRegistration(optionsBuilder.Options);

            // Ensure database is created and migrations are applied
            DbContext.Database.Migrate();

            var mainWindow = new MainWindow();
            mainWindow.DataContext = new MainViewModel(); // pass DbContext if needed
            mainWindow.Show();
        }
    }
}
