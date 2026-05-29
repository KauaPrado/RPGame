using Microsoft.EntityFrameworkCore;
using RPGame.Models; 

namespace RPGame.Data
{

    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Personagem> Personagens { get; set; }
        public DbSet<Classe> Classes { get; set; }
        public DbSet<Item> Itens { get; set; }
    }
}