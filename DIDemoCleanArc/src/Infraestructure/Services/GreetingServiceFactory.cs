using DIDemoCleanArc.Domain.Interfaces;

namespace DIDemoCleanArc.Infraestructure.Services;

public class GreetingServiceFactory
{
    public static IGreetingService Create(bool isFormal)
    {
        return isFormal ? 
            new FormalGreetingService() : 
            new InformalGreetingService();
    }
}
