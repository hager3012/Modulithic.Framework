using CoreModule.Application.DTOs.EventType;
using FluentValidation;

namespace CoreModule.Application.Validators;

public class EventTypeValidator : AbstractValidator<CreateUpdateEventTypeDto>
{
    public EventTypeValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required.");
    }
}