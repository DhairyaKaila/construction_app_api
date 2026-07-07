using ConstructionManagement.Application.DTOs;
using FluentValidation;

namespace ConstructionManagement.Application.Validators;

/// <summary>
/// Validator for CreateMaterialConsumptionDto
/// </summary>
public class CreateMaterialConsumptionDtoValidator : AbstractValidator<CreateMaterialConsumptionDto>
{
    public CreateMaterialConsumptionDtoValidator()
    {
        RuleFor(x => x.ConsumptionNumber)
            .NotEmpty().WithMessage("Consumption number is required")
            .MaximumLength(50).WithMessage("Consumption number must not exceed 50 characters");

        RuleFor(x => x.ConsumptionDate)
            .NotEmpty().WithMessage("Consumption date is required");

        RuleFor(x => x.SiteID)
            .GreaterThan(0).WithMessage("Site ID is required");

        RuleFor(x => x.MaterialID)
            .GreaterThan(0).WithMessage("Material ID is required");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("Quantity must be greater than 0");

        RuleFor(x => x.WorkTypeID)
            .GreaterThan(0).When(x => x.WorkTypeID.HasValue).WithMessage("Work type ID must be greater than 0");
    }
}

/// <summary>
/// Validator for UpdateMaterialConsumptionDto
/// </summary>
public class UpdateMaterialConsumptionDtoValidator : AbstractValidator<UpdateMaterialConsumptionDto>
{
    public UpdateMaterialConsumptionDtoValidator()
    {
        RuleFor(x => x.ConsumptionNumber)
            .NotEmpty().WithMessage("Consumption number is required")
            .MaximumLength(50).WithMessage("Consumption number must not exceed 50 characters");

        RuleFor(x => x.ConsumptionDate)
            .NotEmpty().WithMessage("Consumption date is required");

        RuleFor(x => x.SiteID)
            .GreaterThan(0).WithMessage("Site ID is required");

        RuleFor(x => x.MaterialID)
            .GreaterThan(0).WithMessage("Material ID is required");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("Quantity must be greater than 0");

        RuleFor(x => x.WorkTypeID)
            .GreaterThan(0).When(x => x.WorkTypeID.HasValue).WithMessage("Work type ID must be greater than 0");
    }
}
