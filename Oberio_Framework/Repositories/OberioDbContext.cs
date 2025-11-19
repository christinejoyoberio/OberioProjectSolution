using Oberio.Domain;
using Oberio.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Oberio.Framework
{
    public class OberioDbContext : DbContext
    {
        public DbSet<StudentId> Students { get; set; }  // MUST be DbSet<Student>

        public OberioDbContext(DbContextOptions<OberioDbContext> options)
            : base(options)
        {
        }
    }
}
