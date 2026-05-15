using JOGO_MVC.Models;
using JOGO_MVC.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace JOGO_MVC.Controllers
{
    public class JogoController : Controller
    {
        private readonly JogoRepository _repository;

        public JogoController(JogoRepository repository)
        {
            _repository = repository;
        }

        public IActionResult Index()
        {
            @ViewData["Title"] = "Lista";
            List<Jogos> jogos = _repository.ObterJogos();
            ViewBag.TotalJogos = jogos.Count;
            return View(jogos);
        }

        [HttpGet]
        public IActionResult Cadastro()
        {
            ViewData["Title"] = "Cadastro";
            return View();
        }

        [HttpPost]
        public IActionResult Cadastro(Jogos j)
        {
            string notaString = Request.Form["nota"].ToString().Replace(".", ",");

            if (decimal.TryParse(notaString, out var notaConvertida))
            {
                j.Nota = notaConvertida;
            }

            string tamanhoString = Request.Form["tamanhoGB"].ToString().Replace(".", ",");

            if (decimal.TryParse(notaString, out var tamanhoConvertido))
            {
                j.TamanhoGB = tamanhoConvertido;
            }

            _repository.Adicionar(j);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Remover(int id)
        {
            var jogo = _repository.BuscarPorId(id);
            _repository.Remover(jogo);
            return RedirectToAction("Index");
        }

        // GET — só busca e exibe o form
        [HttpGet]
        public IActionResult Atualizar(int id)
        {
            var jogo = _repository.BuscarPorId(id);

            if (jogo == null)
                return NotFound();

            return View(jogo); // ← só retorna a view, sem atualizar nada
        }

        // POST — aqui sim salva as alterações
        [HttpPost]
        public IActionResult Editar(Jogos jogo)
        {
            _repository.Atualizar(jogo);
            return RedirectToAction("Index");
        }
    }
}