using System.Linq;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public class CarRepository : BaseRepository<Car>, ICarRepository
    {
        public CarRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }

        public override async Task<Car> GetByIdAsync(int id)
        {
            return await DbContext.Cars
                .Include(car => car.Operations)
                    .ThenInclude(op => op.OperationType)
                .Include(car => car.Operations)
                    .ThenInclude(op => op.User)
                .FirstOrDefaultAsync(item => item.Id == id);
        }

        public override async Task<PagedResult<Car>> ListAsync(int pageNumber, int pageSize)
        {
            return await DbContext.Cars
                .Include(car => car.Operations)
                .OrderBy(car => car.RegistrationNo)
                .GetPagedAsync(pageNumber, pageSize);
        }
    }
}
