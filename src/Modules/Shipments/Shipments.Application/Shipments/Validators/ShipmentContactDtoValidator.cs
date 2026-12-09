using FluentValidation;
using Shipments.Application.Shipments.Dtos;

namespace Shipments.Application.Shipments.Validators;

public class ShipmentContactDtoValidator : AbstractValidator<ShipmentContactDto>
{
    public ShipmentContactDtoValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);

        RuleFor(x => x.PhoneNumber)
            .NotEmpty()
            .Matches(@"\A[0-9]{9}\z");

        RuleFor(x => x.Address)
            .NotNull()
            .SetValidator(new AddressDtoValidator());
    }
}