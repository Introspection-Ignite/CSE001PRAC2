using Moq;
using Xunit;
using MyProject.API.Services;
using MyProject.API.Interfaces;
using MyProject.API.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MyProject.API.Tests;

public class GreetingServiceTests
{
    private readonly Mock<IGreetingRepository> _mockRepo;
    private readonly GreetingService _service;

    public GreetingServiceTests()
    {
        
        _mockRepo = new Mock<IGreetingRepository>();
        _service = new GreetingService(_mockRepo.Object);
    }

    [Fact]
    public void CreateGreeting_ShouldReturnNewGreeting_WhenInputsAreValid()
    {
        
        var name = "Atiyyah";
        var message = "Hello World";

        
        var result = _service.CreateGreeting(name, message);

        
        Assert.NotNull(result);
        Assert.Equal(name, result.Name);
        Assert.Equal(message, result.Message);
        Assert.NotEqual(Guid.Empty, result.Id); 
        
        
        _mockRepo.Verify(r => r.Add(It.IsAny<Greeting>()), Times.Once);
    }

    [Fact]
    public void GetGreeting_ShouldReturnGreeting_WhenIdExists()
    {
        
        var testId = Guid.NewGuid(); 
        var expectedGreeting = new Greeting { Id = testId, Name = "Atiyyah", Message = "Hi" };
        
        
        _mockRepo.Setup(r => r.GetById(testId)).Returns(expectedGreeting);

        
        var result = _service.GetGreeting(testId);

       
        Assert.NotNull(result);
        Assert.Equal(testId, result?.Id);
        Assert.Equal("Atiyyah", result?.Name);
    }

    [Fact]
    public void ListGreetings_ShouldReturnAllGreetings()
    {
        
        var greetings = new List<Greeting> 
        { 
            new Greeting { Id = Guid.NewGuid(), Name = "User1", Message = "Msg1" },
            new Greeting { Id = Guid.NewGuid(), Name = "User2", Message = "Msg2" }
        };
        _mockRepo.Setup(r => r.GetAll()).Returns(greetings);

        
        var result = _service.ListGreetings();

        
        var resultList = result.ToList();
        Assert.Equal(2, resultList.Count);
        Assert.Contains(resultList, g => g.Name == "User1");
    }
}