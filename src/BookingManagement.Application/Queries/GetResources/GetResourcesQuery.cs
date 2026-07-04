using MediatR;

namespace BookingManagement.Application.Queries.GetResources;

public record GetResourcesQuery : IRequest<IReadOnlyList<string>>;
