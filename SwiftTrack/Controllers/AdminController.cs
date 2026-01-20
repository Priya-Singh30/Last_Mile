using DeliveryTrackingSystem.Data;
using DeliveryTrackingSystem.Models;
using DeliveryTrackingSystem.ViewModel;

using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Rotativa.AspNetCore;
using SwiftTrack.Service;
using SwiftTrack.ViewModel;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
 

namespace SwiftTrack.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly DistanceService _distanceService;
        
        public AdminController(ApplicationDbContext context, DistanceService distanceService)
        {
            _context = context;
            _distanceService = distanceService;
            
        }
        public IActionResult AdminDashboard()
        {
            var model = new AdminDashboardVM
            {

                TotalDeliveries = _context.Deliveries.Count(),
                ActiveAgents = _context.Users.Count(u => u.Role == "Agent"),
                TotalCustomers = _context.Users.Count(u => u.Role == "Customer"),
                PendingDeliveries = _context.Deliveries.Count(d => d.Status == "Pending")
            };
            return View(model);
        }

        public IActionResult AdminDeliveries(string status)
        {
            var query =
                from d in _context.Deliveries
                join c in _context.Users
                    on d.CustomerId equals c.UserId
                join a in _context.Users
                    on d.AssignedAgentId equals a.UserId into agentJoin
                from a in agentJoin.DefaultIfEmpty()   // LEFT JOIN
                select new AdminDeliveryVM
                {
                    OrderNumber = d.OrderNumber,
                    CustomerName = c.Username,
                    AgentName = a != null ? a.Username : "Unassigned",
                    Address = d.Address,
                    Status = d.Status,
                    ETA = d.ETA.HasValue ? d.ETA.Value.ToString(@"hh\:mm") : "-"
                };

            if (!string.IsNullOrEmpty(status) && status != "All")
            {
                query = query.Where(x => x.Status == status);
            }
            ViewBag.SelectedStatus = status ?? "All";
            return View(query.ToList());   // ✅ NO CRASH GUARANTEED
        }

        [HttpGet]
        public IActionResult AddAgent()
        {
            var agents = _context.Users.Where(u => u.Role == "Agent").ToList();
            return View(agents);
        }
        [HttpPost]
        public IActionResult AddAgent(string FirstName, string LastName, string Email, string Phone, string Password, string Role, string Notes)
        {
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(Password);
            var user = new User
            {
                Username = FirstName + " " + LastName,
                Email = Email,
                PasswordHash = passwordHash,
                Role = "Agent",          // "Agent"
                CreatedAt = DateTime.Now
            };
            _context.Users.Add(user);
            _context.SaveChanges();
            return RedirectToAction("AdminAgents");
            Console.WriteLine("New agent added: " + user.Username);
        }

        public IActionResult AdminAgents()
        {
            return View();
        }
        public IActionResult AdminCustomer()
        {
            return View();
        }
        public IActionResult AdminBilling()
        {
            return View();
        }
        
        
        [HttpGet]
        public IActionResult AddDelivery()
        {
            ViewBag.Cutomers = _context.Users.Where(u => u.Role == "Customer").ToList();
            ViewBag.Cutomers = _context.Users.Where(u => u.Role == "Agent").ToList();
            return View();
        }
        [HttpPost]
        public IActionResult AddDelivery(AddDeliveryVM model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var delivery = new Delivery
            {
                OrderNumber = model.OrderNumber,
                Address = model.Destination,          // 🔴 Destination → Address
                Status = model.Status,
                DeliveryDate = model.DeliveryDate,
                ETA = model.ETA,
                Notes = model.Notes,
            };
            _context.Deliveries.Add(delivery);
            _context.SaveChanges();   // ✅ THIS WAS MISSING / NOT HITTING
            return RedirectToAction("AdminDeliveries");

        }
   
        public IActionResult AddCustomer()
        {
            return View();
        }


        //Calculate Invoice and Generate PDF
        [HttpGet]
        public IActionResult CreateInvoice()
        {
            return View(new CreateInvoiceVM());
        }

        [HttpPost]
        public async Task<IActionResult> CreateInvoice(CreateInvoiceVM vm)
        {
            var invoice = new Invoice
            {
                InvoiceNumber = "INV-" + DateTime.Now.Ticks,
                PickupPincode = vm.PickupPincode,
                DropPincode = vm.DropPincode,
                DistanceKm = vm.DistanceKm,
                Weight = vm.Weight,
                ShippingCost = vm.ShippingCost,
                PaymentStatus = "Pending",
                GeneratedAt = DateTime.Now
            };
            _context.Invoices.Add(invoice);
            _context.SaveChanges();
            return RedirectToAction("InvoicePdf", new { id = invoice.InvoiceId });
        }
        public async Task<IActionResult> Calculate(CreateInvoiceVM vm)
        {
            if (!ModelState.IsValid)
                return View(vm);
            // 🔹 Get Lat/Lng
            var pickup = await _distanceService.GetLatLng(vm.PickupPincode);
            var drop = await _distanceService.GetLatLng(vm.DropPincode);
            // 🔹 Distance
            double distanceKm = _distanceService.CalculateDistance(
                pickup.lat, pickup.lng,
                drop.lat, drop.lng
            );
            // 🔹 Cost Logic
            decimal baseCost = 50;
            decimal costPerKm = 10;
            decimal weightCharge = (decimal)vm.Weight * 5;
            decimal shippingCost =
                baseCost +
                (decimal)distanceKm * costPerKm +
                weightCharge;
            vm.DistanceKm = Math.Round(distanceKm, 2);
            vm.ShippingCost = Math.Round(shippingCost, 2);
           
            return View("CreateInvoice", vm);
        }

        // GET: Generate PDF view for invoice
        public IActionResult InvoicePdf(int id)
        {
            var invoice = _context.Invoices.FirstOrDefault(i => i.InvoiceId == id);
            if (invoice == null)
            {
                return NotFound();
            }
            return View(invoice);
        }

        [HttpGet]
        public IActionResult DownloadInvoicePdf(int id)
        {
            // 1️⃣ Invoice DB se lao
            var invoice = _context.Invoices.FirstOrDefault(i => i.InvoiceId == id);
            if (invoice == null)
                return NotFound();
            // 2️⃣ HTML ko string banao (simple example)
            string html = $@"
<html>
<body style='font-family: Arial'>
<h2>Invoice</h2>
<p><b>Invoice No:</b> {invoice.InvoiceNumber}</p>
<p><b>Date:</b> {invoice.GeneratedAt:dd MMM yyyy}</p>
<hr/>
<p>Pickup: {invoice.PickupPincode}</p>
<p>Drop: {invoice.DropPincode}</p>
<p>Distance: {invoice.DistanceKm} km</p>
<p>Weight: {invoice.Weight} kg</p>
<p>Status: {invoice.PaymentStatus}</p>
<h3>Total: ₹ {invoice.ShippingCost}</h3>
</body>
</html>";
            // 3️⃣ HTML → PDF (simple text PDF)
            var pdfBytes = System.Text.Encoding.UTF8.GetBytes(html);
            // 4️⃣ Direct download
            return File(
                pdfBytes,
                "application/octet-stream",
                
                $"Invoice_{invoice.InvoiceNumber}.pdf"
            );
        }

        
    }
}
