namespace BookingManagement.Application.Exceptions;

public class NotFoundException : AppException
{
    public NotFoundException(string entity, Guid id)
        : base(404, $"{entity} '{id}' was not found.") { }
}
