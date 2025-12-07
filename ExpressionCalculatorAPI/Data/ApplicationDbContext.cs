using Microsoft.EntityFrameworkCore;
using ExpressionCalculatorAPI.Models;

namespace ExpressionCalculatorAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<ExpressionRecord> ExpressionRecords { get; set; } = null!;
    }
}
