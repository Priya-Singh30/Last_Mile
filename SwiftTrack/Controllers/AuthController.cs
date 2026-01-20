using DeliveryTrackingSystem.Data;
using DeliveryTrackingSystem.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace SwiftTrack.Controllers
{
    public class AuthController : Controller
    {
        public readonly ApplicationDbContext _context;
        public AuthController(ApplicationDbContext context)
        {
            _context = context;
        }
        // GET: Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        // POST: Login
        [HttpPost]
        public IActionResult Login(string email, string password, string role)
        {
            try
            {
                var user = _context.Users
                    .FirstOrDefault(u =>
                        u.Email == email &&
                        u.PasswordHash == password &&
                        u.Role.ToUpper() == role.ToUpper());
                if (user == null)
                {
                    TempData["Error"] = "Invalid username, password, or role.";
                    return View();
                }
                //bool isPasswordValid = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
                //if (!isPasswordValid)
                //{
                //    TempData["Error"] = "Invalid username, password, or role.";
                //    return View();
                //}
                HttpContext.Session.SetString("Username", user.Username);
                HttpContext.Session.SetString("Role", user.Role);
                if (user.Role == "Admin")
                    return RedirectToAction("AdminDashboard", "Admin");
                if (user.Role == "Agent")
                    return RedirectToAction("AgentDashboard", "Agent");
                if (user.Role == "Customer")
                    return RedirectToAction("CustomerDashboard", "Customer");
                TempData["Error"] = "Role not recognized.";
                return View();
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Login failed: " + ex.Message;
                return View();
            }
        }
        
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Auth");
        }


        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(User user)
        {
            // 1️⃣ Model validation
            if (!ModelState.IsValid)
                return View(user);
            // 2️⃣ Password match check
            if (user.Password != user.ConfirmPassword)
            {
                ViewBag.Error = "Passwords do not match";
                return View(user);
            }
            // 3️⃣ Email uniqueness check
            var existingUser = _context.Users.FirstOrDefault(u => u.Email == user.Email);
            if (existingUser != null)
            {
                ViewBag.Error = "Email already registered";
                return View(user);
            }
            // 4️⃣ Hash password
            var hasher = new PasswordHasher<User>();
            user.PasswordHash = hasher.HashPassword(user, user.Password);
            // 5️⃣ Save to database
            _context.Users.Add(user);
            _context.SaveChanges();
            // 6️⃣ Role-based dashboard redirect
           
            if (user.Role == "Agent")
            {
                return RedirectToAction("AgentDashboard", "Agent");
            }
            else // Customer
            {
                return RedirectToAction("CustomerDashboard", "Dashboard");
            }
        }
        //Register NEW USER

        // GET: /Auth/Register
        //public IActionResult Register()
        //{
        //    return View();
        //}

        //// POST: /Auth/Register
        //[HttpPost]
        //public async Task<IActionResult> Register(string fullName, string email, string password, string role)
        //{
        //    try
        //    {
        //        // 1. Basic Validation
        //        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        //        {
        //            TempData["Error"] = "All fields are required.";
        //            return View();
        //        }

        //        // 2. Check if user already exists
        //        var existingUser = _context.Users.FirstOrDefault(u => u.Username == email);
        //        if (existingUser != null)
        //        {
        //            TempData["Error"] = "Email is already registered.";
        //            return View();
        //        }
        //        return RedirectToAction("Login");

        //        // 3. Create User Object
        //        var user = new User
        //        {
        //            Username = fullName,
        //            Email = email, // Using email as the login username
        //            Role = role ?? "CUSTOMER", // Default to Customer if role is null
        //                                       // Use BCrypt to hash the password before saving
        //            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
        //            CreatedAt = DateTime.Now
        //        };

        //        // 4. Save to Database
        //        _context.Users.Add(user);
        //        await _context.SaveChangesAsync();

        //        TempData["Success"] = "Registration successful! Please login.";
        //        return RedirectToAction("Login");
        //    }
        //    catch (Exception ex)
        //    {
        //        TempData["Error"] = "Registration failed: " + ex.Message;
        //        return View();
        //    }
        //}
    }
}
