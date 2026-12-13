using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Operations
{
    public class GetOperationQueryHandler : IRequestHandler<GetOperationQuery, OperationResult<OperationDto>>
    {
        private readonly ApplicationDbContext _dbContext;

        public GetOperationQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<OperationDto>> Handle(GetOperationQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<OperationDto>();
            result.Value = await _dbContext.Operations
                .AsNoTracking()
                .Where(op => op.Id == request.Id)
                .Select(op => new OperationDto
                {
                    Id = op.Id,
                    Date = op.Date,
                    Status = op.Status,
                    Cost = op.Cost,
                    CarId = op.CarId,
                    CarRegistrationNo = op.Car.RegistrationNo,
                    CarName = op.Car.Manufacturer + " " + op.Car.Model,
                    OperationTypeId = op.OperationTypeId,
                    OperationTypeName = op.OperationType.Name,
                    UserId = op.UserId,
                    UserFullName = op.User.FirstName + " " + op.User.LastName
                })
                .FirstOrDefaultAsync(cancellationToken);

            return result;
        }
    }
}
