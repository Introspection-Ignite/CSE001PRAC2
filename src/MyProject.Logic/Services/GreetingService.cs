using MyProject.Data.Entities;
using MyProject.Data.Exceptions;
using MyProject.Logic.DTOs;
using MyProject.Logic.Interfaces;

namespace MyProject.Logic.Services;

public class GreetingService : IGreetingService
{
    private readonly IGreetingRepository _repository;

    public GreetingService(IGreetingRepository repository)
    {
        _repository = repository;
    }

    public async Task<GreetingResponse> CreateGreetingAsync(CreateGreetingRequest request)
    {
        var greeting = new Greeting(request.UserName);
        
        if (greeting is null || greeting.UserName=="")
            throw new InvalidUserNameException();
        
        await _repository.AddAsync(greeting);

        return new GreetingResponse
        {
            Id = greeting.Id,
            UserName = greeting.UserName
        };
    }

    public async Task<List<GreetingResponse>> GetAllAsync()
    {
        var greetings = await _repository.GetAllAsync();

        return greetings.Select(g => new GreetingResponse
        {
            Id = g.Id,
            UserName = g.UserName
        }).ToList();
    }

    public async Task<GreetingResponse> GetByIdAsync(Guid id)
    {
        var greeting = await _repository.GetByIdAsync(id);

        if (greeting is null)
            throw new GreetingNotFoundException(id);

        return new GreetingResponse
        {
            Id = greeting.Id,
            UserName = greeting.UserName
        };
    }
}