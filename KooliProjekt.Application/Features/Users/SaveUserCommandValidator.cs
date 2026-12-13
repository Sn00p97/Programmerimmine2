using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.Users
{
    public class SaveUserCommandValidator : AbstractValidator<SaveUserCommand>
    {
        public SaveUserCommandValidator(ApplicationDbContext dbContext)
        {
            // Kui reegli esimene kontroll ebaõnnestub, siis järgmisi sama välja kontrolle ei tehta
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.Id)
                .GreaterThanOrEqualTo(0).WithMessage("Id must be greater than or equal to 0.");

            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("First name is required.")
                .MaximumLength(50).WithMessage("First name must not exceed 50 characters.");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Last name is required.")
                .MaximumLength(50).WithMessage("Last name must not exceed 50 characters.");

            RuleFor(x => x.UserName)
                .NotEmpty().WithMessage("User name is required.")
                .MaximumLength(25).WithMessage("User name must not exceed 25 characters.")
                .Matches("^[a-zA-Z0-9._-]+$").WithMessage("User name can contain only letters, digits, dots, dashes and underscores.")
                .Custom((userName, context) =>
                {
                    var command = context.InstanceToValidate;
                    var cleaned = userName.Trim();
                    var exists = dbContext.Users
                        .Any(user => user.UserName == cleaned && user.Id != command.Id);

                    if (exists)
                    {
                        context.AddFailure("UserName", "User name is already taken.");
                    }
                });

            // Uuel kasutajal peab parool olema, olemasoleval võib selle tühjaks jätta
            RuleFor(x => x.Password)
                .NotEmpty().When(x => x.Id == 0).WithMessage("Password is required for a new user.");

            RuleFor(x => x.Password)
                .MinimumLength(8).WithMessage("Password must be at least 8 characters long.")
                .MaximumLength(100).WithMessage("Password must not exceed 100 characters.")
                .When(x => !string.IsNullOrEmpty(x.Password));
        }
    }
}
