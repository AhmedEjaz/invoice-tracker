namespace InvoiceTracker.Domain;

/// <summary>Thrown when a request is well formed but breaks a business rule.</summary>
public class BusinessRuleException(string message) : Exception(message);
