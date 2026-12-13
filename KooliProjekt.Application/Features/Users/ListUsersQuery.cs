using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Users
{
    public class ListUsersQuery : IRequest<OperationResult<PagedResult<UserListItemDto>>>
    {
        public int Page { get; set; }
        public int PageSize { get; set; }

        // Tekstiotsing ees- või perekonnanime ja kasutajanime järgi
        public string Name { get; set; }
        public string UserName { get; set; }

        // Fikseeritud väärtus
        public bool? IsAdmin { get; set; }

        // Vahemik: pooleli operatsioonide arv
        public int? OpenOperationsFrom { get; set; }
        public int? OpenOperationsTo { get; set; }

        // Erijuht: kas töötajal on üldse operatsioone määratud
        public bool? HasOperations { get; set; }
    }
}
