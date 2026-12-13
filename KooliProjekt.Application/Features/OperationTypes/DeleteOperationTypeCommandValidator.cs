using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.OperationTypes
{
    public class DeleteOperationTypeCommandValidator : AbstractValidator<DeleteOperationTypeCommand>
    {
        public DeleteOperationTypeCommandValidator(ApplicationDbContext dbContext)
        {
            // Kui reegli esimene kontroll ebaõnnestub, siis järgmisi sama välja kontrolle ei tehta
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Id must be greater than 0.")
                .Must(id => !dbContext.Operations.Any(op => op.OperationTypeId == id))
                .WithMessage("Operation type is used by operations and cannot be deleted.");
        }
    }
}
