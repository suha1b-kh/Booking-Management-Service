namespace BookingManagement.Domain.Entities;

public class Resource
{
    public string Id { get; private set; } = null!;

    private Resource() { }

    public Resource(string id)
    {
        Id = id;
    }
}
