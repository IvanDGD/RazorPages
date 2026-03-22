using Microsoft.EntityFrameworkCore;
using RazorPagesTutor.Models;

namespace RazorPagesTutor.Data
{
    public class ApplicationContext : DbContext
    {
        public ApplicationContext(DbContextOptions<ApplicationContext> options)
            : base(options)
        {
        }

        public DbSet<Note> Notes { get; set; }
    }
}