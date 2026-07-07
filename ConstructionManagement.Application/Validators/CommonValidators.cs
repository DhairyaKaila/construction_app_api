using ConstructionManagement.Application.DTOs;
using FluentValidation;

namespace ConstructionManagement.Application.Validators;

/// <summary>
/// Validator for CreateConstructionSiteDto
/// </summary>
public class CreateConstructionSiteDtoValidator : AbstractValidator<CreateConstructionSiteDto>
{
    public CreateConstructionSiteDtoValidator()
    {
        RuleFor(x => x.SiteName)
            .NotEmpty().WithMessage("Site name is required")
            .MaximumLength(200).WithMessage("Site name must not exceed 200 characters");

        RuleFor(x => x.SiteCode)
            .NotEmpty().WithMessage("Site code is required")
            .MaximumLength(50).WithMessage("Site code must not exceed 50 characters");

        RuleFor(x => x.Pincode)
            .Matches(@"^[0-9]{6}$").When(x => !string.IsNullOrEmpty(x.Pincode))
            .WithMessage("Pincode must be 6 digits");

        RuleFor(x => x.ContactNumber)
            .MaximumLength(20).WithMessage("Contact number must not exceed 20 characters");
    }
}

/// <summary>
/// Validator for UpdateConstructionSiteDto
/// </summary>
public class UpdateConstructionSiteDtoValidator : AbstractValidator<UpdateConstructionSiteDto>
{
    public UpdateConstructionSiteDtoValidator()
    {
        RuleFor(x => x.SiteName)
            .NotEmpty().WithMessage("Site name is required")
            .MaximumLength(200).WithMessage("Site name must not exceed 200 characters");

        RuleFor(x => x.SiteCode)
            .NotEmpty().WithMessage("Site code is required")
            .MaximumLength(50).WithMessage("Site code must not exceed 50 characters");

        RuleFor(x => x.Pincode)
            .Matches(@"^[0-9]{6}$").When(x => !string.IsNullOrEmpty(x.Pincode))
            .WithMessage("Pincode must be 6 digits");

        RuleFor(x => x.ContactNumber)
            .MaximumLength(20).WithMessage("Contact number must not exceed 20 characters");
    }
}

/// <summary>
/// Validator for CreateUnitDto
/// </summary>
public class CreateUnitDtoValidator : AbstractValidator<CreateUnitDto>
{
    public CreateUnitDtoValidator()
    {
        RuleFor(x => x.UnitName)
            .NotEmpty().WithMessage("Unit name is required")
            .MaximumLength(50).WithMessage("Unit name must not exceed 50 characters");

        RuleFor(x => x.UnitSymbol)
            .NotEmpty().WithMessage("Unit symbol is required")
            .MaximumLength(10).WithMessage("Unit symbol must not exceed 10 characters");

        RuleFor(x => x.Description)
            .MaximumLength(200).When(x => !string.IsNullOrEmpty(x.Description))
            .WithMessage("Description must not exceed 200 characters");
    }
}

/// <summary>
/// Validator for UpdateUnitDto
/// </summary>
public class UpdateUnitDtoValidator : AbstractValidator<UpdateUnitDto>
{
    public UpdateUnitDtoValidator()
    {
        RuleFor(x => x.UnitName)
            .NotEmpty().WithMessage("Unit name is required")
            .MaximumLength(50).WithMessage("Unit name must not exceed 50 characters");

        RuleFor(x => x.UnitSymbol)
            .NotEmpty().WithMessage("Unit symbol is required")
            .MaximumLength(10).WithMessage("Unit symbol must not exceed 10 characters");

        RuleFor(x => x.Description)
            .MaximumLength(200).When(x => !string.IsNullOrEmpty(x.Description))
            .WithMessage("Description must not exceed 200 characters");
    }
}

/// <summary>
/// Validator for CreateWorkTypeRequest
/// </summary>
public class CreateWorkTypeRequestValidator : AbstractValidator<CreateWorkTypeRequest>
{
    public CreateWorkTypeRequestValidator()
    {
        RuleFor(x => x.WorkTypeName)
            .NotEmpty().WithMessage("Work type name is required")
            .Must(x => !string.IsNullOrWhiteSpace(x)).WithMessage("Work type name is required")
            .MaximumLength(200).WithMessage("Work type name must not exceed 200 characters");

        RuleFor(x => x.WorkTypeCode)
            .NotEmpty().WithMessage("Work type code is required")
            .Must(x => !string.IsNullOrWhiteSpace(x)).WithMessage("Work type code is required")
            .MaximumLength(50).WithMessage("Work type code must not exceed 50 characters");

        RuleFor(x => x.Description)
            .MaximumLength(500).When(x => !string.IsNullOrEmpty(x.Description))
            .WithMessage("Description must not exceed 500 characters");
    }
}

/// <summary>
/// Validator for UpdateWorkTypeDto
/// </summary>
public class UpdateWorkTypeDtoValidator : AbstractValidator<UpdateWorkTypeDto>
{
    public UpdateWorkTypeDtoValidator()
    {
        RuleFor(x => x.WorkTypeName)
            .NotEmpty().WithMessage("Work type name is required")
            .Must(x => !string.IsNullOrWhiteSpace(x)).WithMessage("Work type name is required")
            .MaximumLength(200).WithMessage("Work type name must not exceed 200 characters");

        RuleFor(x => x.WorkTypeCode)
            .NotEmpty().WithMessage("Work type code is required")
            .Must(x => !string.IsNullOrWhiteSpace(x)).WithMessage("Work type code is required")
            .MaximumLength(50).WithMessage("Work type code must not exceed 50 characters");

        RuleFor(x => x.Description)
            .MaximumLength(500).When(x => !string.IsNullOrEmpty(x.Description))
            .WithMessage("Description must not exceed 500 characters");
    }
}
