using Microsoft.AspNetCore.Mvc;
using MvcProject.Data;
using MvcProject.Models;

namespace MvcProject.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly AppDbContext _dbContext;
        public EmployeeController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public IActionResult Index()
        {
          
            IEnumerable<EmployeeViewModel> data=_dbContext.Employee.
                Select(state=>new EmployeeViewModel
                {
                    Id=state.EmpId,
                    EmpName=state.EmpName,
                    EmpDept=state.Department,
                    EmpEmail=state.Email,
                    EmpPhoneNo=state.PhoneNo,
                })
                .ToList();
            return View(data);
        }
    }
}
