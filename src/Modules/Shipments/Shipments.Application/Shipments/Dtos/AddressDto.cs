namespace Shipments.Application.Shipments.Dtos;

public sealed record AddressDto(
    string Street,
    string BuildingNumber,
    string? ApartmentNumber,
    string City,
    string PostalCode);