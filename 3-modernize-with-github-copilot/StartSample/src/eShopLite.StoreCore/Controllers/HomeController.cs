
using Microsoft.AspNetCore.Mvc;

namespace eShopLite.StoreCore.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }
    }
}