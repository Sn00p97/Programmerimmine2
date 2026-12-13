using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Authentication;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class MyOperationsQueryHandler : IRequestHandler<MyOperationsQuery, OperationResult<PagedResult<OperationListItemDto>>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public MyOperationsQueryHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<PagedResult<OperationListItemDto>>> Handle(MyOperationsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<OperationListItemDto>>();

            var userId = _userProvider.GetUserId();
            if (userId == null)
            {
                return result.AddError("User not found");
            }

            var query = _dbContext.Operations
                .Where(op => op.UserId == userId.Value);

            if (request.Status.HasValue)
            {
                query = query.Where(op => op.Status == request.Status.Value);
            }

            result.Value = await query
                .OrderBy(op => op.Status)
                .ThenBy(op => op.Date)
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
