using System;
using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.Operations
{
    public class SaveOperationCommandValidator : AbstractValidator<SaveOperationCommand>
    {
        public SaveOperationCommandValidator(ApplicationDbContext dbContext)
        {
            // Kui reegli esimene kontroll ebaõnnestub, siis järgmisi sama välja kontrolle ei tehta
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.Id)
                .GreaterThanOrEqualTo(0).WithMessage("Id must be greater than or equal to 0.");

            RuleFor(x => x.Date)
                .NotEmpty().WithMessage("Date is required.")
                .GreaterThan(new DateTime(2000, 1, 1)).WithMessage("Date is not valid.")
                .LessThan(DateTime.Today.AddYears(2)).WithMessage("Date cannot be more than 2 years in the future.");

            RuleFor(x => x.Status)
                .IsInEnum().WithMessage("Status must be 0 (Waiting), 1 (InProgress) or 2 (Done).")
                .Custom((status, context) =>
                {
                    // Staatus liigub ainult edasi: Ootel -> Tegemisel -> Valmis
                    var command = context.InstanceToValidate;
                    if (command.Id == 0)
                    {
                        return;
                    }

                    var current = dbContext.Operations
                        .Where(op => op.Id == command.Id)
                        .Select(op => (OperationStatus?)op.Status)
                        .FirstOrDefault();

                    if (current == null)
                    {
                        context.AddFailure("Id", "Operation does not exist.");
                    }
                    else if (status < current.Value)
                    {
                        context.AddFailure("Status", "Status cannot be moved backwards.");
                    }
                });

            RuleFor(x => x.Cost)
                .GreaterThanOrEqualTo(0).When(x => x.Cost.HasValue).WithMessage("Cost cannot be negative.")
                .LessThanOrEqualTo(1000000).When(x => x.Cost.HasValue).WithMessage("Cost is too large.");

            RuleFor(x => x.CarId)
                .Must(id => dbContext.Cars.Any(car => car.Id == id))
                .WithMessage("Car does not exist.");

            RuleFor(x => x.OperationTypeId)
                .Must(id => dbContext.OperationTypes.Any(type => type.Id == id))
                .WithMessage("Operation type does not exist.");

            RuleFor(x => x.UserId)
                .Must(id => dbContext.Users.Any(user => user.Id == id))
                .WithMessage("User does not exist.");
        }
    }
}
