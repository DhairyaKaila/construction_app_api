using ConstructionManagement.Application.DTOs;
using FluentValidation;

namespace ConstructionManagement.Application.Validators;

/// <summary>
/// Validator for CreateMaterialReceiptDto
/// </summary>
public class CreateMaterialReceiptDtoValidator : AbstractValidator<CreateMaterialReceiptDto>
{
    public CreateMaterialReceiptDtoValidator()
    {
        RuleFor(x => x.ReceiptNumber)
            .NotEmpty().WithMessage("Receipt number is required")
            .MaximumLength(50).WithMessage("Receipt number must not exceed 50 characters");

        RuleFor(x => x.ReceiptDate)
            .NotEmpty().WithMessage("Receipt date is required");

        RuleFor(x => x.SiteID)
            .GreaterThan(0).WithMessage("Site ID is required");

        RuleFor(x => x.VendorID)
            .GreaterThan(0).WithMessage("Vendor ID is required");

        RuleFor(x => x.MaterialID)
            .GreaterThan(0).WithMessage("Material ID is required");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("Quantity must be greater than 0");

        RuleFor(x => x.Rate)
            .GreaterThan(0).WithMessage("Rate must be greater than 0");

        RuleFor(x => x.InvoiceNumber)
            .MaximumLength(50).WithMessage("Invoice number must not exceed 50 characters");

        RuleFor(x => x.ChallanNumber)
            .MaximumLength(50).WithMessage("Challan number must not exceed 50 characters");

        RuleFor(x => x.VehicleNumber)
            .MaximumLength(20).WithMessage("Vehicle number must not exceed 20 characters");
    }
}

/// <summary>
/// Validator for UpdateMaterialReceiptDto
/// </summary>
public class UpdateMaterialReceiptDtoValidator : AbstractValidator<UpdateMaterialReceiptDto>
{
    public UpdateMaterialReceiptDtoValidator()
    {
        RuleFor(x => x.ReceiptDate)
            .NotEmpty().WithMessage("Receipt date is required");

        RuleFor(x => x.SiteID)
            .GreaterThan(0).WithMessage("Site ID is required");

        RuleFor(x => x.VendorID)
            .GreaterThan(0).WithMessage("Vendor ID is required");

        RuleFor(x => x.MaterialID)
            .GreaterThan(0).WithMessage("Material ID is required");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("Quantity must be greater than 0");

        RuleFor(x => x.Rate)
            .GreaterThan(0).WithMessage("Rate must be greater than 0");

        RuleFor(x => x.InvoiceNumber)
            .MaximumLength(50).WithMessage("Invoice number must not exceed 50 characters");

        RuleFor(x => x.ChallanNumber)
            .MaximumLength(50).WithMessage("Challan number must not exceed 50 characters");

        RuleFor(x => x.VehicleNumber)
            .MaximumLength(20).WithMessage("Vehicle number must not exceed 20 characters");
    }
}
