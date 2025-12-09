using EmployeeDetails.API.Entities;
using EmployeeDetails.API.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeDetails.API.Controllers
{
    [Route("/api/employees")]
    [Tags("Employees")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly EmployeeJsonService _service;
        public EmployeeController(EmployeeJsonService service)
        {
            _service = service;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllEmployees()
        {
            var employees = await _service.GetEmployeesAsync();
            return Ok(employees);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)] 
        [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)] 
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateEmployee(Employee newEmployee)
        {
            if (newEmployee == null)
                return BadRequest("Employee data cannot be null");

            if (!TryValidateModel(newEmployee))
            {
                var errors = ModelState.Values
                                       .SelectMany(v => v.Errors)
                                       .Select(e => e.ErrorMessage)
                                       .ToList();

                return UnprocessableEntity(errors);
            }

            await _service.SaveEmployeesAsync(newEmployee);

            return CreatedAtAction(nameof(CreateEmployee), new { id = newEmployee.Id }, newEmployee);
        }
    }
}
