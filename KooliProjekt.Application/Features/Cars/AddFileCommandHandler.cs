using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Files;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Cars
{
    public class AddFileCommandHandler : IRequestHandler<AddFileCommand, OperationResult<string>>
    {
        private readonly IFileClient _fileClient;

        public AddFileCommandHandler(IFileClient fileClient)
        {
            _fileClient = fileClient;
        }

        public async Task<OperationResult<string>> Handle(AddFileCommand request, CancellationToken cancellationToken)
        {
            // Faili nimeks pannakse GUID, et sama nimega failid üksteist üle ei kirjutaks
            var extension = Path.GetExtension(request.FileName).ToLower();
            var fileName = Guid.NewGuid().ToString() + extension;

            await _fileClient.Save(FileStore.Cars, request.CarId.ToString(), fileName, request.InputStream);

            return new OperationResult<string>(fileName);
        }
    }
}
