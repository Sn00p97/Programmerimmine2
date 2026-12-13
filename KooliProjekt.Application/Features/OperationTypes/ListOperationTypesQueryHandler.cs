using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.OperationTypes
{
    public class ListOperationTypesQueryHandler : IRequestHandler<ListOperationTypesQuery, OperationResult<PagedResult<OperationTypeDto>>>
    {
        private readonly IOperationTypeRepository _operationTypeRepository;

        public ListOperationTypesQueryHandler(IOperationTypeRepository operationTypeRepository)
        {
            _operationTypeRepository = operationTypeRepository;
        }

        public async Task<OperationResult<PagedResult<OperationTypeDto>>> Handle(ListOperationTypesQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<OperationTypeDto>>();
            var page = await _operationTypeRepository.ListAsync(request.Page, request.PageSize);

            result.Value = new PagedResult<OperationTypeDto>
            {
                CurrentPage = page.CurrentPage,
                PageSize = page.PageSize,
                PageCount = page.PageCount,
                RowCount = page.RowCount,
                Results = page.Results.Select(type => new OperationTypeDto
                {
                    Id = type.Id,
                    Name = type.Name,
                    OperationsCount = type.Operations.Count
                }).ToList()
            };

            return result;
        }
    }
}
