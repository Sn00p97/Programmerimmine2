using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Authentication;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class ChangeMyPasswordCommandHandler : IRequestHandler<ChangeMyPasswordCommand, OperationResult<int?>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public ChangeMyPasswordCommandHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<int?>> Handle(ChangeMyPasswordCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<int?>();

            var userId = _userProvider.GetUserId();
            if (userId == null)
            {
                return result.AddError("User not found");
            }

            var user = await _dbContext.Users.FindAsync(new object[] { userId.Value }, cancellationToken);
            if (user == null)
            {
                return result;
            }

            if (!PasswordHelper.Verify(request.CurrentPassword, user.PasswordHash))
            {
                return result.AddPropertyError("CurrentPassword", "Current password is not correct.");
            }

            user.PasswordHash = PasswordHelper.Hash(request.NewPassword);
            await _dbContext.SaveChangesAsync(cancellationToken);

            result.Value = user.Id;
            return result;
        }
    }
}
