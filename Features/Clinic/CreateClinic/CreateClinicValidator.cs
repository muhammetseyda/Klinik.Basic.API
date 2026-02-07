using FluentValidation;

namespace Klinik.Basic.API.Features.Clinic.CreateClinic
{
    public class CreateClinicValidator : AbstractValidator<CreateClinicCommand>
    {
        public CreateClinicValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("UserId is required.");
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(100).WithMessage("Name cannot exceed 100 characters.");
            RuleFor(x => x.Description)
                .MaximumLength(500).WithMessage("Description cannot exceed 500 characters.");
            RuleFor(x => x.FullAddress)
                .MaximumLength(200).WithMessage("FullAddress cannot exceed 200 characters.");
            RuleFor(x => x.City)
                .NotEmpty().WithMessage("City is required.")
                .MaximumLength(50).WithMessage("City cannot exceed 50 characters.");
            RuleFor(x => x.Town)
                .NotEmpty().WithMessage("Town is required.")
                .MaximumLength(50).WithMessage("Town cannot exceed 50 characters.");
            RuleFor(x => x.PhoneNumber)
                .MaximumLength(20).WithMessage("PhoneNumber cannot exceed 20 characters.");
            RuleFor(x => x.Email)
                .EmailAddress().WithMessage("Invalid email format.")
                .MaximumLength(100).WithMessage("Email cannot exceed 100 characters.");
        }
    }
}
