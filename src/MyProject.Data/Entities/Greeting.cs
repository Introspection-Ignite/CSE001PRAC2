namespace MyProject.Data.Entities;

public class Greeting
{
    public Guid Id { get; private set; }
    public string UserName { get; private set; }

    private Greeting() { }

    public Greeting(string userName)
    {
        if (string.IsNullOrWhiteSpace(userName))
            throw new ArgumentException("User name cannot be empty.");

        Id = Guid.NewGuid();
        UserName = userName;
    }
}