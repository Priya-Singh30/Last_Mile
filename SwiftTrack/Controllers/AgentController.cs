using DeliveryTrackingSystem.Data;
using Microsoft.AspNetCore.Mvc;
using SwiftTrack.Models;
using System.Diagnostics;

namespace SwiftTrack.Controllers
{
    public class AgentController : Controller
    {
        public readonly ApplicationDbContext _context;
        public AgentController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult AgentDashboard()
        {
            return View();
        }

        public IActionResult AgentRoute()
        {
            return View();
        }

        public IActionResult AgentProofOfDelivery()
        {
            return View();
        }
        public IActionResult AgentMyDeliveries()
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
