using DIDemoCleanArc.Application.Ports;
using DIDemoCleanArc.Domain.Interfaces;
using DIDemoCleanArc.Domain.Entities;

namespace DIDemoCleanArc.Application.UseCases;

public class GreetUserUseCase
{
    private readonly IGreetingService _greetingGenerator;
    private readonly IGreetingLogger _logger;

    public GreetUserUseCase(IGreetingService greetingGenerator, IGreetingLogger logger)
    {
        _greetingGenerator = greetingGenerator;
        _logger = logger;
    }

    public string Execute(string username)
    {
        var message = _greetingGenerator.GenerateGreeting(username);
        var greeting = new Greeting(message, username);
        _logger.Log(greeting);

        return message;
    }
}
