using MyProject.API.Interfaces;
using MyProject.API.Models;

namespace MyProject.API.Services;

public class GreetingService : IGreetingService
{
    private readonly IGreetingRepository _repository;

    public GreetingService(IGreetingRepository repository)
    {
        _repository = repository;
    }

    public Greeting CreateGreeting(string name, string message)
    {
        var greeting = new Greeting
        {
            Id = Guid.NewGuid(),
            Name = name,
            Message = message,
            CreatedAt = DateTime.UtcNow
        };
        
        _repository.Add(greeting);
        return greeting;
    }

    public IEnumerable<Greeting> ListGreetings() => _repository.GetAll();

    public Greeting? GetGreeting(Guid id) => _repository.GetById(id);
}