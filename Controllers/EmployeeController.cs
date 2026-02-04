using _30_Admin_Panel_Project.Filters;
using _30_Admin_Panel_Project.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NuGet.DependencyResolver;

namespace _30_Admin_Panel_Project.Controllers
{
    [SessionAuth] // Apply authentication filter to all actions
    public class EmployeeController : Controller
    {
        private readonly AdminPanelProjectContext dbContext;

        public EmployeeController(AdminPanelProjectContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var empData = await dbContext.Employees.ToListAsync();

                return View(empData);
            } 
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An occur while fetching Employee data !!!");
                return View(new List<Employee>());
            }
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Employee employee)
        {
            if (employee == null)
            {
                ModelState.AddModelError("", "Employee data is required.");
                return View();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    bool empExist = await dbContext.Employees.AnyAsync(x => x.Email == employee.Email);

                    if (empExist)
                    {
                        ModelState.AddModelError("", "A Employee with this email already exist!!!");
                        return View(employee);
                    }

                    await dbContext.Employees.AddAsync(employee);
                    await dbContext.SaveChangesAsync();

                    return RedirectToAction("Index","Employee");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "An error occur while add new Employee record !!!");
                    return RedirectToAction("Index", "Employee");
                }
            }

            return View(employee);
            
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                ModelState.AddModelError("", "Employee data is Not found !!!");
                return View();
            }

            try
            {
                var empData = await dbContext.Employees.FindAsync(id);

                if (empData != null)
                {
                    return View(empData);
                }

                return RedirectToAction("Index","Employee");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("","An error occur while fecting Employee Data !!!");
                return RedirectToAction("Index", "Employee");
            }

        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                ModelState.AddModelError("", $"Record with this id:{id} is not found!!!");
                return View();
            }

            try
            {
                var empData = await dbContext.Employees.FindAsync(id);

                if(empData != null)
                {
                    return View(empData);
                }

                return RedirectToAction("Index", "Employee");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occur while fetching Employee data !!!");
                return RedirectToAction("Index", "Employee");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int? id,Employee employee)
        {
            if (id != employee.Id)
            {
                ModelState.AddModelError("", $"Record with this id:{id} is not found!!!");
                return View();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    dbContext.Employees.Update(employee);
                    await dbContext.SaveChangesAsync();

                    return RedirectToAction("Index", "Employee");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "An error occur while updating Employee data!!!");
                    return View(employee);
                }
            }

            return View(employee);

        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                ModelState.AddModelError("", $"Record with this id:{id} is not found!!!");
                return View();
            }

            try
            {
                var empData = await dbContext.Employees.FindAsync(id);

                if (empData != null)
                {
                    return View(empData);
                }

                return RedirectToAction("Index", "Employee");
            } 
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occur while fetching Employee data !!!");
                return RedirectToAction("Index", "Employee");
            }
        }

        [HttpPost,ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirm(int? id)
        {
            try
            {
                var empData = await dbContext.Employees.FindAsync(id);

                if (empData != null)
                {
                    dbContext.Employees.Remove(empData);
                }

                await dbContext.SaveChangesAsync();
                return RedirectToAction("Index", "Employee");
            } 
            catch (Exception ex)
            {
                ModelState.AddModelError("","An error occur while deleting the Employee record !!!");
                return RedirectToAction("Index", "Employee");
            }

        }

    }
}
