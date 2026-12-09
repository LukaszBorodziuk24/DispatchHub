using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shipments.Domain.Shipments;
using Shipments.Domain.Shipments.ValueObjects;

namespace Shipments.Infrastructure.Configuration;

public sealed class ShipmentConfiguration
    : IEntityTypeConfiguration<Shipment>
{
    public void Configure(EntityTypeBuilder<Shipment> builder)
    {
        builder.ToTable("Shipments");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.DeliveryType)
            .IsRequired();

        builder.Property(x => x.Status)
            .IsRequired();
        
        builder.Property(x => x.TrackingNumber)
            .HasConversion(
                trackingNumber => trackingNumber.Value,
                value => new TrackingNumber(value))
            .HasMaxLength(14)
            .IsUnicode(false)
            .IsRequired();

        builder.HasIndex(x => x.TrackingNumber)
            .IsUnique();

        builder.Property(x => x.Weight)
            .HasConversion(
                weight => weight.Kilograms,
                value => new Weight(value))
            .HasPrecision(10, 4)
            .IsRequired();

        builder.ComplexProperty(x => x.Dimensions, dimensions =>
        {
            dimensions.Property(x => x.Length)
                .HasColumnName("Length")
                .HasPrecision(10, 4);

            dimensions.Property(x => x.Width)
                .HasColumnName("Width")
                .HasPrecision(10, 4);

            dimensions.Property(x => x.Height)
                .HasColumnName("Height")
                .HasPrecision(10, 4);
        });

        builder.Property(x => x.Price)
            .HasConversion(
                price => price.Amount,
                value => new Money(value))
            .HasPrecision(10, 2)
            .IsRequired();

        builder.ComplexProperty(x => x.Sender, contact =>
        {
            ConfigureContact(contact, "Sender");
        });

        builder.ComplexProperty(x => x.Recipient, contact =>
        {
            ConfigureContact(contact, "Recipient");
        });
    }

    private static void ConfigureContact(
        ComplexPropertyBuilder<ShipmentContact> contact,
        string prefix)
    {
        contact.Property(x => x.FirstName)
            .HasColumnName($"{prefix}_FirstName")
            .HasMaxLength(100)
            .IsRequired();

        contact.Property(x => x.LastName)
            .HasColumnName($"{prefix}_LastName")
            .HasMaxLength(100)
            .IsRequired();

        contact.Property(x => x.PhoneNumber)
            .HasColumnName($"{prefix}_PhoneNumber")
            .HasMaxLength(9)
            .IsUnicode(false)
            .IsRequired();

        contact.ComplexProperty(x => x.Address, address =>
        {
            address.Property(x => x.Street)
                .HasColumnName($"{prefix}_Street")
                .HasMaxLength(200)
                .IsRequired();

            address.Property(x => x.BuildingNumber)
                .HasColumnName($"{prefix}_BuildingNumber")
                .HasMaxLength(20)
                .IsRequired();

            address.Property(x => x.ApartmentNumber)
                .HasColumnName($"{prefix}_ApartmentNumber")
                .HasMaxLength(20)
                .IsRequired(false);

            address.Property(x => x.City)
                .HasColumnName($"{prefix}_City")
                .HasMaxLength(100)
                .IsRequired();

            address.Property(x => x.PostalCode)
                .HasColumnName($"{prefix}_PostalCode")
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsRequired();
        });
    }
}