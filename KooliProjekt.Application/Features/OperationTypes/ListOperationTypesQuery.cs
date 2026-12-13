using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.OperationTypes
{
    public class ListOperationTypesQuery : IRequest<OperationResult<PagedResult<OperationTypeDto>>>
    {
        public int Page { get; set; }
        public int PageSize { get; set; }

        // Tekstiotsing
        public string Name { get; set; }

        // Vahemik: mitu operatsiooni seda tüüpi on
        public int? OperationsCountFrom { get; set; }
        public int? OperationsCountTo { get; set; }

        // Erijuht: kas tüüpi on kasutatud
        public bool? IsUsed { get; set; }
    }
}
