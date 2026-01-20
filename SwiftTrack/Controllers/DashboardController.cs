using Microsoft.AspNetCore.Mvc;
using DeliveryTrackingSystem.Data;
using Microsoft.EntityFrameworkCore;
namespace SwiftTrack.Controllers
{
    public class DashboardController : Controller
    {
        
        [HttpGet]
        public IActionResult Admin()
        {
            if (HttpContext.Session.GetString("Role") != "ADMIN")
                return RedirectToAction("Login", "Auth");
            return View();
        }
        [HttpGet]
        public IActionResult Agent()
        {
            if (HttpContext.Session.GetString("Role") != "DELIVERY_AGENT")
                return RedirectToAction("Login", "Auth");
            return View();
        }
        [HttpGet]
        public IActionResult Customer()
        {
            if (HttpContext.Session.GetString("Role") != "CUSTOMER")
                return RedirectToAction("Login", "Auth");
            return View();
        }

        public IActionResult Calculator()
        {
            return View();
        }
        public IActionResult AssignShipment()
        {
            return View();
        }

        public IActionResult AddCustomer()
        {
            return View();
        }
        // Optional: If you want a main Dashboard home page later
        public IActionResult AddAgent()
        {
            return View();
        }
    }
}