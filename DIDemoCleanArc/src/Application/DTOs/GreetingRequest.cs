namespace DIDemoCleanArc.Application.DTOs;

public record GreetingRequest(string username, bool formal = true);