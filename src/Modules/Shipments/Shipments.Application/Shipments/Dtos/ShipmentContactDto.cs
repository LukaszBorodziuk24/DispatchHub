namespace Shipments.Application.Shipments.Dtos;

public sealed record ShipmentContactDto(
    string FirstName,
    string LastName,
    string PhoneNumber,
    AddressDto Address);
