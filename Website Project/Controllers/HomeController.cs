using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Website_Project.Models;

namespace Website_Project.Controllers
{
    public class HomeController : Controller
    {
        //Home Page
        public IActionResult Index()
        {
            return View();
        }

        //Privacy Policy
        public IActionResult Privacy()
        {
            return View();
        }

        //About Page
        public IActionResult About()
        {
            return View();
        }

        //Gallery Page
        public IActionResult Gallery()
        {
            return View();
        }

        //Contact Page
        public IActionResult Contact()
        {
            return View();
        }

            [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
