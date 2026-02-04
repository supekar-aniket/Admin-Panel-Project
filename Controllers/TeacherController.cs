using _30_Admin_Panel_Project.Filters;
using _30_Admin_Panel_Project.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace _30_Admin_Panel_Project.Controllers
{
    [SessionAuth] // Apply authentication filter to all actions
    public class TeacherController : Controller
    {
        private readonly AdminPanelProjectContext dbContext;

        public TeacherController(AdminPanelProjectContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var teachData = await dbContext.Teachers.ToListAsync();

                return View(teachData);
            } 
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occur while fectching Teachers data.");
                return View(new List<Teacher>());
            }
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Teacher teacher)
        {
            if (teacher == null)
            {
                return BadRequest("Teachers data is required!!!");
            }

            if(ModelState.IsValid)
            {
                try
                {
                    bool teacherExist = await dbContext.Teachers.AnyAsync(x => x.Email == teacher.Email);

                    if (teacherExist)
                    {
                        ModelState.AddModelError("", "A Teacher with this email already exist!!!");
                        return View(teacher);
                    }

                    await dbContext.Teachers.AddAsync(teacher);
                    await dbContext.SaveChangesAsync();

                    return RedirectToAction("Index","Teacher");

                } catch (Exception ex)
                {
                    ModelState.AddModelError("","An error occured while add new Teachers record.");
                    return View(teacher);
                }
            }

            return View(teacher);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var teacherData = await dbContext.Teachers.FindAsync(id);

                if (teacherData == null)
                {
                    return NotFound();
                }

                return View(teacherData);

            } catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occur while fetching Teacher data !!!");
                return RedirectToAction("Index", "Teacher");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int? id,Teacher teacher)
        {
            if (id != teacher.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    dbContext.Teachers.Update(teacher);
                    await dbContext.SaveChangesAsync();

                    return RedirectToAction("Index", "Teacher");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "An error occur while updating Teachers data!!!");
                    return View(teacher);
                }
            }

            return View(teacher);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if(id == null)
            {
                return NotFound();
            }

            try
            {
                var teachersData = await dbContext.Teachers.FindAsync(id);

                if (teachersData == null)
                {
                    return NotFound();
                }

                return View(teachersData);
            }
            catch(Exception ex)
            {
                ModelState.AddModelError("", "An error occur while fetching Teachers data !!!");
                return RedirectToAction("Index", "Teacher");
            }

        }

        public async Task<IActionResult> Delete(int? id)
        {
            if(id == null)
            {
                return NotFound();
            }

            try
            {
                var teacherData = await dbContext.Teachers.FindAsync(id);

                if(teacherData == null)
                {
                    return NotFound();
                }

                return View(teacherData);
            }
            catch(Exception ex)
            {
                ModelState.AddModelError("", "An error occur while fetching teachers data for delete !!!");
                return RedirectToAction("Index", "Teacher");
            }
        }

        [HttpPost,ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirm(int? id)
        {
            try
            {
                var teacherData = await dbContext.Teachers.FindAsync(id);

                if(teacherData != null)
                {
                    dbContext.Teachers.Remove(teacherData);
                }

                await dbContext.SaveChangesAsync();

                return RedirectToAction("Index", "Teacher");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occur while deleting the Teachers data !!!");
                return RedirectToAction("Index", "Teacher");
            }

        }

    }
}
