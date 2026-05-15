using Microsoft.AspNetCore.Mvc;
using Douane.Data;
using Douane.Models;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;  

namespace Douane.Controllers
{
    public class AccountController : Controller
    {
        private readonly DouaneContext _context;

        public AccountController(DouaneContext context)
        {
            _context = context;
        }

        // GET: Account/Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var employee = await _context.Employees
                    .FirstOrDefaultAsync(e => e.Email == model.Email && e.Password == model.Password);

                if (employee != null)
                {
                    // Authentication successful, set up session or cookie as needed
                    // For example, you could use HttpContext.Session to store user information
                    HttpContext.Session.SetInt32("EmployeeId", employee.Id);
                    HttpContext.Session.SetString("EmployeeName", $"{employee.FirstName} {employee.LastName}");
                    HttpContext.Session.SetInt32("EmployeeRoleId", employee.IdRole);

                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                }
            }

            return View(model);
        }
    }
}