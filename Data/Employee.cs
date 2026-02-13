using System.ComponentModel.DataAnnotations;

namespace MvcProject.Data
{
    public class Employee
    {
        [Key]
        public int EmpId {  get; set; }
        public required string EmpName { get; set; }
        public required string Email { get; set; }
        public required string PhoneNo { get; set; }
        public required string Department { get; set; }

    }
}
