using FluentValidation;
using QSHC_EOffice.Application.DTOs;
using QSHC_EOffice.Application.Interfaces;

namespace QSHC_EOffice.Application.Validators;

/// <summary>
/// Validator สำหรับสร้าง ReferenceValue
/// </summary>
public class CreateReferenceValueValidator : AbstractValidator<CreateReferenceValueDto>
{
    private readonly IReferenceValueService _service;

    public CreateReferenceValueValidator(IReferenceValueService service)
    {
        _service = service;

        RuleFor(x => x.Category)
            .NotEmpty().WithMessage("Category is required.")
            .MaximumLength(100).WithMessage("Category must not exceed 100 characters.")
            .Matches("^[A-Z_]+$").WithMessage("Category must be uppercase letters and underscores only.");

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Code is required.")
            .MaximumLength(50).WithMessage("Code must not exceed 50 characters.")
            .Matches("^[A-Z0-9_]+$").WithMessage("Code must be uppercase letters, numbers and underscores only.");

        RuleFor(x => x.NameTH)
            .NotEmpty().WithMessage("NameTH is required.")
            .MaximumLength(200).WithMessage("NameTH must not exceed 200 characters.");

        RuleFor(x => x.NameEN)
            .MaximumLength(200).WithMessage("NameEN must not exceed 200 characters.")
            .When(x => !string.IsNullOrEmpty(x.NameEN));

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Description must not exceed 500 characters.")
            .When(x => !string.IsNullOrEmpty(x.Description));

        RuleFor(x => x.ParentCategory)
            .MaximumLength(100).WithMessage("ParentCategory must not exceed 100 characters.")
            .When(x => !string.IsNullOrEmpty(x.ParentCategory));

        RuleFor(x => x.Metadata)
            .MaximumLength(2000).WithMessage("Metadata must not exceed 2000 characters.")
            .When(x => !string.IsNullOrEmpty(x.Metadata));

        RuleFor(x => x)
            .MustAsync(async (dto, cancellation) =>
                !await _service.IsDuplicateAsync(dto.Category, dto.Code, null, cancellation))
            .WithMessage("Category and Code combination already exists.");
    }
}

/// <summary>
/// Validator สำหรับแก้ไข ReferenceValue
/// </summary>
public class UpdateReferenceValueValidator : AbstractValidator<UpdateReferenceValueDto>
{
    private readonly IReferenceValueService _service;

    public UpdateReferenceValueValidator(IReferenceValueService service)
    {
        _service = service;

        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Invalid Id.");

        RuleFor(x => x.Category)
            .NotEmpty().WithMessage("Category is required.")
            .MaximumLength(100).WithMessage("Category must not exceed 100 characters.")
            .Matches("^[A-Z_]+$").WithMessage("Category must be uppercase letters and underscores only.");

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Code is required.")
            .MaximumLength(50).WithMessage("Code must not exceed 50 characters.")
            .Matches("^[A-Z0-9_]+$").WithMessage("Code must be uppercase letters, numbers and underscores only.");

        RuleFor(x => x.NameTH)
            .NotEmpty().WithMessage("NameTH is required.")
            .MaximumLength(200).WithMessage("NameTH must not exceed 200 characters.");

        RuleFor(x => x.NameEN)
            .MaximumLength(200).WithMessage("NameEN must not exceed 200 characters.")
            .When(x => !string.IsNullOrEmpty(x.NameEN));

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Description must not exceed 500 characters.")
            .When(x => !string.IsNullOrEmpty(x.Description));

        RuleFor(x => x.ParentCategory)
            .MaximumLength(100).WithMessage("ParentCategory must not exceed 100 characters.")
            .When(x => !string.IsNullOrEmpty(x.ParentCategory));

        RuleFor(x => x.Metadata)
            .MaximumLength(2000).WithMessage("Metadata must not exceed 2000 characters.")
            .When(x => !string.IsNullOrEmpty(x.Metadata));

        RuleFor(x => x)
            .MustAsync(async (dto, cancellation) =>
                !await _service.IsDuplicateAsync(dto.Category, dto.Code, dto.Id, cancellation))
            .WithMessage("Category and Code combination already exists.");
    }
}
