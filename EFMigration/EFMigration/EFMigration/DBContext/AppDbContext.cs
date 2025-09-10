using EFMigration.Model;
using Microsoft.EntityFrameworkCore;

namespace EFMigration.DBContext
{
    public class AppDbContext : DbContext
    {
        public DbSet<Item> Itens => Set<Item>();

        //public DbSet<Item> itens
        //{
        //    get { return }
        //}

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Item>().Property(i => i.Id).HasColumnType("NUMBER(19)").ValueGeneratedOnAdd();
            modelBuilder.Entity<Item>().HasIndex(i => i.codigo).IsUnique();

        }
    }
}
