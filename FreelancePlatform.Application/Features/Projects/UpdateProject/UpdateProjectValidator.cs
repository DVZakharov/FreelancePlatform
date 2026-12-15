using FreelancePlatform.Application.Common;
using FluentValidation;
using FreelancePlatform.Application.Common.Validators;
using FreelancePlatform.Domain.Enums;

namespace FreelancePlatform.Application.Features.Projects.UpdateProject;

public class UpdateProjectValidator : AbstractValidator<UpdateProjectRequest>
{
    public UpdateProjectValidator()
    {
        RuleFor(x => x.CategoryId).MustBeValidGuid();
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage(ProjectTextResponses.TitleRequired)
            .MaximumLength(200).WithMessage(ProjectTextResponses.InvalidTitleMaxLenght);

        RuleFor(x => x.Description)
            .MaximumLength(5000).WithMessage(ProjectTextResponses.InvalidDescriptionMaxLenght);
        
        RuleFor(x => x.BudgetType).MustBeValidEnum<UpdateProjectRequest, BudgetType>();
        
        RuleFor(x => x.BudgetMin)
            .GreaterThanOrEqualTo(0).WithMessage(ProjectTextResponses.InvalidBudgetMin)
            .LessThanOrEqualTo(ValidationLimits.MaxMoney);

        RuleFor(x => x.BudgetMax)
            .GreaterThanOrEqualTo(x => x.BudgetMin)
            .WithMessage(ProjectTextResponses.InvalidBudgetMax)
            .LessThanOrEqualTo(ValidationLimits.MaxMoney);
        
        RuleFor(x => x.SkillIds).NotNull().WithMessage(ProjectTextResponses.SkillIdsRequired);
        RuleForEach(x => x.SkillIds).MustBeValidGuid();
    }
}