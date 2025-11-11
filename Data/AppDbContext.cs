using Mercadinho.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace Mercadinho.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Produto> Produtos { get; set; }

        public DbSet<Fornecedor> Fornecedores { get; set; }

        public DbSet<Categoria> Categorias { get; set; }
    }
}
