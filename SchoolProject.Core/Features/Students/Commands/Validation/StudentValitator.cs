using FluentValidation;
using SchoolProject.Core.Features.Students.Commands.Query;
namespace SchoolProject.Core.Features.Students.Commands.Validation
{
    public class StudentValitator : AbstractValidator<AddStudentCommand>
    {
        public StudentValitator()
        {
            ApplyValidationRule();
        }
        public void ApplyValidationRule()
        {
            RuleFor(x => x.Name)
              .NotEmpty()
              .WithMessage("Name Must not Be Empty")
              .MaximumLength(200);
        }
    }
}
