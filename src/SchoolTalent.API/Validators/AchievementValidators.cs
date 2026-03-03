using FluentValidation;
using SchoolTalent.API.DTOs;

namespace SchoolTalent.API.Validators;

public sealed class AchievementCreateRequestValidator : AbstractValidator<AchievementCreateRequest>
{
    public AchievementCreateRequestValidator()
    {
        RuleFor(x => x.StudentId).GreaterThan(0);
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).MaximumLength(2000);
        RuleFor(x => x.IssuingOrganization).MaximumLength(200);
        RuleFor(x => x.CertificateUrl).MaximumLength(500);
    }
}

public sealed class AchievementUpdateRequestValidator : AbstractValidator<AchievementUpdateRequest>
{
    public AchievementUpdateRequestValidator()
    {
        Include(new AchievementCreateRequestValidator());
    }
}

