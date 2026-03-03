using Microsoft.AspNetCore.Mvc;
using MyProject.Logic.DTOs;
using MyProject.Logic.Interfaces;

namespace MyProject.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GreetingController : ControllerBase
{
    private readonly IGreetingService _greetingService;

    public GreetingController(IGreetingService greetingService)
    {
        _greetingService = greetingService;
    }
    
    [HttpPost]
    public async Task<ActionResult<Guid>> CreateGreeting(CreateGreetingRequest request)
    {
        var id = await _greetingService.CreateGreetingAsync(request);
        return Ok(id);
    }

    [HttpGet]
    public async Task<ActionResult<List<GreetingResponse>>> GetAll()
    {
        var greetings = await _greetingService.GetAllAsync();
        return Ok(greetings);
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<GreetingResponse>> GetById(Guid id)
    {
        try
        {
            var greeting = await _greetingService.GetByIdAsync(id);
            return Ok(greeting);
        }
        catch (Exception)
        {
            return NotFound();
        }
    }
}