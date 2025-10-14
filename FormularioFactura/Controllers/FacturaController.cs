using Microsoft.AspNetCore.Mvc;

namespace FormularioFactura.Controllers
{
    public class FacturaController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
