using FluentValidation;
using Shipments.Application.Shipments.Dtos;

namespace Shipments.Application.Shipments.Validators;

public class AddressDtoValidator : AbstractValidator<AddressDto>
{
    public AddressDtoValidator()
    {
        RuleFor(x => x.City).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Street).NotEmpty().MaximumLength(200);
        RuleFor(x => x.BuildingNumber).NotEmpty().MaximumLength(20);
        RuleFor(x => x.ApartmentNumber).MaximumLength(20);

        RuleFor(x => x.PostalCode)
            .NotEmpty()
            .Matches(@"\A[0-9]{2}-[0-9]{3}\z");
    }
}