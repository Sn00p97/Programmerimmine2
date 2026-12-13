using System.Linq;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public class OperationTypeRepository : BaseRepository<OperationType>, IOperationTypeRepository
    {
        public OperationTypeRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }

        public override async Task<OperationType> GetByIdAsync(int id)
        {
            return await DbContext.OperationTypes
                .Include(type => type.Operations)
                .FirstOrDefaultAsync(item => item.Id == id);
        }

        public override async Task<PagedResult<OperationType>> ListAsync(int pageNumber, int pageSize)
        {
            return await DbContext.OperationTypes
                .Include(type => type.Operations)
                .OrderBy(type => type.Name)
                .GetPagedAsync(pageNumber, pageSize);
        }
    }
}
