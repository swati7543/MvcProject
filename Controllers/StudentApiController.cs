using Microsoft.AspNetCore.Mvc;
using MvcProject.Data;
using MvcProject.Dtos;

namespace MvcProject.Controllers
{
    public class StudentApiController :ControllerBase
    {
        private readonly AppDbContext _dbContext;
        public StudentApiController(AppDbContext dbContext)
        {
            _dbContext = dbContext?? throw new ArgumentNullException(nameof(dbContext)); ;
        }

        [HttpGet]
        [Route("/api/master/student")]
        public IActionResult Get()
        {
            IList<StudentDto> students = _dbContext.student
                .Select(s => new StudentDto(s.Id, s.Name, s.Email, s.Contact)).ToList();
            return Ok(students);;
        }

        [HttpGet]
        [Route("/api/master/student/{id:int}")]
        public IActionResult Get(int id)
        {
            Student? student=_dbContext.student.Find(id);
            if (student == null) {
                return NotFound();
            }
            return Ok(student);
        }
    }
}
