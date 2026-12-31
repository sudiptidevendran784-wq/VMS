using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VisitorManagementSystem.Data;
using VisitorManagementSystem.Models;

namespace VisitorManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<HomeController> _logger;
        private readonly IConfiguration _configuration;

        public HomeController(
            ApplicationDbContext context,
            ILogger<HomeController> logger,
            IConfiguration configuration)
        {
            _context = context;
            _logger = logger;
            _configuration = configuration;
        }
        

   
[HttpGet]
public async Task<IActionResult> AdminDashboard()
{
    if (HttpContext.Session.GetInt32("AdminId") == null)
    {
        return RedirectToAction("AdminLogin");
    }

    int totalVisitors = await _context.Visitors.CountAsync();

    int visitorsInside = await _context.Visits
        .CountAsync(v => v.CheckOutTime == null);

    int totalVisits = await _context.Visits.CountAsync();

    var visitorRecords = await _context.Visits
        .Include(v => v.Visitor)
        .OrderByDescending(v => v.CheckInTime)
        .Take(5)
        .ToListAsync();

    ViewBag.TotalVisitors = totalVisitors;
    ViewBag.VisitorsInside = visitorsInside;
    ViewBag.TotalVisits = totalVisits;
    ViewBag.VisitorRecords = visitorRecords;

    return View();
}

        // HOME PAGE
        public IActionResult Index()
        {
            return View();
        }

        
// NEW VISITOR REGISTRATION - GET
[HttpGet]
public IActionResult Register()
{
    return View();
}

// NEW VISITOR REGISTRATION - POST
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Register(Visitor visitor)
{
    // Combine first name and last name
    visitor.FullName = $"{visitor.FirstName} {visitor.LastName}".Trim();

    if (!ModelState.IsValid)
        return View(visitor);

    bool mobileExists = await _context.Visitors
        .AnyAsync(v => v.MobileNumber == visitor.MobileNumber);

    if (mobileExists)
    {
        ViewBag.Error = "This mobile number is already registered.";
        return View(visitor);
    }

    _context.Visitors.Add(visitor);
    await _context.SaveChangesAsync();

    TempData["RegisterSuccess"] =
        "Registration successful! You can now login.";

    return RedirectToAction("ExistingVisitor");
}

        // EXISTING VISITOR LOGIN - GET
        [HttpGet]
        public IActionResult ExistingVisitor()
        {
            return View();
        }

        // EXISTING VISITOR LOGIN - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ExistingVisitor(string mobileNumber)
        {
            var visitor = await _context.Visitors
                .FirstOrDefaultAsync(v => v.MobileNumber == mobileNumber);

            if (visitor == null)
            {
                ViewBag.Error =
                    "Mobile number not registered. Please register first.";

                return View();
            }

            HttpContext.Session.SetInt32("VisitorId", visitor.VisitorId);
            HttpContext.Session.SetString("VisitorName", visitor.FullName);

            return RedirectToAction("VisitorDashboard");
        }

        // VISITOR DASHBOARD
        [HttpGet]
        public IActionResult VisitorDashboard()
        {
            int? visitorId = HttpContext.Session.GetInt32("VisitorId");

            if (visitorId == null)
                return RedirectToAction("ExistingVisitor");

            ViewBag.VisitorName =
                HttpContext.Session.GetString("VisitorName");

            return View();
        }

        // CHECK-IN - GET
        [HttpGet]
        public IActionResult CheckIn()
        {
            if (HttpContext.Session.GetInt32("VisitorId") == null)
                return RedirectToAction("ExistingVisitor");

            return View();
        }

        // CHECK-IN - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CheckInPost()
        {
            int? visitorId = HttpContext.Session.GetInt32("VisitorId");

            if (visitorId == null)
                return RedirectToAction("ExistingVisitor");

            bool alreadyInside = await _context.Visits
                .AnyAsync(v =>
                    v.VisitorId == visitorId.Value &&
                    v.CheckOutTime == null);

            if (alreadyInside)
            {
                ViewBag.Error = "You are already checked in!";
                return View("CheckIn");
            }

            var visit = new Visit
            {
                VisitorId = visitorId.Value,
                CheckInTime = DateTime.Now,
                Status = "Inside"
            };

            _context.Visits.Add(visit);
            await _context.SaveChangesAsync();

            TempData["CheckInSuccess"] =
                "Check-in successful! Welcome.";

            return RedirectToAction("CheckInSuccess");
        }

        // CHECK-IN SUCCESS
        [HttpGet]
        public IActionResult CheckInSuccess()
        {
            if (HttpContext.Session.GetInt32("VisitorId") == null)
                return RedirectToAction("ExistingVisitor");

            return View();
        }

        // CHECK-OUT - GET
        [HttpGet]
        public IActionResult CheckOut()
        {
            if (HttpContext.Session.GetInt32("VisitorId") == null)
                return RedirectToAction("ExistingVisitor");

            return View();
        }

        // CHECK-OUT - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CheckOutPost()
        {
            int? visitorId = HttpContext.Session.GetInt32("VisitorId");

            if (visitorId == null)
                return RedirectToAction("ExistingVisitor");

            var visit = await _context.Visits
                .FirstOrDefaultAsync(v =>
                    v.VisitorId == visitorId.Value &&
                    v.CheckOutTime == null);

            if (visit == null)
            {
                ViewBag.Error =
                    "No active check-in found for this visitor.";

                return View("CheckOut");
            }

            visit.CheckOutTime = DateTime.Now;
            visit.Status = "Completed";

            await _context.SaveChangesAsync();

            TempData["CheckOutSuccess"] =
                "Check-out successful! Thank you.";

            return RedirectToAction("CheckOutSuccess");
        }

        // CHECK-OUT SUCCESS
        [HttpGet]
        public IActionResult CheckOutSuccess()
        {
            if (HttpContext.Session.GetInt32("VisitorId") == null)
                return RedirectToAction("ExistingVisitor");

            return View();
        }

        // ADMIN LOGIN - GET
        [HttpGet]
        public IActionResult AdminLogin()
        {
            return View();
        }

        // ADMIN LOGIN - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AdminLogin(
            string username,
            string password)
        {
            var admin = await _context.Admins
                .FirstOrDefaultAsync(a => a.Username == username);

            if (admin == null)
            {
                ViewBag.Error = "Invalid username or password.";
                return View();
            }

            var hasher = new PasswordHasher<Admin>();

            var result = hasher.VerifyHashedPassword(
                admin,
                admin.PasswordHash,
                password
            );

            if (result == PasswordVerificationResult.Failed)
            {
                ViewBag.Error = "Invalid username or password.";
                return View();
            }

            HttpContext.Session.SetInt32("AdminId", admin.AdminId);

            return RedirectToAction("AdminDashboard");
        }

        
        // VISITOR RECORDS


