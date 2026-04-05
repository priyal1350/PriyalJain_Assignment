using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

[ApiController]
[Route("api/[controller]")]
public class EmployeeController : ControllerBase
{
    static List<string> employees = new List<string>() { "Priyal", "Anushka" };

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(employees);
    }

    [HttpPost]
    public IActionResult Post([FromBody] string name)
    {
        employees.Add(name);
        return Ok("Added Successfully");
    }
}