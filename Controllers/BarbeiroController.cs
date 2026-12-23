using Microsoft.AspNetCore.Mvc;
using SistemaAgendamentos.Models;

namespace SistemaAgendamentos.Controllers
{
    public class BarbeiroController : Controller
    {
        // GET: BarbeiroController
        public ActionResult Index()
        {
            List<Barbeiro> listaDebarbeiros = new List<Barbeiro>();
            listaDebarbeiros.Add(new Barbeiro {Nome = "Felipe", Ativo = true});
            listaDebarbeiros.Add(new Barbeiro {Nome = "Carlos", Ativo = true});
            listaDebarbeiros.Add(new Barbeiro {Nome = "Lucas", Ativo = true});
            listaDebarbeiros.Add(new Barbeiro {Nome = "Jonas", Ativo = false});
            return View(listaDebarbeiros);
        }

    }
}
