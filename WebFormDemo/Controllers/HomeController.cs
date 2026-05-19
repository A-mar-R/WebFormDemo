using Microsoft.AspNetCore.Mvc;
using WebFormDemo.Models;

namespace WebFormDemo.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Details(Employee employee)
        {
            return View(employee);
        }
    }
}
