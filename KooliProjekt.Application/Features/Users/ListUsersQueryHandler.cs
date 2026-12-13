using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Users
{
    public class ListUsersQueryHandler : IRequestHandler<ListUsersQuery, OperationResult<PagedResult<UserListItemDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListUsersQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<UserListItemDto>>> Handle(ListUsersQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<UserListItemDto>>();
            result.Value = PagedResult<UserListItemDto>.Empty(request.PageSize);

            // Tingimused, mille korral tulemusi garanteeritult ei ole
            if (request.OpenOperationsTo < 0)
            {
                return result;
            }

            if (request.OpenOperationsFrom > request.OpenOperationsTo)
            {
                return result;
            }

            // Kellel pole ühtegi operatsiooni, sellel ei saa olla ka pooleli olevaid
            if (request.HasOperations == false && request.OpenOperationsFrom > 0)
            {
                return result;
            }

            var query = _dbContext.Users.AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                var name = request.Name.Trim();
                query = query.Where(user => user.FirstName.Contains(name) || user.LastName.Contains(name));
            }

            if (!string.IsNullOrWhiteSpace(request.UserName))
            {
                var userName = request.UserName.Trim();
                query = query.Where(user => user.UserName.Contains(userName));
            }

            if (request.IsAdmin.HasValue)
            {
                query = query.Where(user => user.IsAdmin == request.IsAdmin.Value);
            }

            if (request.OpenOperationsFrom.HasValue)
            {
                query = query.Where(user => user.Operations.Count(op => op.Status != OperationStatus.Done) >= request.OpenOperationsFrom.Value);
            }

            if (request.OpenOperationsTo.HasValue)
            {
                query = query.Where(user => user.Operations.Count(op => op.Status != OperationStatus.Done) <= request.OpenOperationsTo.Value);
            }

            if (request.HasOperations.HasValue)
            {
                if (request.HasOperations.Value)
                {
                    query = query.Where(user => user.Operations.Any());
                }
                else
                {
                    query = query.Where(user => !user.Operations.Any());
                }
            }

            result.Value = await query
                .AsNoTracking()
                .OrderBy(user => user.LastName)
                .ThenBy(user => user.FirstName)
                .Select(user => new UserListItemDto
                {
                    Id = user.Id,
                    FullName = user.FirstName + " " + user.LastName,
                    UserName = user.UserName,
                    IsAdmin = user.IsAdmin,
                    OpenOperationsCount = user.Operations.Count(op => op.Status != OperationStatus.Done)
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}
