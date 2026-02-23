using Microsoft.AspNetCore.Mvc;

namespace SafaWebSitesi.Controllers
{
    public class YeteneklerimController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}