using Task1_API.Data;

namespace Task1_API.Services
{
    public interface IEmployee
    {
        IEnumerable<Employee> GetEmployees();
        Employee GetEmployeebyid(int id);
        Employee CreateEmployee(Employee employee);
        Employee UpdateEmployee(int id, Employee employee);
        Employee DeleteEmployee(int id);
        Employee? SearchByName(string name);
        IEnumerable<Employee> SearchBySalary(decimal salary);

    }
}
