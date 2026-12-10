using FluentValidation;
using Shipments.Domain.Shipments.Enums;

namespace Shipments.Application.Shipments.Queries.GetShipments;

public class GetShipmentsQueryValidator :  AbstractValidator<GetShipmentsQuery>
{
    public GetShipmentsQueryValidator()
    {
        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100);

        RuleFor(x => x.PageNumber)
            .GreaterThanOrEqualTo(1);

        RuleFor(x => x.Status)
            .IsInEnum()
            .When(x => x.Status.HasValue);

        RuleFor(x => x.DeliveryType)
            .IsInEnum()
            .When(x => x.DeliveryType.HasValue);

        RuleFor(x => x.SortBy)
            .IsInEnum();

        RuleFor(x => x.SortDirection)
            .IsInEnum();

        RuleFor(x => x.TrackingNumber)
            .Matches(@"\ADH[0-9]{12}\z")
            .When(x => x.TrackingNumber is not null);

        RuleFor(x => x)
            .Must(x => ((long)x.PageNumber - 1) * x.PageSize <= int.MaxValue)
            .WithMessage("Pagination offset is too large.");
    }
}