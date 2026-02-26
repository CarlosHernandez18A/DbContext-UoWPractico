using System;
using DbContext_UoW.Model;

namespace DbContext_UoW.Repository
{
    public static class RepoUowDemo
    {
        public static void Run()
        {
            Console.WriteLine("=== DEMO REPOSITORY + UNIT OF WORK ===");

            UnitOfWork uow = new UnitOfWork();

            var p = new Producto { Nombre = "Mouse", Precio = 500 };
            uow.Productos.Agregar(p);
            uow.Guardar();

            Console.WriteLine("Agregado!");

            var lista = uow.Productos.ObtenerTodos();
            foreach (var item in lista)
            {
                Console.WriteLine(item.Id + " - " + item.Nombre + " - " + item.Precio);
            }
        }
    }
}