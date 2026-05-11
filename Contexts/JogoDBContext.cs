using JOGO_MVC.Models;
using Microsoft.EntityFrameworkCore;

namespace JOGO_MVC.Contexts
{
    public class JogoDBContext : DbContext
    {
        public JogoDBContext(DbContextOptions<JogoDBContext> options) : base(options){}

        public DbSet<Jogos> Jogos { get; set; }
    }
}