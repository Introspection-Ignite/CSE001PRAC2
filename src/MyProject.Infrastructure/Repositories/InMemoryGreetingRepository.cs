using MyProject.Logic.Interfaces;  
using MyProject.Data.Entities;      

namespace MyProject.Infrastructure.Repositories;

public class InMemoryGreetingRepository : IGreetingRepository
{
    private readonly List<Greeting> _greetings = new();

    public Task AddAsync(Greeting greeting)
    {
        _greetings.Add(greeting);
        return Task.CompletedTask;
    }

    public Task<Greeting?> GetByIdAsync(Guid id)
    {
        var greeting = _greetings.FirstOrDefault(g => g.Id == id);
        return Task.FromResult(greeting);
    }

    public Task<List<Greeting>> GetAllAsync()
    {
        return Task.FromResult(_greetings.ToList());
    }
}