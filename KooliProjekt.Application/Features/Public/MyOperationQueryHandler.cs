using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Authentication;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class MyOperationQueryHandler : IRequestHandler<MyOperationQuery, OperationResult<OperationDto>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public MyOperationQueryHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<OperationDto>> Handle(MyOperationQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<OperationDto>();

            var userId = _userProvider.GetUserId();
            if (userId == null)
            {
                return result.AddError("User not found");
            }

            // Teise töötaja operatsiooni puhul tagastatakse null => NotFound
            result.Value = await _dbContext.Operations
                .AsNoTracking()
                .Where(op => op.Id == request.Id && op.UserId == userId.Value)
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
