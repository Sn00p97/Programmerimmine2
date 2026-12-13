using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.OperationTypes
{
    public class GetOperationTypeQueryHandler : IRequestHandler<GetOperationTypeQuery, OperationResult<OperationTypeDto>>
    {
        private readonly IOperationTypeRepository _operationTypeRepository;

        public GetOperationTypeQueryHandler(IOperationTypeRepository operationTypeRepository)
        {
            _operationTypeRepository = operationTypeRepository;
        }

        public async Task<OperationResult<OperationTypeDto>> Handle(GetOperationTypeQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<OperationTypeDto>();

            var type = await _operationTypeRepository.GetByIdAsync(request.Id);
            if (type == null)
            {
                return result;
            }

            // Entity => DTO teisendus
            result.Value = new OperationTypeDto
            {
                Id = type.Id,
                Name = type.Name,
                OperationsCount = type.Operations.Count
            };

            return result;
        }
    }
}
