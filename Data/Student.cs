using System.ComponentModel.DataAnnotations;

namespace MvcProject.Data
{
    public class Student
    {
        [Key]
        public int Id { get; set; }

        public required string Name { get; set; }
        public required string Email { get; set; }
        public required string Contact { get; set; }
    }
}
