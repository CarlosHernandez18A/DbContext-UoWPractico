using System.Collections.Generic;
using System.Linq;
using DbContext_UoW.Data;
using DbContext_UoW.Model;

namespace DbContext_UoW.Repository
{
    public class ProductoRepository : IProductoRepository
    {
        private MiDbContext _context;

        public ProductoRepository(MiDbContext context)
        {
            _context = context;
        }

        public List<Producto> ObtenerTodos()
        {
            return _context.Productos.ToList();
        }

        public void Agregar(Producto p)
        {
            _context.Productos.Add(p);
        }
    }
}