using Microsoft.AspNetCore.Mvc;
using MyProject.Logic.Services;

namespace MyProject.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class GreetingController : ControllerBase
    {
        private readonly IGreetingService _greetingService;

        public GreetingController(IGreetingService greetingService)
        {
            _greetingService = greetingService;
        }

        [HttpGet]  
        public IActionResult GetGreeting()
        {
            var message = _greetingService.Greet();

            var response = new
            {
                status = 200,
                message = "Request successful",
                data = new
                {
                    greeting = message
                }
            };

            return Ok(response); 
        }
    }
}