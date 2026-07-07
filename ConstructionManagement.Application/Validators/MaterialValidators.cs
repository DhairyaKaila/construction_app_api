using ConstructionManagement.Application.DTOs;
using FluentValidation;

namespace ConstructionManagement.Application.Validators;

/// <summary>
/// Validator for CreateMaterialDto
/// </summary>
public class CreateMaterialDtoValidator : AbstractValidator<CreateMaterialDto>
{
    public CreateMaterialDtoValidator()
    {
        RuleFor(x => x.MaterialName)
            .NotEmpty().WithMessage("Material name is required")
            .MaximumLength(200).WithMessage("Material name must not exceed 200 characters");

        RuleFor(x => x.MaterialCode)
            .NotEmpty().WithMessage("Material code is required")
            .MaximumLength(50).WithMessage("Material code must not exceed 50 characters");

        RuleFor(x => x.Category)
            .MaximumLength(100).WithMessage("Category must not exceed 100 characters");

        RuleFor(x => x.Description)
            .MaximumLength(500).When(x => !string.IsNullOrEmpty(x.Description))
            .WithMessage("Description must not exceed 500 characters");
    }
}

/// <summary>
/// Validator for UpdateMaterialDto
/// </summary>
public class UpdateMaterialDtoValidator : AbstractValidator<UpdateMaterialDto>
{
    public UpdateMaterialDtoValidator()
    {
        RuleFor(x => x.MaterialName)
            .NotEmpty().WithMessage("Material name is required")
            .MaximumLength(200).WithMessage("Material name must not exceed 200 characters");

        RuleFor(x => x.MaterialCode)
            .NotEmpty().WithMessage("Material code is required")
            .MaximumLength(50).WithMessage("Material code must not exceed 50 characters");

        RuleFor(x => x.Category)
            .MaximumLength(100).WithMessage("Category must not exceed 100 characters");

        RuleFor(x => x.Description)
            .MaximumLength(500).When(x => !string.IsNullOrEmpty(x.Description))
            .WithMessage("Description must not exceed 500 characters");
    }
}
