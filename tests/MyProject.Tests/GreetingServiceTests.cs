using Moq;
using Xunit;
using MyProject.Logic.Services;
using MyProject.Logic.DTOs;
using MyProject.Logic.Interfaces;
using MyProject.Data.Entities;
using MyProject.Data.Exceptions;

namespace MyProject.Tests;

public class GreetingServiceTests
{
    private readonly Mock<IGreetingRepository> _mockRepository;
    private readonly GreetingService _service;

    public GreetingServiceTests()
    {
        _mockRepository = new Mock<IGreetingRepository>();
        _service = new GreetingService(_mockRepository.Object);
    }

    #region CreateGreeting Tests


 [Fact]
 public async Task GetById_WithValidId_ReturnsGreeting()
 {
     var greeting = new Greeting("Lando"); 
     var id = greeting.Id;

     _mockRepository.Setup(r => r.GetByIdAsync(id))
         .ReturnsAsync(greeting);

     var result = await _service.GetByIdAsync(id);

     Assert.NotNull(result);
     Assert.Equal(id, result.Id);
     Assert.Equal("Lando", result.UserName);
 }

    [Fact]
    public async Task GetById_WithValidId_ThrowsGreetingNotFoundException()
    {
        // Arrange
        var id = Guid.NewGuid();
        _mockRepository.Setup(r => r.GetByIdAsync(id))
            .ReturnsAsync((Greeting?)null);

        // Act & Assert
        await Assert.ThrowsAsync<GreetingNotFoundException>(() => _service.GetByIdAsync(id));
    }

    #endregion
}