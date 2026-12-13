using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Cars
{
    public class ListCarsQueryHandler : IRequestHandler<ListCarsQuery, OperationResult<PagedResult<CarListItemDto>>>
    {
        private readonly ICarRepository _carRepository;

        public ListCarsQueryHandler(ICarRepository carRepository)
        {
            _carRepository = carRepository;
        }

        public async Task<OperationResult<PagedResult<CarListItemDto>>> Handle(ListCarsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<CarListItemDto>>();
            var page = await _carRepository.ListAsync(request.Page, request.PageSize);

            result.Value = new PagedResult<CarListItemDto>
            {
                CurrentPage = page.CurrentPage,
                PageSize = page.PageSize,
                PageCount = page.PageCount,
                RowCount = page.RowCount,
                Results = page.Results.Select(car => new CarListItemDto
                {
                    Id = car.Id,
                    Manufacturer = car.Manufacturer,
                    Model = car.Model,
                    RegistrationNo = car.RegistrationNo,
                    OpenOperationsCount = car.Operations.Count(op => op.Status != OperationStatus.Done)
                }).ToList()
            };

            return result;
        }
    }
}