public async Task<IActionResult> VisitorRecords()
{
    if (HttpContext.Session.GetInt32("AdminId") == null)
    {
        return RedirectToAction("AdminLogin");
    }

    var records = await _context.Visits
        .Include(v => v.Visitor)
        .OrderByDescending(v => v.CheckInTime)
        .ToListAsync();

    ViewBag.VisitorRecords = records;
    ViewBag.TotalVisits = records.Count;
    ViewBag.InsideCount = records.Count(v => v.CheckOutTime == null);
    ViewBag.CompletedCount = records.Count(v => v.CheckOutTime != null);

    return View();
}


// VISITOR REPORT

public async Task<IActionResult> VisitorReport(
    DateTime? fromDate,
    DateTime? toDate)
{
    if (HttpContext.Session.GetInt32("AdminId") == null)
    {
        return RedirectToAction("AdminLogin");
    }

    ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd") ?? "";
    ViewBag.ToDate = toDate?.ToString("yyyy-MM-dd") ?? "";
    ViewBag.HasSearched = false;

    if (!fromDate.HasValue || !toDate.HasValue)
    {
        return View();
    }

    if (fromDate.Value.Date > DateTime.Today ||
        toDate.Value.Date > DateTime.Today)
    {
        ViewBag.Error = "Future dates are not allowed.";
        return View();
    }

    if (fromDate.Value.Date > toDate.Value.Date)
    {
        ViewBag.Error = "From Date cannot be later than To Date.";
        return View();
    }

    var startDate = fromDate.Value.Date;
    var endDate = toDate.Value.Date.AddDays(1);

    var records = await _context.Visits
        .Include(v => v.Visitor)
        .Where(v => v.CheckInTime >= startDate &&
                    v.CheckInTime < endDate)
        .OrderByDescending(v => v.CheckInTime)
        .ToListAsync();

    ViewBag.VisitorRecords = records;
    ViewBag.HasSearched = true;

    return View();
}


// MANAGE VISITORS

public async Task<IActionResult> ManageVisitors()
{
    if (HttpContext.Session.GetInt32("AdminId") == null)
    {
        return RedirectToAction("AdminLogin");
    }

    var visitors = await _context.Visitors
        .OrderByDescending(v => v.VisitorId)
        .ToListAsync();

    ViewBag.Visitors = visitors;

    return View();
}


// ADMIN LOGOUT

[HttpPost]
[ValidateAntiForgeryToken]
public IActionResult AdminLogout()
{
    HttpContext.Session.Remove("AdminId");

    return RedirectToAction("AdminLogin");
}

        // PRIVACY
        public IActionResult Privacy()
        {
            return View();
        }

        // ERROR
        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id
                    ?? HttpContext.TraceIdentifier
            });
        }
    }
}
