using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Cars
{
    public class ListCarsQuery : IRequest<OperationResult<PagedResult<CarListItemDto>>>
    {
        public int Page { get; set; }
        public int PageSize { get; set; }

        // Tekstiotsing
        public string Manufacturer { get; set; }
        public string Model { get; set; }
        public string RegistrationNo { get; set; }

        // Fikseeritud väärtus: autod, millel on seda tüüpi operatsioone
        public int? OperationTypeId { get; set; }

        // Vahemik: autod, millel on operatsioone selles ajavahemikus
        public DateTime? OperationDateFrom { get; set; }
        public DateTime? OperationDateTo { get; set; }

        // Erijuht: kas autol on pooleli (Ootel või Tegemisel) operatsioone
        public bool? HasOpenOperations { get; set; }
    }
}
