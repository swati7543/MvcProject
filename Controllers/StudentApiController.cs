using Microsoft.AspNetCore.Mvc;
using MvcProject.Data;
using MvcProject.Dtos;
using MvcProject.Services;

namespace MvcProject.Controllers
{
    [Route("/api/master/student")]
    public class StudentApiController :ControllerBase
    {
        private readonly StudentService _studentService;
        public StudentApiController(StudentService studentService)
        {
            _studentService = studentService ;
        }

        [HttpGet]
        [Route("")]
        public IActionResult Get()
        {
            IEnumerable<StudentDto> students = _studentService.GetAllStudents();
            return Ok(students);;
        }

        [HttpGet]
        [Route("{id:int}")]
        public IActionResult Get(int id)
        {
           StudentDto? student = _studentService.GetStudentById(id);
            if (student == null) {
                return NotFound();
            }
            return Ok(student);
        }


        //[HttpPost]
        //[Route("")]
        //public  IActionResult Create([FromBody] CreateStateRequest request)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }
        //    bool result = _studentService.CreateStudent(request);
          
        //    return Ok(result);
        //}
    }
}
