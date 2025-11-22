using Aiquaa.Application.DTOs;
using FluentValidation;

namespace Aiquaa.Application.Validators;

public class CreateMythDtoValidator : AbstractValidator<CreateMythDto>
{
    public CreateMythDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100).WithMessage("El nombre es obligatorio y no puede exceder 100 caracteres.");
        RuleFor(x => x.OriginRegion).NotEmpty().WithMessage("La región de origen es obligatoria.");
        RuleFor(x => x.ShortSummary).NotEmpty().MaximumLength(200).WithMessage("El resumen corto es obligatorio y debe ser breve.");
        RuleFor(x => x.FullStory).NotEmpty().WithMessage("La historia completa es obligatoria.");
        RuleFor(x => x.Era).IsInEnum().WithMessage("La era debe ser válida.");
        RuleFor(x => x.Category).IsInEnum().WithMessage("La categoría debe ser válida.");
        RuleFor(x => x.DangerLevel).IsInEnum().WithMessage("El nivel de peligro debe ser válido.");
    }
}

public class CreateCharacterDtoValidator : AbstractValidator<CreateCharacterDto>
{
    public CreateCharacterDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Role).NotEmpty();
        RuleFor(x => x.Type).IsInEnum();
        RuleFor(x => x.AssociatedMythId).NotEmpty();
    }
}

public class CreateLocationDtoValidator : AbstractValidator<CreateLocationDto>
{
    public CreateLocationDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Region).NotEmpty();
        RuleFor(x => x.RiskLevel).IsInEnum();
    }
}

public class CreateStoryEventDtoValidator : AbstractValidator<CreateStoryEventDto>
{
    public CreateStoryEventDtoValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Order).GreaterThan(0);
        RuleFor(x => x.Summary).NotEmpty();
        RuleFor(x => x.MythId).NotEmpty();
    }
}
