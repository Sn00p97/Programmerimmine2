using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Autopargi autod - avalikud andmed, mida näevad kõik töötajad
    public class FleetQuery : IRequest<OperationResult<PagedResult<CarListItemDto>>>
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}
