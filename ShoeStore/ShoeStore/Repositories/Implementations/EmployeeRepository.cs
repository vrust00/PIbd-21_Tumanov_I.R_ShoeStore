using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ShoeStore.Entities;

namespace ShoeStore.Repositories.Implementations
{
    internal class EmployeeRepository(DataContext context, ILogger<EmployeeRepository> logger) : IEmployeeRepository
    {
        public IEnumerable<Employee> ReadEmployees()
        {
            var list = context.Employees.AsNoTracking().ToList();
            logger.LogInformation("Прочитано сотрудников: {Count}", list.Count);
            return list;
        }

        public Employee ReadEmployeeById(int id)
        {
            logger.LogInformation("Поиск сотрудника по Id={Id}", id);
            var employee = context.Employees.AsNoTracking().FirstOrDefault(e => e.Id == id);
            logger.LogInformation("Результат поиска сотрудника Id={Id}: {Found}", id, employee != null);
            return employee!;
        }

        public void CreateEmployee(Employee employee)
        {
            logger.LogInformation("Создание сотрудника: {FirstName} {LastName}, {Post}", employee.FirstName, employee.LastName, employee.Post);
            context.Employees.Add(employee);
            context.SaveChanges();
            logger.LogInformation("Сотрудник создан с Id={Id}", employee.Id);
        }

        public void UpdateEmployee(Employee employee)
        {
            logger.LogInformation("Обновление сотрудника Id={Id}: {FirstName} {LastName}, {Post}", employee.Id, employee.FirstName, employee.LastName, employee.Post);
            var existing = context.Employees.FirstOrDefault(e => e.Id == employee.Id);
            if (existing == null)
            {
                logger.LogWarning("Сотрудник Id={Id} не найден для обновления", employee.Id);
                return;
            }

            existing.FirstName = employee.FirstName;
            existing.LastName = employee.LastName;
            existing.Post = employee.Post;
            context.SaveChanges();
            logger.LogInformation("Сотрудник Id={Id} обновлён", employee.Id);
        }

        public void DeleteEmployee(int id)
        {
            logger.LogInformation("Удаление сотрудника Id={Id}", id);
            var existing = context.Employees.FirstOrDefault(e => e.Id == id);
            if (existing == null)
            {
                logger.LogWarning("Сотрудник Id={Id} не найден для удаления", id);
                return;
            }

            context.Employees.Remove(existing);
            context.SaveChanges();
            logger.LogInformation("Сотрудник Id={Id} удалён", id);
        }
    }
}
