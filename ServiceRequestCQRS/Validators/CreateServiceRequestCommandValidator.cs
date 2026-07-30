using FluentValidation;
using ServiceRequestCQRS.Commands.CreateServiceRequest;
namespace ServiceRequestCQRS.Validators;

public class CreateServiceRequestCommandValidator
    : AbstractValidator<CreateServiceRequestCommand>
{
    public CreateServiceRequestCommandValidator()
    {
        RuleFor(x => x.CustomerName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Issue)
            .NotEmpty()
            .MaximumLength(500);
    }
}