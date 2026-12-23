using Microsoft.AspNetCore.Mvc;
using SistemaAgendamentos.Models;

namespace SistemaAgendamentos.Controllers
{
    public class ServicoController : Controller
    {
        // GET: ServicoController

        public IActionResult Index()
        {
            List<Servico> listadeServico = new List<Servico>();
            listadeServico.Add(new Servico {Nome = "Corte", Preco = 35m, DuracaoMinutos = 30 });
            listadeServico.Add(new Servico {Nome = "Barba", Preco = 35m, DuracaoMinutos = 30 });
            listadeServico.Add(new Servico {Nome = "Sobrancelha", Preco = 35m, DuracaoMinutos = 30 });
            return View(listadeServico);
        }
    }
}
