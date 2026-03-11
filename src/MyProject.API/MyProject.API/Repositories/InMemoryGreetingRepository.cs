using MyProject.API.Interfaces;
using MyProject.API.Models;

namespace MyProject.API.Repositories;

public class InMemoryGreetingRepository : IGreetingRepository
{
   
    private static readonly List<Greeting> _greetings = new();

    public void Add(Greeting greeting) => _greetings.Add(greeting);
    
    public IEnumerable<Greeting> GetAll() => _greetings;

    public Greeting? GetById(Guid id) => _greetings.FirstOrDefault(g => g.Id == id);
}