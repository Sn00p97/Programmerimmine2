using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.Cars
{
    public class AddFileCommandValidator : AbstractValidator<AddFileCommand>
    {
        public AddFileCommandValidator(ApplicationDbContext dbContext)
        {
            // Kui reegli esimene kontroll ebaõnnestub, siis järgmisi sama välja kontrolle ei tehta
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.CarId)
                .GreaterThan(0).WithMessage("CarId must be greater than 0.")
                .Must(carId => dbContext.Cars.Any(car => car.Id == carId))
                .WithMessage("Car does not exist.");

            RuleFor(x => x.FileName)
                .NotEmpty().WithMessage("File is required.")
                .Must(FileValidationRules.HasAllowedExtension)
                .WithMessage("Only image files are allowed (" + string.Join(", ", FileValidationRules.AllowedExtensions) + ").");

            RuleFor(x => x.InputStream)
                .NotNull().WithMessage("File content is missing.");
        }
    }
}
