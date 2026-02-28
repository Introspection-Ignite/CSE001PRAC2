using MyProject.Data.Entities;

namespace MyProject.Data.Interfaces;

public interface IGreetingRepository
{
    Task AddAsync(Greeting greeting);
    Task<Greeting?> GetByIdAsync(Guid id);
    Task<List<Greeting>> GetAllAsync();
}