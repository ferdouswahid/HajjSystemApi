using HajjSystemApi.Model;
using Microsoft.EntityFrameworkCore;
 
namespace HajjSystemApi.Data
{
    public class HajjSyestemDbContext : DbContext
    {
        public HajjSyestemDbContext(DbContextOptions options) : base(options)
        {
             
        }

        
        public DbSet<UserRegistration> UserRegistration { get; set; }
        

    }
}
  