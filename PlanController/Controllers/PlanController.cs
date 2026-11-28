using Microsoft.AspNetCore.Mvc;

namespace PlanController.Controllers
{
    public class PlanController : Controller
    {
        //Database Connection
        
        public IActionResult Index()
        {
            return View();
        }
       

    }
}
