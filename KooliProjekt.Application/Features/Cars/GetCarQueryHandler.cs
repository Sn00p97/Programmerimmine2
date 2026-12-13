using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Cars
{
    public class GetCarQueryHandler : IRequestHandler<GetCarQuery, OperationResult<CarDto>>
    {
        private readonly ApplicationDbContext _dbContext;

        public GetCarQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<CarDto>> Handle(GetCarQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<CarDto>();
            result.Value = await _dbContext.Cars
                .AsNoTracking()
                .Where(car => car.Id == request.Id)
                .Select(car => new CarDto
                {
                    Id = car.Id,
                    Manufacturer = car.Manufacturer,
                    Model = car.Model,
                    RegistrationNo = car.RegistrationNo,
                    Operations = car.Operations
                        .OrderByDescending(op => op.Date)
                        .Take(10)
                        .Select(op => new OperationListItemDto
                        {
                            Id = op.Id,
                            Date = op.Date,
                            Status = op.Status,
                            Cost = op.Cost,
                            CarRegistrationNo = car.RegistrationNo,
                            OperationTypeName = op.OperationType.Name,
                            UserFullName = op.User.FirstName + " " + op.User.LastName
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync(cancellationToken);

            return result;
        }
    }
}
