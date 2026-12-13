using System.Collections.Generic;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Cars
{
    // Tagastab autoga seotud failide nimed
    public class ListFilesQuery : IRequest<OperationResult<IList<string>>>
    {
        public int CarId { get; set; }
    }
}
