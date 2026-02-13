namespace MvcProject.Models
{
    public class EmployeeViewModel
    {
        public int Id { get; set; }
        public required string EmpName { get; set; }
        public required  string EmpDept {  get; set; }
        public required string EmpPhoneNo { get; set; }
        public required string EmpEmail { get; set; }
    }
}
