using FluentValidation;
using LeaveManagement.API.DTOs;
using LeaveManagement.API.Helpers;

namespace LeaveManagement.API.Validators;

public class CreateUserDtoValidator
    : AbstractValidator<CreateUserDto>
{
    public CreateUserDtoValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty()
            .MaximumLength(50);

        RuleFor(x => x.LastName)
            .NotEmpty()
            .MaximumLength(50);

        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress();

        RuleFor(x => x.Password)
            .NotEmpty()
            .Must(PasswordPolicy.IsValid)
            .WithMessage(PasswordPolicy.ErrorMessage);

        RuleFor(x => x.RoleId)
            .GreaterThan(0);

        RuleFor(x => x.DepartmentId)
            .GreaterThan(0);
    }
}
