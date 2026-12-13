using System.Linq;
using System.Text.RegularExpressions;
using FluentValidation;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.Cars
{
    public class SaveCarCommandValidator : AbstractValidator<SaveCarCommand>
    {
        public SaveCarCommandValidator(ApplicationDbContext dbContext)
        {
            // Kui reegli esimene kontroll ebaõnnestub, siis järgmisi sama välja kontrolle ei tehta
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.Id)
                .GreaterThanOrEqualTo(0).WithMessage("Id must be greater than or equal to 0.");

            RuleFor(x => x.Manufacturer)
                .NotEmpty().WithMessage("Manufacturer is required.")
                .MaximumLength(50).WithMessage("Manufacturer must not exceed 50 characters.");

            RuleFor(x => x.Model)
                .NotEmpty().WithMessage("Model is required.")
                .MaximumLength(50).WithMessage("Model must not exceed 50 characters.");

            RuleFor(x => x.RegistrationNo)
                .NotEmpty().WithMessage("Registration number is required.")
                .Must(no => Regex.IsMatch(no.Trim().ToUpper(), "^[A-Z0-9]{2,10}$"))
                .WithMessage("Registration number must contain 2-10 letters or digits without spaces (e.g. 123ABC).")
                .Custom((registrationNo, context) =>
                {
                    var command = context.InstanceToValidate;
                    var cleaned = registrationNo.Trim().ToUpper();
                    var exists = dbContext.Cars
                        .Any(car => car.RegistrationNo == cleaned && car.Id != command.Id);

                    if (exists)
                    {
                        context.AddFailure("RegistrationNo", "A car with the same registration number already exists.");
                    }
                });
        }
    }
}
