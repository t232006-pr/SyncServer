using Microsoft.EntityFrameworkCore;
using System.Xml.Linq;

namespace SyncServer
{
    public class SyncDBContext : DbContext
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Dict>().HasKey(d => new { d.DBID, d.Name, d.IsDeleted, d.TopicName });
            modelBuilder.Entity<Topic>().HasKey(d => new { d.DBID, d.Name, d.IsDeleted });
        }

        public SyncDBContext(DbContextOptions<SyncDBContext> options) : base(options)
        {
        }

        public DbSet<Topic> Topics { get; set; }
        public DbSet<Dict> Dicts { get; set; }
    }
}
