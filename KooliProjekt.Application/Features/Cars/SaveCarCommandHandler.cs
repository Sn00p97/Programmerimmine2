using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Cars
{
    public class SaveCarCommandHandler : IRequestHandler<SaveCarCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;

        public SaveCarCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult> Handle(SaveCarCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var car = new Car();
            if (request.Id == 0)
            {
                _dbContext.Add(car);
            }
            else
            {
                car = await _dbContext.Cars.FindAsync(new object[] { request.Id }, cancellationToken);
                if (car == null)
                {
                    return result.AddError("Cannot find car with id " + request.Id);
                }
            }

            car.Manufacturer = request.Manufacturer?.Trim();
            car.Model = request.Model?.Trim();
            car.RegistrationNo = request.RegistrationNo?.Trim().ToUpper();

            await _dbContext.SaveChangesAsync(cancellationToken);

            return result;
        }
    }
}
