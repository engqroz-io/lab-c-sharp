namespace DIDemoCleanArc.Domain.Entities;

public class Greeting
{
    public string Message { get; }
    public DateTime Timestamp { get; }
    public string Username { get; }

    public Greeting(string message, string username)
    {
        Message = message;
        Timestamp = DateTime.UtcNow;
        Username = username;
    }
}
