using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Authentication;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Users
{
    public class SaveUserCommandHandler : IRequestHandler<SaveUserCommand, OperationResult>
    {
        private readonly IUserRepository _userRepository;

        public SaveUserCommandHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<OperationResult> Handle(SaveUserCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var user = new User();
            if (request.Id != 0)
            {
                user = await _userRepository.GetByIdAsync(request.Id);
                if (user == null)
                {
                    return result.AddError("Cannot find user with id " + request.Id);
                }
            }

            user.FirstName = request.FirstName?.Trim();
            user.LastName = request.LastName?.Trim();
            user.UserName = request.UserName?.Trim();
            user.IsAdmin = request.IsAdmin;

            // Parooli muudetakse ainult siis, kui see on kaasa antud
            if (!string.IsNullOrEmpty(request.Password))
            {
                user.PasswordHash = PasswordHelper.Hash(request.Password);
            }

            if (request.Id == 0)
            {
                await _userRepository.AddAsync(user);
            }
            else
            {
                await _userRepository.UpdateAsync(user);
            }

            return result;
        }
    }
}
