//
//  Rethabile Eric Siase
//  Github: https://github.com/Rethabile2004
//

using Microsoft.EntityFrameworkCore;
namespace Task_Management.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
        public DbSet<Task_Management.Models.TaskItem> TaskItems { get; set; }
    }
}
