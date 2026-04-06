using DIDemoCleanArc.Application.Ports;
using DIDemoCleanArc.Domain.Interfaces;

namespace DIDemoCleanArc.Infraestructure.Services;

public class FormalGreetingService : IGreetingService
{
    public string GenerateGreeting(string name) => $"Hello, {name}! It's a pleasure to meet you.";
}
