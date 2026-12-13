using FluentValidation;

namespace KooliProjekt.Application.Features.Cars
{
    public class ListFilesQueryValidator : AbstractValidator<ListFilesQuery>
    {
        public ListFilesQueryValidator()
        {
            // Kui reegli esimene kontroll ebaõnnestub, siis järgmisi sama välja kontrolle ei tehta
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.CarId)
                .GreaterThan(0).WithMessage("CarId must be greater than 0.");
        }
    }
}
