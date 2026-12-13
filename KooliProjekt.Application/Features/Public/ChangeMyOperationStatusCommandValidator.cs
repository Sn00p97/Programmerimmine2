using FluentValidation;

namespace KooliProjekt.Application.Features.Public
{
    public class ChangeMyOperationStatusCommandValidator : AbstractValidator<ChangeMyOperationStatusCommand>
    {
        public ChangeMyOperationStatusCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Id must be greater than 0.");

            RuleFor(x => x.Status)
                .IsInEnum().WithMessage("Status must be 0 (Waiting), 1 (InProgress) or 2 (Done).");

            RuleFor(x => x.Cost)
                .GreaterThanOrEqualTo(0).When(x => x.Cost.HasValue).WithMessage("Cost cannot be negative.");
        }
    }
}
