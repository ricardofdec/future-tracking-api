using future_tracking_api.Models;
using Microsoft.AspNetCore.Mvc;

namespace future_tracking_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoutesController : ControllerBase
    {
        [HttpPost]
        public IActionResult SaveRoute([FromBody] RouteModel route)
        {
            // Salve em banco ou arquivo, conforme sua lógica.
            // Aqui, vamos simular o salvamento:
            Console.WriteLine($"Rota salva: {route.Name}");
            return Ok(route);
        }
    }
}
