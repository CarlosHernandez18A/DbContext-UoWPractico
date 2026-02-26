using DbContext_UoW.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace DbContext_UoW.Repository
{
    public interface IProductoRepository
    {
        List<Producto> ObtenerTodos();
        void Agregar(Producto p);
    }
}