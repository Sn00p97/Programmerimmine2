using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Cars
{
    public class GetCarQueryHandler : IRequestHandler<GetCarQuery, OperationResult<CarDto>>
    {
        private readonly ICarRepository _carRepository;

        public GetCarQueryHandler(ICarRepository carRepository)
        {
            _carRepository = carRepository;
        }

        public async Task<OperationResult<CarDto>> Handle(GetCarQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<CarDto>();

            var car = await _carRepository.GetByIdAsync(request.Id);
            if (car == null)
            {
                return result;
            }

            // Entity => DTO teisendus
            result.Value = new CarDto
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
            };

            return result;
        }
    }
}
