using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace EFMigration.DBContext
{
    public class DesignTimeDbContextfactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var cs = "User Id=xxx;Password=yyy;Data Source=oracle.fiap.com.br:1521/ORCL";
            var opts = new DbContextOptionsBuilder<AppDbContext>().UseOracle(cs).Options;

            return new AppDbContext(opts);
        }
    }
}
