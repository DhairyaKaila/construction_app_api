using ConstructionManagement.Application.DTOs;
using FluentValidation;

namespace ConstructionManagement.Application.Validators;

/// <summary>
/// Validator for CreateMaterialTransferDto
/// </summary>
public class CreateMaterialTransferDtoValidator : AbstractValidator<CreateMaterialTransferDto>
{
    public CreateMaterialTransferDtoValidator()
    {
        RuleFor(x => x.TransferNumber)
            .NotEmpty().WithMessage("Transfer number is required")
            .MaximumLength(50).WithMessage("Transfer number must not exceed 50 characters");

        RuleFor(x => x.TransferDate)
            .NotEmpty().WithMessage("Transfer date is required");

        RuleFor(x => x.FromSiteID)
            .GreaterThan(0).WithMessage("From site ID is required");

        RuleFor(x => x.ToSiteID)
            .GreaterThan(0).WithMessage("To site ID is required");

        RuleFor(x => x.MaterialID)
            .GreaterThan(0).WithMessage("Material ID is required");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("Quantity must be greater than 0");

        RuleFor(x => x)
            .Must(x => x.FromSiteID != x.ToSiteID)
            .WithMessage("From site and To site cannot be the same");
    }
}

/// <summary>
/// Validator for UpdateMaterialTransferDto
/// </summary>
public class UpdateMaterialTransferDtoValidator : AbstractValidator<UpdateMaterialTransferDto>
{
    public UpdateMaterialTransferDtoValidator()
    {
        RuleFor(x => x.TransferNumber)
            .NotEmpty().WithMessage("Transfer number is required")
            .MaximumLength(50).WithMessage("Transfer number must not exceed 50 characters");

        RuleFor(x => x.TransferDate)
            .NotEmpty().WithMessage("Transfer date is required");

        RuleFor(x => x.FromSiteID)
            .GreaterThan(0).WithMessage("From site ID is required");

        RuleFor(x => x.ToSiteID)
            .GreaterThan(0).WithMessage("To site ID is required");

        RuleFor(x => x.MaterialID)
            .GreaterThan(0).WithMessage("Material ID is required");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("Quantity must be greater than 0");

        RuleFor(x => x)
            .Must(x => x.FromSiteID != x.ToSiteID)
            .WithMessage("From site and To site cannot be the same");
    }
}
