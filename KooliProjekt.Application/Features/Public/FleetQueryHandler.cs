using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class FleetQueryHandler : IRequestHandler<FleetQuery, OperationResult<PagedResult<CarListItemDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public FleetQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<CarListItemDto>>> Handle(FleetQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<CarListItemDto>>();
            result.Value = await _dbContext.Cars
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
