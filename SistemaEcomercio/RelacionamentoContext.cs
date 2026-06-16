using Microsoft.EntityFrameworkCore;
using SistemaEcomercio.Models;

namespace SistemaEcomercio
{
    public class RelacionamentoContext : DbContext
    {
        public RelacionamentoContext(DbContextOptions 
            options) : base(options)
        {
        }

        public DbSet<Produto> Produtos { get; set; }
        public DbSet<Categoria> Categorias  { get; set; }
        public DbSet<Cliente> Clientes  { get; set; }

    }


}
