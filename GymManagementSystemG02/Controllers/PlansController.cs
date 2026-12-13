using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystemG02.Controllers
{
    public class PlansController : Controller
    {
        // BaseUrl/Plans/Test
        public IActionResult Test()
        {
            return View(); // Razor Page Test
        }
    }
}
