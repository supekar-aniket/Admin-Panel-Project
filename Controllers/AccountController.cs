using _30_Admin_Panel_Project.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace _30_Admin_Panel_Project.Controllers
{
    public class AccountController : Controller
    {
        private readonly AdminPanelProjectContext dbContext;

        public AccountController(AdminPanelProjectContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(Admin admin)
        {
            try
            {
                var validAdmin = await dbContext.Admins.FirstOrDefaultAsync(x => x.Email == admin.Email && x.Password == admin.Password);

                if (validAdmin != null)
                {
                    HttpContext.Session.SetString("AdminUserName",validAdmin.Email);
                    return RedirectToAction("Index","Admin");
                }

                ModelState.Clear(); // ✅ Clear all other model errors
                ModelState.AddModelError("", "Invalid username or password !!!");
                return View(admin);
            }
            catch (Exception ex)
            {
                ModelState.Clear(); // ✅ Clear model errors before adding a new one
                ModelState.AddModelError("", "Something went wrong. Please try again. !!!");
                return View(admin);
            }
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Remove("AdminUserName");
            return RedirectToAction("Login", "Account");
        }

    }
}
