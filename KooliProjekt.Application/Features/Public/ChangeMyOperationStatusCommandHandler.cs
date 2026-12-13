using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Authentication;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class ChangeMyOperationStatusCommandHandler : IRequestHandler<ChangeMyOperationStatusCommand, OperationResult<int?>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public ChangeMyOperationStatusCommandHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<int?>> Handle(ChangeMyOperationStatusCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<int?>();

            var userId = _userProvider.GetUserId();
            if (userId == null)
            {
                return result.AddError("User not found");
            }

            var operation = await _dbContext.Operations
                .Where(op => op.Id == request.Id && op.UserId == userId.Value)
                .FirstOrDefaultAsync(cancellationToken);

            // Võõra või olematu operatsiooni korral Value jääb null => NotFound
            if (operation == null)
            {
                return result;
            }

            if (operation.Status == OperationStatus.Done)
            {
                return result.AddError("Operation is already done and its status cannot be changed.");
            }

            if (request.Status < operation.Status)
            {
                return result.AddError("Status cannot be moved backwards.");
            }

            operation.Status = request.Status;
            if (request.Cost.HasValue)
            {
                operation.Cost = request.Cost;
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            result.Value = operation.Id;
            return result;
        }
    }
}
