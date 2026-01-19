using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using online_corse.Models;

namespace online_corse.Controllers
{
    public class StudentController : Controller
    {
        private OnlineCoursesContext context { get; set; }

        public StudentController(OnlineCoursesContext ctx) => context = ctx;

        public IActionResult Index()
        {
            var students = context.Students.Include(s => s.Course).ToList();
            return View(students);
        }

        public IActionResult Search(string searchKey)
        {
            var query = context.Students.Include(s => s.Course).AsQueryable();
            if (!string.IsNullOrEmpty(searchKey))
            {
                query = query.Where(s => s.Name.Contains(searchKey));
            }
            var students = query.ToList();
            return View("Index", students);
        }

        public IActionResult Courses(string searchKey)
        {
            var query = context.Courses.AsQueryable();
            if (!string.IsNullOrEmpty(searchKey))
            {
                query = query.Where(c => c.CourseName.Contains(searchKey) || c.Instructor.Contains(searchKey));
            }
            var courses = query.ToList();
            return View(courses);
        }

        public IActionResult Delete(int id)
        {
            Student? st = context.Students.Find(id);
            if (st != null)
            {
                context.Students.Remove(st);
                context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Add(int? selectedCourseId)
        {
            // If user is already logged in and selecting a course, update their subscription
            if (HttpContext.Session.GetInt32("stid") != null && selectedCourseId.HasValue)
            {
                int stId = HttpContext.Session.GetInt32("stid").Value;
                Student? student = context.Students.Find(stId);
                if (student != null)
                {
                    student.CourseId = selectedCourseId.Value;
                    context.Students.Update(student); // Ensure update is tracked
                    context.SaveChanges();
                    TempData["Success"] = "Done";
                    return RedirectToAction("SDetails");
                }
            }

            ViewBag.Courses = context.Courses.OrderBy(s => s.CourseName).ToList();
            var newStudent = new Student();
            if (selectedCourseId.HasValue)
            {
                newStudent.CourseId = selectedCourseId.Value;
            }
            return View(newStudent);
        }

        [HttpPost]
        public IActionResult Add(Student s)
        {
            if (ModelState.IsValid)
            {
                context.Students.Add(s);
                context.SaveChanges();
                
                // Auto-login
                HttpContext.Session.SetInt32("stid", s.StudentId);
                HttpContext.Session.SetString("stid_name", s.Name);

                // Show success message and redirect to Subscriptions (SDetails)
                TempData["Success"] = "Done";
                return RedirectToAction("SDetails");
            }
            ViewBag.Courses = context.Courses.OrderBy(s => s.CourseName).ToList();
            return View(s);
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (HttpContext.Session.GetInt32("stid") != null)
            {
                return RedirectToAction("Welcome");
            }
            return View();
        }

        [HttpPost]
        public IActionResult Login(int stid, string stpass)
        {
            Student? s = context.Students.FirstOrDefault(s => s.StudentId == stid && s.Password == stpass);
            if (s != null)
            {
                HttpContext.Session.SetInt32("stid", s.StudentId);
                HttpContext.Session.SetString("stid_name", s.Name);
                return RedirectToAction("Welcome");
            }
            
            ViewBag.Error = "Invalid Student ID or Password";
            return View();
        }

        public IActionResult Welcome()
        {
            string? name = HttpContext.Session.GetString("stid_name");
            if (string.IsNullOrEmpty(name))
            {
                return RedirectToAction("Login");
            }
            return View("Welcome", name);
        }

        public IActionResult SDetails()
        {
            int? studentID = HttpContext.Session.GetInt32("stid");
            if (studentID == null)
            {
                return RedirectToAction("Login");
            }

            Student? s = context.Students.Include(s => s.Course).FirstOrDefault(s => s.StudentId == studentID);
            
            if (s == null)
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login");
            }

            return View(s);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult ChangePassword()
        {
            if (HttpContext.Session.GetInt32("stid") == null)
            {
                return RedirectToAction("Login");
            }
            return View();
        }

        [HttpPost]
        public IActionResult ChangePassword(string newPass)
        {
            int? sid = HttpContext.Session.GetInt32("stid");
            if (sid == null)
            {
                return RedirectToAction("Login");
            }

            Student? s = context.Students.Find(sid);
            if (s != null)
            {
                s.Password = newPass;
                context.Students.Update(s);
                context.SaveChanges();
                TempData["Success"] = "Password updated successfully!";
            }

            return RedirectToAction("SDetails");
        }
    }
}
