using FluentValidation;
using ServiceRequestCQRS.Commands.CloseServiceRequest;

namespace ServiceRequestCQRS.Validators;

public class CloseServiceRequestCommandValidator
    : AbstractValidator<CloseServiceRequestCommand>
{
    public CloseServiceRequestCommandValidator()
    {
        RuleFor(x => x.ServiceRequestId).NotEmpty()
            .WithMessage("ServiceRequestId is required.");

    }
}