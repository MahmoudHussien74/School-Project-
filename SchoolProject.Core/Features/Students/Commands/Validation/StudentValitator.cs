using FluentValidation;
using SchoolProject.Core.Features.Students.Commands.Query;
namespace SchoolProject.Core.Features.Students.Commands.Validation
{
    public class StudentValitator:AbstractValidator<AddStudentCommand>
    {
        public StudentValitator()
        {
            RuleFor(x => x.Name)
                .NotEmpty();
        }
    }
}
