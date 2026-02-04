using _30_Admin_Panel_Project.Filters;
using _30_Admin_Panel_Project.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace _30_Admin_Panel_Project.Controllers
{
    [SessionAuth] // Apply authentication filter to all actions
    public class AdminController : Controller
    {
        private readonly AdminPanelProjectContext dbContext;

        public AdminController(AdminPanelProjectContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalEmployees = await dbContext.Employees.CountAsync();
            ViewBag.TotalStudents = await dbContext.Students.CountAsync();
            ViewBag.TotalTeachers = await dbContext.Teachers.CountAsync();

            return View();
        }
    }
}
