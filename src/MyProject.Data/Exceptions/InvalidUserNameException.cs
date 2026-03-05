namespace MyProject.Data.Exceptions;

public class InvalidUserNameException : Exception
{
    public InvalidUserNameException()
        : base("User name cannot be null or empty.")
    {
    }
}