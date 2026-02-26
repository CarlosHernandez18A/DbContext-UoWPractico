using System;
using System.Linq;
using DbContext_UoW.Data;
using DbContext_UoW.Model;

namespace DbContext_UoW.DbContextDemo
{
    public static class DirectDemo
    {
        public static void Run()
        {
            Console.WriteLine("=== DEMO DBCONTEXT DIRECTO ===");

            using (var db = new MiDbContext())
            {
                var p = new Producto { Nombre = "Laptop", Precio = 15000 };
                db.Productos.Add(p);
                db.SaveChanges();

                Console.WriteLine("Agregado!");

                var lista = db.Productos.ToList();
                foreach (var item in lista)
                {
                    Console.WriteLine(item.Id + " - " + item.Nombre + " - " + item.Precio);
                }
            }
        }
    }
}