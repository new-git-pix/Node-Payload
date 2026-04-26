using Microsoft.EntityFrameworkCore;
using NodePayload.Model;

namespace NodePayload.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<NodeModel> Nodes { get; set; }
    }
}