using JOGO_MVC.Contexts;
using JOGO_MVC.Models;

namespace JOGO_MVC.Repositories
{
    public class JogoRepository
    {
        private readonly JogoDBContext? _context;

        public JogoRepository(JogoDBContext context)
        {
            _context = context;
        }

        public List<Jogos> ObterJogos()
        {
            return _context.Jogos.ToList();
        }
    }
}