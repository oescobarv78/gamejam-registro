using GameJamRegistro.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc;

namespace GameJamRegistro.Controllers
{
    public class RegistroController : Controller
    {
        public IActionResult Formulario()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Formulario(Jugador jugador)
        {
            if (jugador.PagoMatricula)
            {
                ViewBag.Mensaje = "Ha completado su registro.";
            }
            else
            {
                ViewBag.Mensaje = "Ud aun no ha completado su pago.";
            }

            return View();
        }
    }
}
