using FluentValidation;
using SchoolTalent.API.DTOs;

namespace SchoolTalent.API.Validators;

public sealed class PortfolioCreateRequestValidator : AbstractValidator<PortfolioCreateRequest>
{
    public PortfolioCreateRequestValidator()
    {
        RuleFor(x => x.StudentId).GreaterThan(0);
        RuleFor(x => x.MediaUrl).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Caption).MaximumLength(500);
        RuleFor(x => x.DisplayOrder).GreaterThanOrEqualTo(0);
    }
}

public sealed class PortfolioUpdateRequestValidator : AbstractValidator<PortfolioUpdateRequest>
{
    public PortfolioUpdateRequestValidator()
    {
        Include(new PortfolioCreateRequestValidator());
    }
}

