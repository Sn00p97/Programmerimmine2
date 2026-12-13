using System.IO;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Cars
{
    // Tagastab auto pildi faili sisu
    public class GetFileCommand : IRequest<OperationResult<Stream>>
    {
        public int CarId { get; set; }
        public string FileName { get; set; }
    }
}
