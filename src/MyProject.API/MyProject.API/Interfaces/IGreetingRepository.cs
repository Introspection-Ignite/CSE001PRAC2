using MyProject.API.Models;

namespace MyProject.API.Interfaces;

public interface IGreetingRepository
{
    void Add(Greeting greeting);
    IEnumerable<Greeting> GetAll();
    Greeting? GetById(Guid id);
}