using MyProject.API.Models;

namespace MyProject.API.Interfaces;

public interface IGreetingService
{
    Greeting CreateGreeting(string name, string message);
    IEnumerable<Greeting> ListGreetings();
    Greeting? GetGreeting(Guid id);
}