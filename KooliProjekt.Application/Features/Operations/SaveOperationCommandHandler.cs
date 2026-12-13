using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Operations
{
    public class SaveOperationCommandHandler : IRequestHandler<SaveOperationCommand, OperationResult>
    {
        private readonly IOperationRepository _operationRepository;

        public SaveOperationCommandHandler(IOperationRepository operationRepository)
        {
            _operationRepository = operationRepository;
        }

        public async Task<OperationResult> Handle(SaveOperationCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var op = new Operation();
            if (request.Id != 0)
            {
                op = await _operationRepository.GetByIdAsync(request.Id);
                if (op == null)
                {
                    return result.AddError("Cannot find operation with id " + request.Id);
                }
            }

            op.Date = request.Date.Date;
            op.Status = request.Status;
            op.Cost = request.Cost;
            op.CarId = request.CarId;
            op.OperationTypeId = request.OperationTypeId;
            op.UserId = request.UserId;

            if (request.Id == 0)
            {
                await _operationRepository.AddAsync(op);
            }
            else
            {
                await _operationRepository.UpdateAsync(op);
            }

            return result;
        }
    }
}
