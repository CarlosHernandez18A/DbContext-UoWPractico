using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DbContext_UoW.Model;


namespace DbContext_UoW.Data
{
    public class MiDbContext : DbContext
    {
        // IMPORTANTE: inicializar para que no salga warning de null
        public DbSet<Producto> Productos { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer(
                "Server=localhost\\SQLEXPRESS;Database=RepoDemoDB;Trusted_Connection=True;TrustServerCertificate=True");
        }
    }
}
