using FluentValidation;
using ServiceRequestCQRS.Commands.CancelServiceRequest;

namespace ServiceRequestCQRS.Validators;

public class CancelServiceRequestCommandValidator
    : AbstractValidator<CancelServiceRequestCommand>
{
    public CancelServiceRequestCommandValidator()
    {
        RuleFor(x => x.ServiceRequestId)
            .GreaterThan(0);

        RuleFor(x => x.Reason)
            .NotEmpty()
            .MaximumLength(300);
    }
}