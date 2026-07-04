using BookingManagement.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BookingManagement.Application.Queries.GetResources;

public class GetResourcesQueryHandler : IRequestHandler<GetResourcesQuery, IReadOnlyList<string>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetResourcesQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<IReadOnlyList<string>> Handle(GetResourcesQuery request, CancellationToken cancellationToken)
        => await _unitOfWork.Resources.Query()
            .OrderBy(r => r.Id)
            .Select(r => r.Id)
            .ToListAsync(cancellationToken);
}
