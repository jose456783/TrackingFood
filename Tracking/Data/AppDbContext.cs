using Microsoft.EntityFrameworkCore;

namespace Tracking.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Models.ProdutoRastreabilidade> ProdutoRastreabilidade { get; set; }

    }
}
