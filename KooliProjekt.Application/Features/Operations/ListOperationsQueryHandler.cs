using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Operations
{
    public class ListOperationsQueryHandler : IRequestHandler<ListOperationsQuery, OperationResult<PagedResult<OperationListItemDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListOperationsQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<OperationListItemDto>>> Handle(ListOperationsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<OperationListItemDto>>();
            result.Value = await _dbContext.Operations
                .AsNoTracking()
                .OrderByDescending(op => op.Date)
                .ThenByDescending(op => op.Id)
                .Select(op => new OperationListItemDto
                {
                    Id = op.Id,
                    Date = op.Date,
                    Status = op.Status,
                    Cost = op.Cost,
                    CarRegistrationNo = op.Car.RegistrationNo,
                    OperationTypeName = op.OperationType.Name,
                    UserFullName = op.User.FirstName + " " + op.User.LastName
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}
