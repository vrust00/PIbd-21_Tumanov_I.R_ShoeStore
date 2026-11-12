using ShoeStore.Entities;
using ShoeStore.Entities.Enums;
using ShoeStore.Repositories;

namespace ShoeStore.Repositories.Implementations
{
    internal class EmployeeRepository : IEmployeeRepository
    {
        public void CreateEmployee(Employee employee) { }
        public void DeleteEmployee(int id) { }
        public void UpdateEmployee(Employee employee) { }
        public IEnumerable<Employee> ReadEmployees() => [];

        public Employee ReadEmployeeById(int id)
        {
            return Employee.CreateEntity(0, string.Empty, string.Empty, EmployeePost.None);
        }
    }
}