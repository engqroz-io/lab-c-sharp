using Microsoft.Extensions.DependencyInjection;
using DIDemoCleanArc.Domain.Interfaces;
using DIDemoCleanArc.Application.UseCases;
using DIDemoCleanArc.Application.Ports;
using DIDemoCleanArc.Infraestructure.Services;
using DIDemoCleanArc.Infraestructure.Logging;

// Set up the dependency injection container
var service = new ServiceCollection();

// Register services and implementations
service.AddSingleton<IGreetingLogger, ConsoleGreetingLogger>();

// Use a factory to create the IGreetingService implementation
service.AddScoped<IGreetingService>(provider => 
{
    bool useFormal = true;
    return GreetingServiceFactory.Create(useFormal);
});

// Register the use case
service.AddScoped<GreetUserUseCase>();

// Build the service provider
using var serviceProvider = service.BuildServiceProvider();

// Resolve the use case and execute it
var greetUseCase = serviceProvider.GetRequiredService<GreetUserUseCase>();

Console.WriteLine("Enter your name: ");
var name = Console.ReadLine() ?? "Stranger";

var greeting = greetUseCase.Execute(name);
Console.WriteLine(greeting);

Console.ReadKey();