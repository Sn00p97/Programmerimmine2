using System.IO;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Cars
{
    // Lisab autole pildi
    public class AddFileCommand : IRequest<OperationResult<string>>
    {
        public int CarId { get; set; }
        public string FileName { get; set; }
        public Stream InputStream { get; set; }
    }
}
