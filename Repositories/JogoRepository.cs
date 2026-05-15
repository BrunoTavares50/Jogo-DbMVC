using JOGO_MVC.Contexts;
using JOGO_MVC.Models;

namespace JOGO_MVC.Repositories
{
    public class JogoRepository
    {
        private readonly JogoDBContext _context;

        public JogoRepository(JogoDBContext context)
        {
            _context = context;
        }

        public List<Jogos> ObterJogos()
        {
            return _context.Jogos.ToList();
        }

        public void Adicionar(Jogos j)
        {
            _context.Jogos.Add(j);
            _context.SaveChanges();
        }

        public void Remover(Jogos j)
        {
            _context.Jogos.Remove(j);
            _context.SaveChanges();
        }

        public void Atualizar(Jogos j)
        {
            var novoObj = _context.Jogos.FirstOrDefault(x => x.Id == j.Id);

            novoObj.Titulo = j.Titulo;
            
            _context.SaveChanges();
        }

        public Jogos BuscarPorId(int id)
        {
            return _context.Jogos.FirstOrDefault(j => j.Id == id);
        }
    }
}