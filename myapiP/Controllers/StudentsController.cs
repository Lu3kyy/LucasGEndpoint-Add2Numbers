using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace myapiP.Controllers;

public class AddRequest
{
    public double Number1 { get; set; } // First number to add
    public double Number2 { get; set; } // Second number to add
}

[ApiController] // Marks this class as an API controller
[Route("api/[controller]")] // Route pattern for the controller
public class StudentsController : ControllerBase // Inherits from ControllerBase for API functionality
{

    [HttpPost("AddNumbers")] // POST endpoint at api/Students/AddNumbers
    public ActionResult<double> AddNumbers([FromBody] AddRequest request) // Accepts an AddRequest object from the request body
    {
        if (request == null)// Validate input
            return BadRequest("Request body is required."); // Return 400 Bad Request if validation fails
        return Ok(request.Number1 + request.Number2); // Return 200 OK with the sum of the two numbers
    }
}

