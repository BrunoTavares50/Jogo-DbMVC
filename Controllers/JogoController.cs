using JOGO_MVC.Models;
using JOGO_MVC.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace JOGO_MVC.Controllers
{
    [Route("[controller]")]
    public class JogoController : Controller
    {
        private readonly JogoRepository? _repository;

        public JogoController(JogoRepository repository)
        {
            _repository = repository;
        }

        public IActionResult Index()
        {
            List<Jogos> jogos = _repository.ObterJogos();
            return View(jogos);
        }
    }
}