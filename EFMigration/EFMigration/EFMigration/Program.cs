// See https://aka.ms/new-console-template for more information

using EFMigration.Model;
using EFMigration.DBContext;
using Microsoft.EntityFrameworkCore;

var cs = "\"User Id=xxx;Password=yyy;Data Source=oracle.fiap.com.br:1521/ORCL;";

var options = new DbContextOptionsBuilder<AppDbContext>().UseOracle(cs).Options;

using (var db = new AppDbContext(options))
{
    Console.WriteLine("Aplicando Migrations...");

    db.Database.Migrate();

    if (!db.Itens.Any())
    {
        db.Itens.Add(new Item { Nome = "Motor Elétrico 5HP", codigo = "MT-5HP" });
        db.SaveChanges();
    }

    var lista = db.Itens.AsNoTracking().OrderBy(i => i.Nome).ToList();

    Console.WriteLine("ITENS CADASTRADOS");

    foreach (var i in lista)
    {
        Console.WriteLine($"{i.Id}:{i.Nome} ({i.codigo})");
    }
}

Console.WriteLine("\nFinalizado");