using FluentValidation;
using ServiceRequestCQRS.Commands.AssignTechnician;

namespace ServiceRequestCQRS.Validators;

public class AssignTechnicianCommandValidator
    : AbstractValidator<AssignTechnicianCommand>
{
    public AssignTechnicianCommandValidator()
    {
        RuleFor(x => x.ServiceRequestId).NotEmpty().WithMessage("ServiceRequestId is required.");

        RuleFor(x => x.TechnicianName)
            .NotEmpty()
            .MaximumLength(100);
    }
}