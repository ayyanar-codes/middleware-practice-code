using Microsoft.AspNetCore.Mvc;
using middleware_practice_code.Models;

namespace middleware_practice_code.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class EmployeeController : Controller
    {

        [HttpGet(Name = "detail")]
        public Task<Employee> Details(int id=0)
        {
            // In a real application, you would retrieve the employee details from a database
            var employee = new Models.Employee
            {
                Id = id,
                Name = "John Doe",
                Position = "Software Developer",
                Salary = 60000
            };

            return Task.FromResult<Employee>(employee);
        }
    }
}
