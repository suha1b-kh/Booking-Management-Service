namespace BookingManagement.Application.Exceptions;

public class BookingOverlapException : AppException
{
    public BookingOverlapException(string resourceId)
        : base(409, $"The requested time window overlaps an existing booking for resource '{resourceId}'.") { }
}
