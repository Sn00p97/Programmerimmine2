using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Cars
{
    public class SaveCarCommandHandler : IRequestHandler<SaveCarCommand, OperationResult>
    {
        private readonly ICarRepository _carRepository;

        public SaveCarCommandHandler(ICarRepository carRepository)
        {
            _carRepository = carRepository;
        }

        public async Task<OperationResult> Handle(SaveCarCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var car = new Car();
            if (request.Id != 0)
            {
                car = await _carRepository.GetByIdAsync(request.Id);
                if (car == null)
                {
                    return result.AddError("Cannot find car with id " + request.Id);
                }
            }

            car.Manufacturer = request.Manufacturer?.Trim();
            car.Model = request.Model?.Trim();
            car.RegistrationNo = request.RegistrationNo?.Trim().ToUpper();

            if (request.Id == 0)
            {
                await _carRepository.AddAsync(car);
            }
            else
            {
                await _carRepository.UpdateAsync(car);
            }

            return result;
        }
    }
}
