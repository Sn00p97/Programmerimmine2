using System;
using KooliProjekt.Application.Data;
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

        // Fikseeritud väärtused
        public int? CarId { get; set; }
        public int? OperationTypeId { get; set; }
        public int? UserId { get; set; }
        public OperationStatus? Status { get; set; }

        // Tekstiotsing numbrimärgi järgi
        public string RegistrationNo { get; set; }

        // Vahemikud
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public decimal? CostFrom { get; set; }
        public decimal? CostTo { get; set; }

        // Erijuhud
        public bool? HasCost { get; set; }     // kas maksumus on sisestatud
        public bool? IsOverdue { get; set; }   // kuupäev möödas, aga pole valmis
    }
}
