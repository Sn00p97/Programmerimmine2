using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Operations
{
    public class SaveOperationCommandHandler : IRequestHandler<SaveOperationCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;

        public SaveOperationCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult> Handle(SaveOperationCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var operation = new Operation();
            if (request.Id == 0)
            {
                _dbContext.Add(operation);
            }
            else
            {
                operation = await _dbContext.Operations.FindAsync(new object[] { request.Id }, cancellationToken);
                if (operation == null)
                {
                    return result.AddError("Cannot find operation with id " + request.Id);
                }
            }

            operation.Date = request.Date.Date;
            operation.Status = request.Status;
            operation.Cost = request.Cost;
            operation.CarId = request.CarId;
            operation.OperationTypeId = request.OperationTypeId;
            operation.UserId = request.UserId;

            await _dbContext.SaveChangesAsync(cancellationToken);

            return result;
        }
    }
}
