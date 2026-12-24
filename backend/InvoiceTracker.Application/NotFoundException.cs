namespace InvoiceTracker.Application;

public class NotFoundException(string what, int id) : Exception($"{what} {id} was not found.");
