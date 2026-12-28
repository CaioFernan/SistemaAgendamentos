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
            private static List<Barbeiro> barbeiros = new List<Barbeiro>()
            {
                new Barbeiro {Id = 1, Nome = "João", Ativo = true},
                new Barbeiro {Id = 2, Nome = "Lucas" , Ativo = true}
            };

        [HttpGet]
        public IActionResult Index()
        {
            ViewBag.Clientes = ClienteController.Clientes;
            ViewBag.Servicos = servicos;
            ViewBag.Barbeiros = barbeiros;
            return View(agendamentos);
        }
        
        [HttpPost]
        public IActionResult Create(Agendamento agendamento, string ClienteNome, string ClienteCpf, string ClienteTelefone)
        {
            var cliente = ClienteController.Clientes.FirstOrDefault(c => c.Cpf == ClienteCpf);
            if(cliente == null)
            {
                cliente = new Cliente{Id = ClienteController.Clientes.Count + 1, Cpf = ClienteCpf, Nome = ClienteNome, Telefone = ClienteTelefone};
                ClienteController.Clientes.Add(cliente);
            }
            agendamento.ClienteId = cliente.Id;
            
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
