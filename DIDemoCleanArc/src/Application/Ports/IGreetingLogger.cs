using DIDemoCleanArc.Domain.Entities;

namespace DIDemoCleanArc.Application.Ports;

public interface IGreetingLogger
{
    void Log(Greeting greeting);
}
