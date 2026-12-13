using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Authentication;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class MyProfileQueryHandler : IRequestHandler<MyProfileQuery, OperationResult<UserDto>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public MyProfileQueryHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<UserDto>> Handle(MyProfileQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<UserDto>();

            var userId = _userProvider.GetUserId();
            if (userId == null)
            {
                return result.AddError("User not found");
            }

            result.Value = await _dbContext.Users
                .AsNoTracking()
                .Where(user => user.Id == userId.Value)
                .Select(user => new UserDto
                {
                    Id = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    UserName = user.UserName,
                    IsAdmin = user.IsAdmin
                })
                .FirstOrDefaultAsync(cancellationToken);

            return result;
        }
    }
}
