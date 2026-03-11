using Microsoft.AspNetCore.Mvc;
using MyProject.API.Interfaces;
using MyProject.API.Models;
using MyProject.API.DTO;

namespace MyProject.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GreetingsController : ControllerBase
{
    private readonly IGreetingService _greetingService;

   
    public GreetingsController(IGreetingService greetingService)
    {
        _greetingService = greetingService;
    }

   
    [HttpPost]
    [ProducesResponseType(typeof(Greeting), StatusCodes.Status201Created)]
    public IActionResult Create([FromBody] CreateGreetingRequest request)
    {
        var result = _greetingService.CreateGreeting(request.Name, request.Message);
        
        
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Greeting>), StatusCodes.Status200OK)]
    public IActionResult GetAll()
    {
        return Ok(_greetingService.ListGreetings());
    }

    
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(Greeting), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetById(Guid id)
    {
        var greeting = _greetingService.GetGreeting(id);
        
        if (greeting == null)
        {
            return NotFound(new { Message = $"Greeting with ID {id} not found." });
        }

        return Ok(greeting);
    }
}