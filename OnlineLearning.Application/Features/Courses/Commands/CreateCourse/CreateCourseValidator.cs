using FluentValidation;

namespace OnlineLearning.Application.Features.Courses.Commands.CreateCourse;

// Validator = قوانین اعتبارسنجی برای CreateCourseCommand
// FluentValidation خوانایی بالایی دارد: "RuleFor(x => x.Title).NotEmpty()"
public class CreateCourseValidator : AbstractValidator<CreateCourseCommand>
{
    public CreateCourseValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("عنوان دوره الزامی است.")
            .MaximumLength(200).WithMessage("عنوان دوره نباید بیشتر از ۲۰۰ کاراکتر باشد.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("توضیحات دوره الزامی است.");

        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0).WithMessage("قیمت نمی‌تواند منفی باشد.");

        RuleFor(x => x.Level)
            .NotEmpty().WithMessage("سطح دوره الزامی است.")
            .Must(l => new[] { "Beginner", "Intermediate", "Advanced" }.Contains(l))
            .WithMessage("سطح دوره باید Beginner، Intermediate یا Advanced باشد.");

        RuleFor(x => x.InstructorId)
            .GreaterThan(0).WithMessage("مدرس الزامی است.");
    }
}
