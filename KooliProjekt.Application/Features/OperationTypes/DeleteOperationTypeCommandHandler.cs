using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.OperationTypes
{
    public class DeleteOperationTypeCommandHandler : IRequestHandler<DeleteOperationTypeCommand, OperationResult>
    {
        private readonly IOperationTypeRepository _operationTypeRepository;

        public DeleteOperationTypeCommandHandler(IOperationTypeRepository operationTypeRepository)
        {
            _operationTypeRepository = operationTypeRepository;
        }

        public async Task<OperationResult> Handle(DeleteOperationTypeCommand request, CancellationToken cancellationToken)
        {
            // Seotud operatsioonid kustutab andmebaas (cascade delete)
            await _operationTypeRepository.DeleteAsync(request.Id);

            return new OperationResult();
        }
    }
}
