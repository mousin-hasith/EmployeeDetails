using EmployeeDetails.API.Entities;
using System.Text.Json;

namespace EmployeeDetails.API.Services
{
    public class EmployeeJsonService
    {
        private readonly string _filePath;
        public EmployeeJsonService(IWebHostEnvironment env)
        {
            _filePath = Path.Combine(env.ContentRootPath, "Data", "EmployeeDetails.json");
        }
        public async Task<List<Employee>> GetEmployeesAsync()
        {
            if (!File.Exists(_filePath))
                return new List<Employee>();

            string json = await File.ReadAllTextAsync(_filePath);
            return JsonSerializer.Deserialize<List<Employee>>(json)
                   ?? new List<Employee>();
        }

        public async Task SaveEmployeesAsync(Employee newEmployee)
        {
            List<Employee> employees = await GetEmployeesAsync();
            newEmployee.Id = employees.Count == 0 ? 1 : employees.Max(e => e.Id) + 1;
            employees.Add(newEmployee);
            string json = JsonSerializer.Serialize(employees, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            await File.WriteAllTextAsync(_filePath, json);
        }
    }
}
