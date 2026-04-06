using DIDemoCleanArc.Application.Ports;
using DIDemoCleanArc.Domain.Entities;

namespace DIDemoCleanArc.Infraestructure.Logging;

public class ConsoleGreetingLogger: IGreetingLogger
{
    public void Log(Greeting greeting)
    {
        Console.WriteLine($"[LOG] {greeting.Timestamp:yyyy-MM-dd HH:mm:ss} - Greeted {greeting.Username}: \"{greeting.Message}\"");
    }
}
