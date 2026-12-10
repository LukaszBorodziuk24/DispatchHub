using Microsoft.EntityFrameworkCore;
using Shipments.Application.Shipments.Abstractions;
using Shipments.Application.Shipments.Dtos;
using Shipments.Application.Shipments.Queries.GetShipmentById;
using Shipments.Application.Shipments.Queries.GetShipments;
using Shipments.Domain.Shipments.ValueObjects;
using Shipments.Infrastructure.Persistence;

namespace Shipments.Infrastructure.Repositories;

public class ShipmentReadRepository(ShipmentsDbContext context) : IShipmentReadRepository
{
    public Task<GetShipmentByIdResult?> GetByIdAsync(GetShipmentByIdQuery query, CancellationToken cancellationToken)
        => context.Shipments
            .AsNoTracking()
            .Where(x => x.Id == query.Id)
            .Select(x => new GetShipmentByIdResult(
                x.Id,
                new ShipmentContactDto(
                    x.Sender.FirstName,
                    x.Sender.LastName,
                    x.Sender.PhoneNumber,
                    new AddressDto(
                        x.Sender.Address.Street,
                        x.Sender.Address.BuildingNumber,
                        x.Sender.Address.ApartmentNumber,
                        x.Sender.Address.City,
                        x.Sender.Address.PostalCode)),
                new ShipmentContactDto(
                    x.Recipient.FirstName,
                    x.Recipient.LastName,
                    x.Recipient.PhoneNumber,
                    new AddressDto(
                        x.Recipient.Address.Street,
                        x.Recipient.Address.BuildingNumber,
                        x.Recipient.Address.ApartmentNumber,
                        x.Recipient.Address.City,
                        x.Recipient.Address.PostalCode)),
                x.Weight.Kilograms,
                x.Dimensions.Length,
                x.Dimensions.Width,
                x.Dimensions.Height,
                x.DeliveryType,
                x.Status,
                x.TrackingNumber.Value,
                x.Price.Amount,
                x.Price.Currency))
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<GetShipmentsQueryResult> GetAllAsync(
        GetShipmentsQuery query,
        CancellationToken cancellationToken)
    {
        var shipments = context.Shipments.AsNoTracking();

        if (query.Status.HasValue)
            shipments = shipments.Where(x => x.Status == query.Status.Value);

        if (query.DeliveryType.HasValue)
            shipments = shipments.Where(x => x.DeliveryType == query.DeliveryType.Value);

        if (query.TrackingNumber is not null)
        {
            var trackingNumber = new TrackingNumber(query.TrackingNumber);

            shipments = shipments.Where(x => x.TrackingNumber == trackingNumber);
        }

        var totalCount = await shipments.CountAsync(cancellationToken);

        var sortedShipments = (query.SortBy, query.SortDirection) switch
        {
            (ShipmentSortBy.Price, SortDirection.Ascending)
                => shipments.OrderBy(x => x.Price),

            (ShipmentSortBy.Price, SortDirection.Descending)
                => shipments.OrderByDescending(x => x.Price),

            (ShipmentSortBy.Weight, SortDirection.Ascending)
                => shipments.OrderBy(x => x.Weight),

            (ShipmentSortBy.Weight, SortDirection.Descending)
                => shipments.OrderByDescending(x => x.Weight),

            (ShipmentSortBy.Id, SortDirection.Descending)
                => shipments.OrderByDescending(x => x.Id),

            _ => shipments.OrderBy(x => x.Id)
        };

        var items = await sortedShipments
            .ThenBy(x => x.Id)
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(x => new ShipmentSummaryDto(
                x.Id,
                x.TrackingNumber.Value,
                x.Status,
                x.DeliveryType,
                x.Weight.Kilograms,
                x.Price.Amount,
                x.Price.Currency))
            .ToListAsync(cancellationToken);

        return new GetShipmentsQueryResult(
            items,
            totalCount,
            query.PageNumber,
            query.PageSize);
    }
}