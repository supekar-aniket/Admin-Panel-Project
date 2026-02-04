using _30_Admin_Panel_Project.Filters;
using _30_Admin_Panel_Project.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace _30_Admin_Panel_Project.Controllers
{
    [SessionAuth] // Apply authentication filter to all actions
    public class StudentController : Controller
    {
        private readonly AdminPanelProjectContext dbContext;

        public StudentController(AdminPanelProjectContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var studentData = await dbContext.Students.ToListAsync();

                return View(studentData);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while fetching students.");
                return View(new List<Student>()); // Return an empty list instead of redirecting
            }
        }   

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Student student)
        {
            if (student == null)
            {
                return BadRequest("Student Data is required!!!");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    bool studExist = await dbContext.Students.AnyAsync(x => x.Email == student.Email);

                    if (studExist)
                    {
                        ModelState.AddModelError("", "A student with this email already exists.");
                        return View(student);
                    } 
                    else
                    {
                        await dbContext.Students.AddAsync(student);
                        await dbContext.SaveChangesAsync();

                        return RedirectToAction("Index", "Student");
                    }

                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "An error occurred while saving the student record.");
                    return View(student);
                }
            }

            return View(student);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var studData = await dbContext.Students.FindAsync(id);

                if (studData == null)
                {
                    return NotFound();
                }

                return View(studData);
            } 
            catch (Exception ex) 
            {
                ModelState.AddModelError("", "An error occurred while fetching student data.");
                return RedirectToAction("Index","Student");
            }

        }

        [HttpPost]
        public async Task<IActionResult> Edit(int? id, Student student)
        {
            if (id != student.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    dbContext.Students.Update(student);
                    await dbContext.SaveChangesAsync();

                    return RedirectToAction("Index", "Student");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "An error occurred while updating the student record.");
                    return View(student);
                }

            }
            return View(student);
        }


        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var studData = await dbContext.Students.FindAsync(id);

                if (studData == null)
                {
                    return NotFound();
                }

                return View(studData);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while fetching student details.");
                return RedirectToAction("Index","Student");
            }
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var studData = await dbContext.Students.FindAsync(id);

                if (studData == null)
                {
                    return NotFound();
                }

                return View(studData);
            } 
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while fetching student details for deletion.");
                return RedirectToAction("Index", "Student");
            }
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirm(int? id)
        {
            try
            {
                var studData = await dbContext.Students.FindAsync(id);

                if (studData != null)
                {
                    dbContext.Students.Remove(studData);
                }

                await dbContext.SaveChangesAsync();

                return RedirectToAction("Index", "Student");
            } 
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while deleting the student record.");
                return RedirectToAction("Index", "Student");
            }

        }

    }
}
