using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.OperationTypes
{
    public class DeleteOperationTypeCommandHandler : IRequestHandler<DeleteOperationTypeCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;

        public DeleteOperationTypeCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult> Handle(DeleteOperationTypeCommand request, CancellationToken cancellationToken)
        {
            await _dbContext.Operations
                .Where(op => op.OperationTypeId == request.Id)
                .ExecuteDeleteAsync(cancellationToken);

            await _dbContext.OperationTypes
                .Where(type => type.Id == request.Id)
                .ExecuteDeleteAsync(cancellationToken);

            return new OperationResult();
        }
    }
}
