using FluentValidation;

namespace KooliProjekt.Application.Features.OperationTypes
{
    public class ListOperationTypesQueryValidator : AbstractValidator<ListOperationTypesQuery>
    {
        public ListOperationTypesQueryValidator()
        {
            // Kui reegli esimene kontroll ebaõnnestub, siis järgmisi sama välja kontrolle ei tehta
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.Page)
                .GreaterThanOrEqualTo(1).WithMessage("Page must be greater than or equal to 1.");
            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 100).WithMessage("PageSize must be between 1 and 100.");
        }
    }
}
