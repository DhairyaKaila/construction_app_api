using ConstructionManagement.Application.DTOs;
using FluentValidation;

namespace ConstructionManagement.Application.Validators;

/// <summary>
/// Validator for CreateVendorPaymentDto
/// </summary>
public class CreateVendorPaymentDtoValidator : AbstractValidator<CreateVendorPaymentDto>
{
    public CreateVendorPaymentDtoValidator()
    {
        RuleFor(x => x.PaymentNumber)
            .NotEmpty().WithMessage("Payment number is required")
            .MaximumLength(50).WithMessage("Payment number must not exceed 50 characters");

        RuleFor(x => x.PaymentDate)
            .NotEmpty().WithMessage("Payment date is required");

        RuleFor(x => x.VendorID)
            .GreaterThan(0).WithMessage("Vendor ID is required");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("Amount must be greater than 0");

        RuleFor(x => x.PaymentMode)
            .NotEmpty().WithMessage("Payment mode is required")
            .IsInEnum()
            .WithMessage("Payment mode must be Cash, Cheque, NEFT, RTGS, or UPI");

        RuleFor(x => x.ReferenceNumber)
            .MaximumLength(50).WithMessage("Reference number must not exceed 50 characters");

        RuleFor(x => x.BankName)
            .MaximumLength(100).WithMessage("Bank name must not exceed 100 characters");

        RuleFor(x => x.BranchName)
            .MaximumLength(100).WithMessage("Branch name must not exceed 100 characters");

        RuleFor(x => x.AccountNumber)
            .MaximumLength(20).WithMessage("Account number must not exceed 20 characters");
    }
}

/// <summary>
/// Validator for UpdateVendorPaymentDto
/// </summary>
public class UpdateVendorPaymentDtoValidator : AbstractValidator<UpdateVendorPaymentDto>
{
    public UpdateVendorPaymentDtoValidator()
    {
        RuleFor(x => x.PaymentNumber)
            .NotEmpty().WithMessage("Payment number is required")
            .MaximumLength(50).WithMessage("Payment number must not exceed 50 characters");

        RuleFor(x => x.PaymentDate)
            .NotEmpty().WithMessage("Payment date is required");

        RuleFor(x => x.VendorID)
            .GreaterThan(0).WithMessage("Vendor ID is required");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("Amount must be greater than 0");

        RuleFor(x => x.PaymentMode)
            .NotEmpty().WithMessage("Payment mode is required")
            .IsInEnum()
            .WithMessage("Payment mode must be Cash, Cheque, NEFT, RTGS, or UPI");

        RuleFor(x => x.ReferenceNumber)
            .MaximumLength(50).WithMessage("Reference number must not exceed 50 characters");

        RuleFor(x => x.BankName)
            .MaximumLength(100).WithMessage("Bank name must not exceed 100 characters");

        RuleFor(x => x.BranchName)
            .MaximumLength(100).WithMessage("Branch name must not exceed 100 characters");

        RuleFor(x => x.AccountNumber)
            .MaximumLength(20).WithMessage("Account number must not exceed 20 characters");
    }
}
