using FluentValidation;

namespace ConstructionBot.Application.Workers.Commands;

public class RegisterWorkerCommandValidator : AbstractValidator<RegisterWorkerCommand>
{
    public RegisterWorkerCommandValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Phone).NotEmpty().Matches(@"^\+?[1-9]\d{1,14}$");
        RuleFor(x => x.ServiceType).IsInEnum();
        RuleFor(x => x.Description).NotEmpty().MaximumLength(500);
        RuleFor(x => x.PhotoStreams).NotEmpty().Must(x => x.Count >= 1 && x.Count <= 5);
    }
}
