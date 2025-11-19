using Microsoft.EntityFrameworkCore;

namespace SchoolIDRegistrationApp.Data
{
    public class SchoolIDSchoolIDRegistration : DbContext
    {
        public SchoolIDSchoolIDRegistration(DbContextOptions<SchoolIDSchoolIDRegistration> options)
            : base(options) { }

        public DbSet<SchoolIDRegistration> SchoolIDRegistrations { get; set; }
    }
}
