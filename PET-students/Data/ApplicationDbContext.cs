using Microsoft.EntityFrameworkCore;
using PET_students.Models.Entities;

namespace PET_students.Data
{
    public class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options):base(options)
        {
            
        }

        public DbSet<Student> Students { get; set; }

    }
}
