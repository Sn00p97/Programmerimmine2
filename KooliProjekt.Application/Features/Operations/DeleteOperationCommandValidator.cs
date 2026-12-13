using FluentValidation;

namespace KooliProjekt.Application.Features.Operations
{
    public class DeleteOperationCommandValidator : AbstractValidator<DeleteOperationCommand>
    {
        public DeleteOperationCommandValidator()
        {
            // Kui reegli esimene kontroll ebaõnnestub, siis järgmisi sama välja kontrolle ei tehta
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Id must be greater than 0.");
        }
    }
}
