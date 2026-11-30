using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EmployeeAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private static readonly List<Employee> employees = new ()
        {
            new Employee
            {
                Id=1,
                Name="Sakshi",
                Department="IT",
                Designation="Software Engineer",
                Salary=50000000
            },

            new Employee
            {
                Id=2,
                Name="Tia",
                Department="IT",
                Designation="Engineer",
                Salary=4500000
            },

            new Employee
            {
                Id=3,
                Name="Lily",
                Department="IT",
                Designation="Senior Engineer",
                Salary=7500000
            }
        };

        [HttpGet]
        public ActionResult<List<Employee>> GetEmployees()
        {
            return Ok(employees);
        }

        [HttpGet("id")]
        public ActionResult<List<Employee>> GetEmployeeById(int id)
        {
            var employee = employees.FirstOrDefault(t => t.Id == id);
            if(employee == null)
            {
                return NotFound("Employee not Found");
            }
            return Ok(employee);
        }
    }
}