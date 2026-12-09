namespace Shipments.Domain.Shipments.ValueObjects;

public sealed record ShipmentContact
{
    private const int PhoneNumberLength = 9;
    
    public string FirstName { get; }
    public string LastName { get;}
    public string PhoneNumber { get;}
    public Address Address { get;}

    public ShipmentContact(string firstName, string lastName, string phoneNumber, Address address)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(firstName);
        ArgumentException.ThrowIfNullOrWhiteSpace(lastName);
        ArgumentException.ThrowIfNullOrWhiteSpace(phoneNumber);
        ArgumentNullException.ThrowIfNull(address);
        
        
        
        ValidatePhoneNumber(phoneNumber);
        
        FirstName = firstName;
        LastName = lastName;
        PhoneNumber = phoneNumber;
        Address = address;
    }

    private ShipmentContact()
    {
        
    }

    private static void ValidatePhoneNumber(string phoneNumber)
    {
        if (phoneNumber.Length != PhoneNumberLength || !phoneNumber.All(char.IsAsciiDigit))
        {
            throw new ArgumentException(
                "Phone number must contain exactly 9 digits.",
                nameof(phoneNumber));
        }
    }
}