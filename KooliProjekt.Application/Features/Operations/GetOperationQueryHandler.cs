using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using MediatR;

namespace KooliProjekt.Application.Features.Operations
{
    public class GetOperationQueryHandler : IRequestHandler<GetOperationQuery, Operation>
    {
        private readonly ApplicationDbContext _dbContext;

        public GetOperationQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Operation> Handle(GetOperationQuery request, CancellationToken cancellationToken)
        {
            return await _dbContext.Operations.FindAsync(new object[] { request.Id }, cancellationToken);
        }
    }
}
