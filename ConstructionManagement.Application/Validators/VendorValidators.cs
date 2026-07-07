using ConstructionManagement.Application.DTOs;
using FluentValidation;

namespace ConstructionManagement.Application.Validators;

/// <summary>
/// Validator for CreateVendorDto
/// </summary>
public class CreateVendorDtoValidator : AbstractValidator<CreateVendorDto>
{
    public CreateVendorDtoValidator()
    {
        RuleFor(x => x.VendorName)
            .NotEmpty().WithMessage("Vendor name is required")
            .MaximumLength(200).WithMessage("Vendor name must not exceed 200 characters");

        RuleFor(x => x.VendorCode)
            .NotEmpty().WithMessage("Vendor code is required")
            .MaximumLength(50).WithMessage("Vendor code must not exceed 50 characters");

        RuleFor(x => x.Pincode)
            .Matches(@"^[0-9]{6}$").When(x => !string.IsNullOrEmpty(x.Pincode))
            .WithMessage("Pincode must be 6 digits");

        RuleFor(x => x.ContactNumber)
            .MaximumLength(20).WithMessage("Contact number must not exceed 20 characters");

        RuleFor(x => x.Email)
            .EmailAddress().When(x => !string.IsNullOrEmpty(x.Email))
            .WithMessage("Invalid email format");
    }
}

/// <summary>
/// Validator for UpdateVendorDto
/// </summary>
public class UpdateVendorDtoValidator : AbstractValidator<UpdateVendorDto>
{
    public UpdateVendorDtoValidator()
    {
        RuleFor(x => x.VendorName)
            .NotEmpty().WithMessage("Vendor name is required")
            .MaximumLength(200).WithMessage("Vendor name must not exceed 200 characters");

        RuleFor(x => x.VendorCode)
            .NotEmpty().WithMessage("Vendor code is required")
            .MaximumLength(50).WithMessage("Vendor code must not exceed 50 characters");

        RuleFor(x => x.Pincode)
            .Matches(@"^[0-9]{6}$").When(x => !string.IsNullOrEmpty(x.Pincode))
            .WithMessage("Pincode must be 6 digits");

        RuleFor(x => x.ContactNumber)
            .MaximumLength(20).WithMessage("Contact number must not exceed 20 characters");

        RuleFor(x => x.Email)
            .EmailAddress().When(x => !string.IsNullOrEmpty(x.Email))
            .WithMessage("Invalid email format");
    }
}
