using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Operations
{
    public class ListOperationsQueryHandler : IRequestHandler<ListOperationsQuery, OperationResult<PagedResult<OperationListItemDto>>>
    {
        private readonly IOperationRepository _operationRepository;

        public ListOperationsQueryHandler(IOperationRepository operationRepository)
        {
            _operationRepository = operationRepository;
        }

        public async Task<OperationResult<PagedResult<OperationListItemDto>>> Handle(ListOperationsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<OperationListItemDto>>();
            var page = await _operationRepository.ListAsync(request.Page, request.PageSize);

            result.Value = new PagedResult<OperationListItemDto>
            {
                CurrentPage = page.CurrentPage,
                PageSize = page.PageSize,
                PageCount = page.PageCount,
                RowCount = page.RowCount,
                Results = page.Results.Select(op => new OperationListItemDto
                {
                    Id = op.Id,
                    Date = op.Date,
                    Status = op.Status,
                    Cost = op.Cost,
                    CarRegistrationNo = op.Car.RegistrationNo,
                    OperationTypeName = op.OperationType.Name,
                    UserFullName = op.User.FirstName + " " + op.User.LastName
                }).ToList()
            };

            return result;
        }
    }
}
