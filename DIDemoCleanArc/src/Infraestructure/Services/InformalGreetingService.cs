using DIDemoCleanArc.Domain.Interfaces;

namespace DIDemoCleanArc.Infraestructure.Services;

public class InformalGreetingService : IGreetingService
{
    public string GenerateGreeting(string name) => $"Hey, {name}! What's up?";
}
