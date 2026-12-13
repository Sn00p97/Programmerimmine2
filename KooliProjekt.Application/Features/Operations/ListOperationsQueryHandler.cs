using System;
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
            result.Value = PagedResult<OperationListItemDto>.Empty(request.PageSize);

            // Tingimused, mille korral tulemusi garanteeritult ei ole
            if (request.CarId <= 0 || request.OperationTypeId <= 0 || request.UserId <= 0)
            {
                return result;
            }

            if (request.DateFrom > request.DateTo || request.CostFrom > request.CostTo)
            {
                return result;
            }

            if (request.CostTo < 0)
            {
                return result;
            }

            // Maksumuseta operatsioone ei saa maksumuse vahemiku järgi leida
            if (request.HasCost == false && (request.CostFrom.HasValue || request.CostTo.HasValue))
            {
                return result;
            }

            // Valmis operatsioon ei saa olla üle tähtaja
            if (request.IsOverdue == true && request.Status == OperationStatus.Done)
            {
                return result;
            }

            var query = _dbContext.Operations.AsQueryable();

            if (request.CarId.HasValue)
            {
                query = query.Where(op => op.CarId == request.CarId.Value);
            }

            if (request.OperationTypeId.HasValue)
            {
                query = query.Where(op => op.OperationTypeId == request.OperationTypeId.Value);
            }

            if (request.UserId.HasValue)
            {
                query = query.Where(op => op.UserId == request.UserId.Value);
            }

            if (request.Status.HasValue)
            {
                query = query.Where(op => op.Status == request.Status.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.RegistrationNo))
            {
                var registrationNo = request.RegistrationNo.Trim().ToUpper();
                query = query.Where(op => op.Car.RegistrationNo.Contains(registrationNo));
            }

            if (request.DateFrom.HasValue)
            {
                var from = request.DateFrom.Value.Date;
                query = query.Where(op => op.Date >= from);
            }

            if (request.DateTo.HasValue)
            {
                var to = request.DateTo.Value.Date.AddDays(1);
                query = query.Where(op => op.Date < to);
            }

            if (request.CostFrom.HasValue)
            {
                query = query.Where(op => op.Cost >= request.CostFrom.Value);
            }

            if (request.CostTo.HasValue)
            {
                query = query.Where(op => op.Cost <= request.CostTo.Value);
            }

            if (request.HasCost.HasValue)
            {
                if (request.HasCost.Value)
                {
                    query = query.Where(op => op.Cost != null);
                }
                else
                {
                    query = query.Where(op => op.Cost == null);
                }
            }

            if (request.IsOverdue.HasValue)
            {
                var today = DateTime.Today;
                if (request.IsOverdue.Value)
                {
                    query = query.Where(op => op.Status != OperationStatus.Done && op.Date < today);
                }
                else
                {
                    query = query.Where(op => op.Status == OperationStatus.Done || op.Date >= today);
                }
            }

            result.Value = await query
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
