using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Operations
{
    public class DeleteOperationCommandHandler : IRequestHandler<DeleteOperationCommand, OperationResult>
    {
        private readonly IOperationRepository _operationRepository;

        public DeleteOperationCommandHandler(IOperationRepository operationRepository)
        {
            _operationRepository = operationRepository;
        }

        public async Task<OperationResult> Handle(DeleteOperationCommand request, CancellationToken cancellationToken)
        {
            // Seotud operatsioonid kustutab andmebaas (cascade delete)
            await _operationRepository.DeleteAsync(request.Id);

            return new OperationResult();
        }
    }
}
