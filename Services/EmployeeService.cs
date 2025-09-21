using Microsoft.EntityFrameworkCore;
using Task1_API.Data;

namespace Task1_API.Services
{
    public class EmployeeService : IEmployee
    {
        private readonly AppDbContext _context;
        public EmployeeService(AppDbContext context)
        {
            _context = context;
        }
        public Employee CreateEmployee(Employee employee)
        {
            _context.Employees.Add(employee);
            _context.SaveChanges();
            return employee;
        }

        public Employee DeleteEmployee(int id)
        {
            var deleteEmployee = _context.Employees.Find(id);
            _context.Employees.Remove(deleteEmployee);
            _context.SaveChanges();
            return deleteEmployee;
        }

        public Employee GetEmployeebyid(int id)
        {
            var employee = _context.Employees.Find(id);
            return employee;
        }

        public IEnumerable<Employee> GetEmployees()
        {
            var employees = _context.Employees.ToList();
            return employees;
        }

        public Employee? SearchByName(string name)
        {
            return _context.Employees
                .AsNoTracking()
                .FirstOrDefault(e => e.Name.Contains(name));
        }

        public IEnumerable<Employee> SearchBySalary(decimal salary)
        {
            return _context.Employees
                .Where(e => e.Salary == salary)
                .AsNoTracking()
                .ToList();
        }



        public Employee UpdateEmployee(int id, Employee employee)
        {
            var Udate_Employee = _context.Employees.Find(id);
            Udate_Employee.Name = employee.Name;
            Udate_Employee.Position = employee.Position;
            Udate_Employee.Salary = employee.Salary;
            _context.SaveChanges();
            return Udate_Employee;
        }
    }
}
