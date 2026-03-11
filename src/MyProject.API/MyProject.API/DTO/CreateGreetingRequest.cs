namespace MyProject.API.DTO;

public class CreateGreetingRequest
{
    public string Name { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}