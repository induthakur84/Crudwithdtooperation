using Crudwithdtooperation.Model;
using Microsoft.EntityFrameworkCore;

namespace Crudwithdtooperation
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        //
        public DbSet<Student> Students { get; set; }
    }
}
