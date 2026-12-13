using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Sisse loginud töötajale määratud operatsioonid
    public class MyOperationsQuery : IRequest<OperationResult<PagedResult<OperationListItemDto>>>
    {
        public int Page { get; set; }
        public int PageSize { get; set; }

        // Kui on antud, siis ainult selle staatusega operatsioonid (nt Done = ajalugu)
        public OperationStatus? Status { get; set; }
    }
}
