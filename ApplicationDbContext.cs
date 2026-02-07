using Microsoft.EntityFrameworkCore;
using AuditForm.Models;
namespace AuditForm.Data
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }
        public DbSet<AuditFormEntity> AuditForms { get; set; }
    }
}
