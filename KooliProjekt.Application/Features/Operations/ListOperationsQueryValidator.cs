using FluentValidation;

namespace KooliProjekt.Application.Features.Operations
{
    public class ListOperationsQueryValidator : AbstractValidator<ListOperationsQuery>
    {
        public ListOperationsQueryValidator()
        {
            // Kui reegli esimene kontroll ebaõnnestub, siis järgmisi sama välja kontrolle ei tehta
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.Page)
                .GreaterThanOrEqualTo(1).WithMessage("Page must be greater than or equal to 1.");
            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 100).WithMessage("PageSize must be between 1 and 100.");
            RuleFor(x => x.Status)
                .IsInEnum().When(x => x.Status.HasValue).WithMessage("Unknown status.");
        }
    }
}
