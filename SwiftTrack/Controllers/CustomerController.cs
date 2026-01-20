using DeliveryTrackingSystem.Data;
using Microsoft.AspNetCore.Mvc;

namespace SwiftTrack.Controllers
{
    public class CustomerController : Controller
    {
        public readonly ApplicationDbContext _context;
        public CustomerController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult CustomerDashboard()
        {
            return View();
        }

        public IActionResult CustomerSupport()
        {
            return View();
        }
        public IActionResult CustomerTrackOrder()
        {
            return View();
        }

    }
}
