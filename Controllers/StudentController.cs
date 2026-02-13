using Microsoft.AspNetCore.Mvc;
using MvcProject.Data;
using MvcProject.Models;
using MvcProject.Services;

namespace MvcProject.Controllers
{
    public class StudentController : Controller
    {
        //step-1 : field declare kiya
        private readonly StudentService _studentService;

         //step-2 : constructor me inject kiya
        public StudentController(StudentService studentService)
        {
            _studentService = studentService ?? throw new ArgumentNullException(nameof(studentService)); ;
        }
        // step-3 :use
        public IActionResult Index()
        {
             IEnumerable<StudentViewModel> student= _studentService.GetStudent();
          
            return View(student);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(StudentViewModel student)
        {
            if (!ModelState.IsValid) {
            return View(student);
            }

            bool result = _studentService.CreateStudent(student);
            if (result)
            {
                return RedirectToAction(nameof(Index));
            }
            return View();
        }
    }
}
