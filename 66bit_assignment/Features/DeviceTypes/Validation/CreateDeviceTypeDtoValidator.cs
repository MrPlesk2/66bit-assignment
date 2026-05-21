using Features.DeviceTypes.DTOs;
using FluentValidation;

namespace Features.DeviceTypes.Validation
{
    public class CreateDeviceTypeDtoValidator : AbstractValidator<CreateDeviceTypeDto>
    {
        public CreateDeviceTypeDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.Description)
                .MaximumLength(500);
        }
    }
}
