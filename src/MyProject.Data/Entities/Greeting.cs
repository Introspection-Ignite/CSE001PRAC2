using MyProject.Data.Exceptions;

namespace MyProject.Data.Entities;

public class Greeting
{
    public Guid Id { get; private set; }
    public string UserName { get; private set; } = string.Empty;

    private Greeting() { }

    public Greeting(string userName)
    {
        if (string.IsNullOrWhiteSpace(userName))
            throw new InvalidUserNameException();

        Id = Guid.NewGuid();
        UserName = userName;
    }
}