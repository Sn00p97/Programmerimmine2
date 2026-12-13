using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.OperationTypes
{
    public class SaveOperationTypeCommandHandler : IRequestHandler<SaveOperationTypeCommand, OperationResult>
    {
        private readonly IOperationTypeRepository _operationTypeRepository;

        public SaveOperationTypeCommandHandler(IOperationTypeRepository operationTypeRepository)
        {
            _operationTypeRepository = operationTypeRepository;
        }

        public async Task<OperationResult> Handle(SaveOperationTypeCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var type = new OperationType();
            if (request.Id != 0)
            {
                type = await _operationTypeRepository.GetByIdAsync(request.Id);
                if (type == null)
                {
                    return result.AddError("Cannot find operation type with id " + request.Id);
                }
            }

            type.Name = request.Name?.Trim();

            if (request.Id == 0)
            {
                await _operationTypeRepository.AddAsync(type);
            }
            else
            {
                await _operationTypeRepository.UpdateAsync(type);
            }

            return result;
        }
    }
}
