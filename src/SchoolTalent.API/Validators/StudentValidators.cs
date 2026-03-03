using FluentValidation;
using SchoolTalent.API.DTOs;

namespace SchoolTalent.API.Validators;

public sealed class StudentCreateRequestValidator : AbstractValidator<StudentCreateRequest>
{
    public StudentCreateRequestValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.Bio).MaximumLength(2000);
        RuleFor(x => x.School).MaximumLength(200);
        RuleFor(x => x.GradeYear).MaximumLength(50);
        RuleFor(x => x.PhoneNumber).MaximumLength(30);
    }
}

public sealed class StudentUpdateRequestValidator : AbstractValidator<StudentUpdateRequest>
{
    public StudentUpdateRequestValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Bio).MaximumLength(2000);
        RuleFor(x => x.School).MaximumLength(200);
        RuleFor(x => x.GradeYear).MaximumLength(50);
        RuleFor(x => x.PhoneNumber).MaximumLength(30);
        RuleFor(x => x.ProfilePhoto).MaximumLength(500).When(x => !string.IsNullOrWhiteSpace(x.ProfilePhoto));
    }
}

