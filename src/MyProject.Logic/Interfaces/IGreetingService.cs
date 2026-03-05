using MyProject.Logic.DTOs;

namespace MyProject.Logic.Interfaces;

public interface IGreetingService
{
    Task<GreetingResponse> CreateGreetingAsync(CreateGreetingRequest request);
    Task<List<GreetingResponse>> GetAllAsync();
    Task<GreetingResponse> GetByIdAsync(Guid id);
}