using Shipments.Application.Shipments.Dtos;
using Shipments.Domain.Shipments.ValueObjects;

namespace Shipments.Application.Shipments.Mappings;

public static class ShipmentContactMapper
{
    public static ShipmentContact Map(ShipmentContactDto dto)
    {
        var dtoAddress = dto.Address;
        var address = new Address(dtoAddress.Street, dtoAddress.BuildingNumber
            ,dtoAddress.ApartmentNumber, dtoAddress.City,  dtoAddress.PostalCode);
        return new ShipmentContact(dto.FirstName, dto.LastName, dto.PhoneNumber, address);
    }
}