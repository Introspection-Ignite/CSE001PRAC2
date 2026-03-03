namespace MyProject.Data.Exceptions;

public class GreetingNotFoundException : Exception
{
    public GreetingNotFoundException(Guid id)
        : base($"Greeting with id {id} was not found.")
    {
    }
}