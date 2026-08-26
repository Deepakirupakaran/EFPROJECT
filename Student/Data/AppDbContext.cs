using Microsoft.EntityFrameworkCore; 
using Student.Model;
namespace Student.Model
{
     
        public class AppDbContext :DbContext
        {

            public AppDbContext(DbContextOptions<AppDbContext>options):base(options) { }
          public   DbSet<Student> Students { get; set; }
        }
    
}
