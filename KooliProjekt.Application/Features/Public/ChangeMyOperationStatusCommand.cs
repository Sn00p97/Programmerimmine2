using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Töötaja muudab endale määratud operatsiooni staatust
    public class ChangeMyOperationStatusCommand : IRequest<OperationResult<int?>>, ITransactional
    {
        public int Id { get; set; }
        public OperationStatus Status { get; set; }

        // Valmis märkimisel võib kaasa anda ka maksumuse
        public decimal? Cost { get; set; }
    }
}
