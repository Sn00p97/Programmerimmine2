using System.Linq;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public class OperationRepository : BaseRepository<Operation>, IOperationRepository
    {
        public OperationRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }

        public override async Task<Operation> GetByIdAsync(int id)
        {
            return await DbContext.Operations
                .Include(op => op.Car)
                .Include(op => op.OperationType)
                .Include(op => op.User)
                .FirstOrDefaultAsync(item => item.Id == id);
        }

        public override async Task<PagedResult<Operation>> ListAsync(int pageNumber, int pageSize)
        {
            return await DbContext.Operations
                .Include(op => op.Car)
                .Include(op => op.OperationType)
                .Include(op => op.User)
                .OrderByDescending(op => op.Date)
                .ThenByDescending(op => op.Id)
                .GetPagedAsync(pageNumber, pageSize);
        }
    }
}
