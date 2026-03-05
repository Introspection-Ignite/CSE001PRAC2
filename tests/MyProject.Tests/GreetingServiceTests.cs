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
    public async Task CreateGreetingAsync_WithValidUserName_ReturnsGreetingResponse()
    {
        // Arrange
        _mockRepository.Setup(r => r.AddAsync(It.IsAny<Greeting>()))
            .Returns(Task.CompletedTask);

        var request = new CreateGreetingRequest
        {
            UserName = "Lando"
        };

        // Act
        var result = await _service.CreateGreetingAsync(request);

        // Assert
        _mockRepository.Verify(r => r.AddAsync(It.IsAny<Greeting>()), Times.Once);
    }
    
    [Fact]
    public async Task CreateGreetingAsync_WithEmptyUserName_ThrowsInvalidUserNameException()
    {
        // Arrange
        var invalidRequest = new CreateGreetingRequest
        {
            UserName = "" 
        };

        // Act & Assert
        await Assert.ThrowsAsync<InvalidUserNameException>(
            () => _service.CreateGreetingAsync(invalidRequest)
        );
        
        _mockRepository.Verify(r => r.AddAsync(It.IsAny<Greeting>()), Times.Never);
    }
    
    [Fact]
    public async Task CreateGreetingAsync_WithNullUserName_ThrowsInvalidUserNameException()
    {
        // Arrange
        var invalidRequest = new CreateGreetingRequest
        {
            UserName = null
        };

        // Act & Assert
        await Assert.ThrowsAsync<InvalidUserNameException>(
            () => _service.CreateGreetingAsync(invalidRequest)
        );
        
        _mockRepository.Verify(r => r.AddAsync(It.IsAny<Greeting>()), Times.Never);
    }

    #endregion
    
    #region GetAllAsync Tests

    [Fact]
    public async Task GetAllAsync_WithMockData_ReturnsListOfGreetingResponses()
    {
        // Arrange
        var mockData = new List<Greeting>
        {
            new Greeting("Lando")!,
            new Greeting("Carlos")!
        };
        
        _mockRepository.Setup(r => r.GetAllAsync())
            .ReturnsAsync(mockData!); 

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.NotNull(result);                 
        Assert.Equal(2, result.Count);          
        Assert.Contains(result, g => g.UserName == "Lando");
        Assert.Contains(result, g => g.UserName == "Carlos");
    }

    #endregion

    #region GetByIdAsync Tests

 [Fact]
 public async Task GetByIdAsync_WithValidId_ReturnsGreeting()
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
    public async Task GetByIdAsync_WithValidId_ThrowsGreetingNotFoundException()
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