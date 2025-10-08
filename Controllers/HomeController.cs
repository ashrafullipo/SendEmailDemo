using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SendEmailDemo.HelperClass;
using SendEmailDemo.Models;

namespace SendEmailDemo.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        //-------------------------------------------------------------------------------------

        [HttpPost]
        public IActionResult sendMail(string to, string subject, string message)
        {
            EmailHelper helper = new EmailHelper();
            bool res = helper.sendMail(to, subject, message);
            if (res)
            {
                TempData["Message"] = "Mail sent successfully.";
                return RedirectToAction("Index");
            }

            TempData["Message"] = "Unable to send mail.";
            return RedirectToAction("Index");
        }

        //-------------------------------------------------------------------------------------


        public IActionResult Privacy()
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
