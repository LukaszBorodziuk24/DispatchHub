using FluentValidation;
using Shipments.Application.Shipments.Validators;

namespace Shipments.Application.Shipments.Commands.CreateShipment;

public class CreateShipmentCommandValidator : AbstractValidator<CreateShipmentCommand>
{
    public CreateShipmentCommandValidator()
    {
        RuleFor(x => x.Weight)
            .InclusiveBetween(0.1m, 30m);

        RuleFor(x => x.Length)
            .InclusiveBetween(1m, 120m);

        RuleFor(x => x.Width)
            .InclusiveBetween(1m, 120m);

        RuleFor(x => x.Height)
            .InclusiveBetween(1m, 120m);

        RuleFor(x => x.DeliveryType)
            .IsInEnum();

        RuleFor(x => x.Sender)
            .NotNull()
            .SetValidator(new ShipmentContactDtoValidator());

        RuleFor(x => x.Recipient)
            .NotNull()
            .SetValidator(new ShipmentContactDtoValidator());
    }
}