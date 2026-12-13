using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.OperationTypes
{
    public class SaveOperationTypeCommandValidator : AbstractValidator<SaveOperationTypeCommand>
    {
        public SaveOperationTypeCommandValidator(ApplicationDbContext dbContext)
        {
            // Kui reegli esimene kontroll ebaõnnestub, siis järgmisi sama välja kontrolle ei tehta
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.Id)
                .GreaterThanOrEqualTo(0).WithMessage("Id must be greater than or equal to 0.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(50).WithMessage("Name must not exceed 50 characters.")
                .Custom((name, context) =>
                {
                    var command = context.InstanceToValidate;
                    var cleaned = name.Trim();
                    var exists = dbContext.OperationTypes
                        .Any(type => type.Name == cleaned && type.Id != command.Id);

                    if (exists)
                    {
                        context.AddFailure("Name", "An operation type with the same name already exists.");
                    }
                });
        }
    }
}
