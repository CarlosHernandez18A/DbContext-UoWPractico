using DbContext_UoW.Data;

namespace DbContext_UoW.Repository
{
    public class UnitOfWork
    {
        private MiDbContext _context;
        public ProductoRepository Productos { get; set; }

        public UnitOfWork()
        {
            _context = new MiDbContext();
            Productos = new ProductoRepository(_context);
        }

        public void Guardar()
        {
            _context.SaveChanges();
        }
    }
}