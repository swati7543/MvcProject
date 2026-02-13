using MvcProject.Data;
using MvcProject.Dtos;
using MvcProject.Models;

namespace MvcProject.Services
{
    public class StudentService
    {
        private readonly AppDbContext _dbContext;
        public StudentService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IEnumerable<StudentViewModel> GetStudent()
        {

            IReadOnlyList<StudentViewModel> student = _dbContext.student
                .Select(data => new StudentViewModel
                {
                    Id = data.Id,
                    StudentName = data.Name,
                    StudentEmail = data.Email,
                    StudentPhone = data.Contact,
                }).ToList();
            return student;
        }

        public bool CreateStudent(StudentViewModel model)
        {
            Student student = new()
            {
                Id = model.Id,
                Name = model.StudentName,
                Email = model.StudentEmail,
                Contact = model.StudentPhone
            };

            _dbContext.student.Add(student);
            _dbContext.SaveChanges();
            return true;
        }


        //api ke liye
        public IEnumerable<StudentDto> GetAllStudents()
        {
            IReadOnlyList<StudentDto> students = _dbContext.student
                .Select(data => new StudentDto(data.Id, data.Name, data.Contact, data.Email)).ToArray();
            return students;
        }

        public StudentDto? GetStudentById(int id)
            {
                Student? student = _dbContext.student.Find(id);
                if (student is null)
                {
                    return null;
                }
                return new StudentDto(student.Id, student.Name, student.Contact, student.Email);
        }

    }
}
