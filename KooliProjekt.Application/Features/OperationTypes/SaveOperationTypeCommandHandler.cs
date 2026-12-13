using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.OperationTypes
{
    public class SaveOperationTypeCommandHandler : IRequestHandler<SaveOperationTypeCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;

        public SaveOperationTypeCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult> Handle(SaveOperationTypeCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var type = new OperationType();
            if (request.Id == 0)
            {
                _dbContext.Add(type);
            }
            else
            {
                type = await _dbContext.OperationTypes.FindAsync(new object[] { request.Id }, cancellationToken);
                if (type == null)
                {
                    return result.AddError("Cannot find operation type with id " + request.Id);
                }
            }

            type.Name = request.Name?.Trim();

            await _dbContext.SaveChangesAsync(cancellationToken);

            return result;
        }
    }
}
