using System.Linq;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        public UserRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }

        public override async Task<User> GetByIdAsync(int id)
        {
            return await DbContext.Users
                .AsQueryable()
                .FirstOrDefaultAsync(item => item.Id == id);
        }

        public override async Task<PagedResult<User>> ListAsync(int pageNumber, int pageSize)
        {
            return await DbContext.Users
                .Include(user => user.Operations)
                .OrderBy(user => user.LastName)
                .ThenBy(user => user.FirstName)
                .GetPagedAsync(pageNumber, pageSize);
        }
    }
}
