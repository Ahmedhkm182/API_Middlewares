using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Task1_API.Data;
using Task1_API.Services;

namespace Task1_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployee _employee;
        public EmployeeController(IEmployee employee)
        {
            _employee = employee;
        }
        [HttpGet]
        public IActionResult GetEmployees()
        {
           var employees = _employee.GetEmployees();
            return Ok(employees);
        }
        [HttpGet("{id}")]
        public IActionResult GetEmployeebyid(int id)
        {
            var employee = _employee.GetEmployeebyid(id);

            return Ok(employee);
        }
        [HttpPost]
        public IActionResult CreateEmployee(Employee employee)
        {
            var emp = _employee.CreateEmployee(employee);
            return Ok(emp);

        }
        [HttpPut("{id}")]
        public IActionResult UpdateEmployee(int id, Employee employee)
        {
            var Udate_Employee = _employee.UpdateEmployee(id, employee);
            return Ok(Udate_Employee);
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteEmployee(int id)
        {
            var deleteEmployee = _employee.DeleteEmployee(id);
            return Ok(deleteEmployee);
        }

        [HttpGet("search/byname/{name}")]
        public async Task<IActionResult> SearchByName(string name)
        {
            var employee = _employee.SearchByName(name);
            return Ok(employee);
        }

        [HttpGet("search/bysalary/{salary:decimal}")]
        public async Task<IActionResult> SearchBySalary(decimal salary)
        {
            var employees =  _employee.SearchBySalary(salary);
            return Ok(employees);
        }

    }
}
