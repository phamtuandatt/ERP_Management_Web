using Microsoft.AspNetCore.Mvc;

namespace ERP_Management_Web.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Dashboard()
        {
            return View();
        }
    }
}
