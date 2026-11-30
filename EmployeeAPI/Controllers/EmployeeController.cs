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
        
        private static readonly List<Employee> employees = new()
        {
            new Employee
            {
                Id = 1,
                Name = "Gillu",
                Department = "Finance",
                Designation = "Clerk",
                Salary = 45000

            },

            new Employee
            {
                Id = 2,
                Name = "Ashok",
                Department = "Information Technology",
                Designation = "Manager",
                Salary = 76000

            }
        };
        
        [HttpGet]
        public ActionResult<List<Employee>> GetAll()
        {
            return Ok(employees);
        }

        [HttpGet("{id}")]
        public ActionResult<Employee> GetById(int id)
        {
           Employee emp = employees.FirstOrDefault(a => a.Id == id);

           if(emp == null){
            return NotFound("Employee not found");
            }

           return Ok(emp);

        }


    }
}