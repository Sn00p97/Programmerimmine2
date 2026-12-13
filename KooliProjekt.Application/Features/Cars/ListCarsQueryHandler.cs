using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Cars
{
    public class ListCarsQueryHandler : IRequestHandler<ListCarsQuery, OperationResult<PagedResult<CarListItemDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListCarsQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<CarListItemDto>>> Handle(ListCarsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<CarListItemDto>>();
            result.Value = PagedResult<CarListItemDto>.Empty(request.PageSize);

            // Tingimused, mille korral tulemusi garanteeritult ei ole
            if (request.OperationTypeId <= 0)
            {
                return result;
            }

            if (request.OperationDateFrom > request.OperationDateTo)
            {
                return result;
            }

            var query = _dbContext.Cars.AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.Manufacturer))
            {
                var manufacturer = request.Manufacturer.Trim();
                query = query.Where(car => car.Manufacturer.Contains(manufacturer));
            }

            if (!string.IsNullOrWhiteSpace(request.Model))
            {
                var model = request.Model.Trim();
                query = query.Where(car => car.Model.Contains(model));
            }

            if (!string.IsNullOrWhiteSpace(request.RegistrationNo))
            {
                var registrationNo = request.RegistrationNo.Trim().ToUpper();
                query = query.Where(car => car.RegistrationNo.Contains(registrationNo));
            }

            if (request.OperationTypeId.HasValue)
            {
                query = query.Where(car => car.Operations.Any(op => op.OperationTypeId == request.OperationTypeId.Value));
            }

            if (request.OperationDateFrom.HasValue)
            {
                var from = request.OperationDateFrom.Value.Date;
                query = query.Where(car => car.Operations.Any(op => op.Date >= from));
            }

            if (request.OperationDateTo.HasValue)
            {
                var to = request.OperationDateTo.Value.Date.AddDays(1);
                query = query.Where(car => car.Operations.Any(op => op.Date < to));
            }

            if (request.HasOpenOperations.HasValue)
            {
                if (request.HasOpenOperations.Value)
                {
                    query = query.Where(car => car.Operations.Any(op => op.Status != OperationStatus.Done));
                }
                else
                {
                    query = query.Where(car => !car.Operations.Any(op => op.Status != OperationStatus.Done));
                }
            }

            result.Value = await query
                .AsNoTracking()
                .OrderBy(car => car.RegistrationNo)
                .Select(car => new CarListItemDto
                {
                    Id = car.Id,
                    Manufacturer = car.Manufacturer,
                    Model = car.Model,
                    RegistrationNo = car.RegistrationNo,
                    OpenOperationsCount = car.Operations.Count(op => op.Status != OperationStatus.Done)
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}
