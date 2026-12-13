using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Töötaja saab muuta ainult oma nime. Kasutajanime ja admin-õigust muudab administraator.
    public class UpdateMyProfileCommand : IRequest<OperationResult<int?>>, ITransactional
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}
