using Microsoft.AspNetCore.Mvc;
using SistemaAgendamentos.Models;

namespace SistemaAgendamentos.Controllers
{
    public class ClienteController : Controller
    {
        public static List<Cliente> Clientes = new List<Cliente>();

        public IActionResult Index()
        {

            return View(Clientes);
        }
    }
}
