using Shipments.Application.Shipments.Commands.CreateShipment;
using Shipments.Application.Shipments.Dtos;
using Shipments.Domain.Shipments.Enums;

namespace Shipments.UnitTests.Commands.CreateShipment;

public class CreateShipmentCommandValidatorTests
{
    private readonly CreateShipmentCommandValidator _validator = new();

    private static CreateShipmentCommand CreateValidCommand()
    {
        var address = new AddressDto(
            "Lubelska", "15", null, "Lublin", "20-001");

        var contact = new ShipmentContactDto(
            "Jan", "Kowalski", "123456789", address);

        return new CreateShipmentCommand(
            contact, contact, 5m, 30m, 20m, 10m,
            DeliveryType.Standard);
    }

    [Fact]
    public void Validate_WithValidCommand_ShouldSucceed()
    {
        var result = _validator.Validate(CreateValidCommand());

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(0.09)]
    [InlineData(30.01)]
    public void Validate_WithInvalidWeight_ShouldFail(decimal weight)
    {
        var command = CreateValidCommand() with { Weight = weight };

        Assert.False(_validator.Validate(command).IsValid);
    }

    [Theory]
    [InlineData(0.1)]
    [InlineData(30)]
    public void Validate_WithBoundaryWeight_ShouldSucceed(decimal weight)
    {
        var command = CreateValidCommand() with { Weight = weight };

        Assert.True(_validator.Validate(command).IsValid);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(121)]
    public void Validate_WithInvalidDimensions_ShouldFail(decimal value)
    {
        var command = CreateValidCommand();

        Assert.False(_validator.Validate(
            command with { Length = value }).IsValid);

        Assert.False(_validator.Validate(
            command with { Width = value }).IsValid);

        Assert.False(_validator.Validate(
            command with { Height = value }).IsValid);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(120)]
    public void Validate_WithBoundaryDimensions_ShouldSucceed(decimal value)
    {
        var command = CreateValidCommand() with
        {
            Length = value,
            Width = value,
            Height = value
        };

        Assert.True(_validator.Validate(command).IsValid);
    }

    [Fact]
    public void Validate_WithInvalidDeliveryType_ShouldFail()
    {
        var command = CreateValidCommand() with
        {
            DeliveryType = (DeliveryType)999
        };

        Assert.False(_validator.Validate(command).IsValid);
    }

    [Fact]
    public void Validate_WithMissingSender_ShouldFail()
    {
        var command = CreateValidCommand() with { Sender = null! };

        Assert.False(_validator.Validate(command).IsValid);
    }

    [Fact]
    public void Validate_WithMissingRecipient_ShouldFail()
    {
        var command = CreateValidCommand() with { Recipient = null! };

        Assert.False(_validator.Validate(command).IsValid);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("12345678")]
    [InlineData("1234567890")]
    [InlineData("12345678A")]
    public void Validate_WithInvalidPhoneNumber_ShouldFail(string phone)
    {
        var command = CreateValidCommand();

        command = command with
        {
            Sender = command.Sender with { PhoneNumber = phone }
        };

        Assert.False(_validator.Validate(command).IsValid);
    }

    [Theory]
    [InlineData("")]
    [InlineData("20001")]
    [InlineData("2-0001")]
    [InlineData("AB-CDE")]
    [InlineData("20-001\n")]
    public void Validate_WithInvalidPostalCode_ShouldFail(string postalCode)
    {
        var command = CreateValidCommand();

        command = command with
        {
            Recipient = command.Recipient with
            {
                Address = command.Recipient.Address with
                {
                    PostalCode = postalCode
                }
            }
        };

        Assert.False(_validator.Validate(command).IsValid);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Validate_WithEmptyContactNames_ShouldFail(string name)
    {
        var command = CreateValidCommand();

        Assert.False(_validator.Validate(command with
        {
            Sender = command.Sender with { FirstName = name }
        }).IsValid);

        Assert.False(_validator.Validate(command with
        {
            Recipient = command.Recipient with { LastName = name }
        }).IsValid);
    }

    [Fact]
    public void Validate_WithMissingAddress_ShouldFail()
    {
        var command = CreateValidCommand();

        command = command with
        {
            Sender = command.Sender with { Address = null! }
        };

        Assert.False(_validator.Validate(command).IsValid);
    }

    [Fact]
    public void Validate_WithEmptyAddressFields_ShouldFail()
    {
        var command = CreateValidCommand();
        var address = command.Sender.Address;

        foreach (var invalidAddress in new[]
        {
            address with { Street = "" },
            address with { BuildingNumber = "" },
            address with { City = "" }
        })
        {
            var invalidCommand = command with
            {
                Sender = command.Sender with { Address = invalidAddress }
            };

            Assert.False(_validator.Validate(invalidCommand).IsValid);
        }
    }

    [Fact]
    public void Validate_WithNullApartmentNumber_ShouldSucceed()
    {
        var command = CreateValidCommand();

        Assert.Null(command.Sender.Address.ApartmentNumber);
        Assert.True(_validator.Validate(command).IsValid);
    }
}