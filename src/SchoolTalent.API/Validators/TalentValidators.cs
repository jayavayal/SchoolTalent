using FluentValidation;
using SchoolTalent.API.DTOs;

namespace SchoolTalent.API.Validators;

public sealed class TalentCreateRequestValidator : AbstractValidator<TalentCreateRequest>
{
    public TalentCreateRequestValidator()
    {
        RuleFor(x => x.StudentId).GreaterThan(0);
        RuleFor(x => x.TalentName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Description).MaximumLength(2000);
        RuleFor(x => x.ProficiencyLevel).InclusiveBetween((byte)1, (byte)10).When(x => x.ProficiencyLevel.HasValue);
        RuleFor(x => x.YearsOfExperience).GreaterThanOrEqualTo(0).When(x => x.YearsOfExperience.HasValue);
    }
}

public sealed class TalentUpdateRequestValidator : AbstractValidator<TalentUpdateRequest>
{
    public TalentUpdateRequestValidator()
    {
        Include(new TalentCreateRequestValidator());
    }
}

