using Microsoft.AspNetCore.Mvc;
using SistemaAgendamentos.Models;

namespace SistemaAgendamentos.Controllers
{
    public class AgendamentoController : Controller
    {
        private static List<Agendamento> agendamentos = new List<Agendamento>();

            private static List<Servico> servicos = new List<Servico>()
            {
                new Servico{Id = 1, Nome = "Corte"},
                new Servico{Id = 2, Nome = "Barba"}
            };
            private static List<Barbeiro> barbeiros = new List<Barbeiro>(){
                new Barbeiro {Id = 1, Nome = "João", Ativo = true},
                new Barbeiro {Id = 2, Nome = "Lucas" , Ativo = true}
            };

        [HttpGet]
        public IActionResult Index()
        {
            ViewBag.Servicos = servicos;
            ViewBag.Barbeiros = barbeiros;
            return View(agendamentos);
        }
        
        [HttpPost]
        public IActionResult Create(Agendamento agendamento)
        {
            agendamentos.Add(agendamento);
            return RedirectToAction("Confirmacao");
        }
        public IActionResult Confirmacao()
        {
            return View();
        }
        public IActionResult Create()
        {
            

            ViewBag.Servicos = servicos;
            ViewBag.Barbeiros = barbeiros.Where(b => b.Ativo).ToList();
            return View();
        }

    }
}
