using Microsoft.AspNetCore.Mvc;

namespace EmployeeMgt.Web.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
