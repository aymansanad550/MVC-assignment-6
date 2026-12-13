using Microsoft.AspNetCore.Mvc;
using GymManagementSystemG02.Models;

namespace GymManagementSystemG02.Controllers
{
    // CLR
    //[Route("[controller]")]
    public class ProductsController : Controller
    {
        public IActionResult Search(ProductFilter productFilter)
        {
            return Json(new { productFilter.Term, productFilter.Page, productFilter.MinPrice });
        }
    }
}
