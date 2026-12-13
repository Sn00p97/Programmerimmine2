using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Operations
{
    public class GetOperationQueryHandler : IRequestHandler<GetOperationQuery, OperationResult<OperationDto>>
    {
        private readonly IOperationRepository _operationRepository;

        public GetOperationQueryHandler(IOperationRepository operationRepository)
        {
            _operationRepository = operationRepository;
        }

        public async Task<OperationResult<OperationDto>> Handle(GetOperationQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<OperationDto>();

            var op = await _operationRepository.GetByIdAsync(request.Id);
            if (op == null)
            {
                return result;
            }

            // Entity => DTO teisendus
            result.Value = new OperationDto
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
            };

            return result;
        }
    }
}
