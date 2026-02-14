using cruduserexe.Models;
using Microsoft.EntityFrameworkCore;
namespace cruduserexe.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options):base(options)
        { 
        }
        public DbSet<User> Users {  get; set; }
    }
}

