using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.OperationTypes
{
    public class ListOperationTypesQueryHandler : IRequestHandler<ListOperationTypesQuery, OperationResult<PagedResult<OperationTypeDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListOperationTypesQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<OperationTypeDto>>> Handle(ListOperationTypesQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<OperationTypeDto>>();
            result.Value = PagedResult<OperationTypeDto>.Empty(request.PageSize);

            // Tingimused, mille korral tulemusi garanteeritult ei ole
            if (request.OperationsCountTo < 0)
            {
                return result;
            }

            if (request.OperationsCountFrom > request.OperationsCountTo)
            {
                return result;
            }

            if (request.IsUsed == false && request.OperationsCountFrom > 0)
            {
                return result;
            }

            var query = _dbContext.OperationTypes.AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                var name = request.Name.Trim();
                query = query.Where(type => type.Name.Contains(name));
            }

            if (request.OperationsCountFrom.HasValue)
            {
                query = query.Where(type => type.Operations.Count >= request.OperationsCountFrom.Value);
            }

            if (request.OperationsCountTo.HasValue)
            {
                query = query.Where(type => type.Operations.Count <= request.OperationsCountTo.Value);
            }

            if (request.IsUsed.HasValue)
            {
                if (request.IsUsed.Value)
                {
                    query = query.Where(type => type.Operations.Any());
                }
                else
                {
                    query = query.Where(type => !type.Operations.Any());
                }
            }

            result.Value = await query
                .AsNoTracking()
                .OrderBy(type => type.Name)
                .Select(type => new OperationTypeDto
                {
                    Id = type.Id,
                    Name = type.Name,
                    OperationsCount = type.Operations.Count
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}
