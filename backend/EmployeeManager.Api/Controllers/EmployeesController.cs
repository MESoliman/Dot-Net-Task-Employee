using Microsoft.AspNetCore.Mvc;
using EmployeeManager.Core.Entities;
using EmployeeManager.Data.Repositories;
using EmployeeManager.Api.DTOs;

namespace EmployeeManager.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeRepository _repository;

        public EmployeesController(IEmployeeRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Employee>>> GetEmployees()
        {
            var employees = await _repository.GetAllAsync();
            return Ok(employees);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Employee>> GetEmployee(int id)
        {
            var employee = await _repository.GetByIdAsync(id);

            if (employee == null)
            {
                return NotFound($"Employee with ID {id} not found.");
            }

            return Ok(employee);
        }

        [HttpPost]
        public async Task<ActionResult<Employee>> CreateEmployee([FromBody] CreateEmployeeRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var employee = new Employee
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                Department = request.Department ?? string.Empty,
                Position = request.Position ?? string.Empty,
                HireDate = request.HireDate ?? DateTime.Now
            };

            var createdEmployee = await _repository.CreateAsync(employee);
            return CreatedAtAction(nameof(GetEmployee), new { id = createdEmployee.Id }, createdEmployee);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Employee>> UpdateEmployee(int id, [FromBody] UpdateEmployeeRequest request)
        {
            if (!await _repository.ExistsAsync(id))
            {
                return NotFound($"Employee with ID {id} not found.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var employee = await _repository.GetByIdAsync(id);
            if (employee == null)
            {
                return NotFound();
            }

            employee.FirstName = request.FirstName;
            employee.LastName = request.LastName;
            employee.Email = request.Email;
            employee.Department = request.Department ?? string.Empty;
            employee.Position = request.Position ?? string.Empty;
            employee.HireDate = request.HireDate ?? employee.HireDate;

            var updatedEmployee = await _repository.UpdateAsync(employee);
            return Ok(updatedEmployee);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteEmployee(int id)
        {
            if (!await _repository.ExistsAsync(id))
            {
                return NotFound($"Employee with ID {id} not found.");
            }

            await _repository.DeleteAsync(id);
            return NoContent();
        }
    }
}