using Microsoft.AspNetCore.Mvc;

namespace Prova2.Web.Controllers
{
    public class CreditosController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}