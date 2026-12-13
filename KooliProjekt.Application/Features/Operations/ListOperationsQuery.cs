using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Operations
{
    public class ListOperationsQuery : IRequest<OperationResult<PagedResult<OperationListItemDto>>>
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}
