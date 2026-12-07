using System.Text.RegularExpressions;

namespace Shipments.Domain.Shipments.ValueObjects;

public sealed record Address
{
    public string Street { get; }
    public string BuildingNumber { get; }
    public string? ApartmentNumber { get; }
    public string City { get; }
    public string PostalCode { get; }

    public Address(string street, string buildingNumber, string? apartmentNumber,string city, string postalCode)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(street);
        ArgumentException.ThrowIfNullOrWhiteSpace(city);
        ArgumentException.ThrowIfNullOrWhiteSpace(postalCode);
        ArgumentException.ThrowIfNullOrWhiteSpace(buildingNumber);
        
        
        ValidatePostalCode(postalCode);
        Street = street;
        BuildingNumber = buildingNumber;
        City = city;
        PostalCode = postalCode;
        ApartmentNumber = apartmentNumber;
    }


    private static void ValidatePostalCode(string postalCode)
    {
        if (!Regex.IsMatch(postalCode, @"\A[0-9]{2}-[0-9]{3}\z"))
        {
            throw new ArgumentException("Invalid postal code format.");
        }
    }
}