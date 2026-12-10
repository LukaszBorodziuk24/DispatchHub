using FluentValidation.TestHelper;
using Shipments.Application.Shipments.Queries.GetShipments;
using Shipments.Domain.Shipments.Enums;
using Shipments.Domain.Shipments.ValueObjects;

namespace Shipments.UnitTests.Shipments.Queries.GetShipments;

public sealed class GetShipmentsQueryValidatorTests
{
    private readonly GetShipmentsQueryValidator _validator = new();

    [Fact]
    public void Validate_WithDefaultQuery_ShouldNotHaveErrors()
    {
        var query = new GetShipmentsQuery();

        var result = _validator.TestValidate(query);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_WithAllValidFilters_ShouldNotHaveErrors()
    {
        var query = new GetShipmentsQuery(
            Status: Status.Created,
            DeliveryType: DeliveryType.Express,
            TrackingNumber: "DH123456789012",
            SortBy: ShipmentSortBy.Price,
            SortDirection: SortDirection.Descending,
            PageNumber: 2,
            PageSize: 50);

        var result = _validator.TestValidate(query);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData(1)]
    [InlineData(20)]
    [InlineData(100)]
    public void Validate_WithValidPageSize_ShouldNotHaveError(int pageSize)
    {
        var query = new GetShipmentsQuery(PageSize: pageSize);

        var result = _validator.TestValidate(query);

        result.ShouldNotHaveValidationErrorFor(x => x.PageSize);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(101)]
    public void Validate_WithInvalidPageSize_ShouldHaveError(int pageSize)
    {
        var query = new GetShipmentsQuery(PageSize: pageSize);

        var result = _validator.TestValidate(query);

        result.ShouldHaveValidationErrorFor(x => x.PageSize);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    public void Validate_WithInvalidPageNumber_ShouldHaveError(int pageNumber)
    {
        var query = new GetShipmentsQuery(PageNumber: pageNumber);

        var result = _validator.TestValidate(query);

        result.ShouldHaveValidationErrorFor(x => x.PageNumber);
    }

    [Fact]
    public void Validate_WithInvalidStatus_ShouldHaveError()
    {
        var query = new GetShipmentsQuery(Status: (Status)999);

        var result = _validator.TestValidate(query);

        result.ShouldHaveValidationErrorFor(x => x.Status);
    }

    [Fact]
    public void Validate_WithInvalidDeliveryType_ShouldHaveError()
    {
        var query = new GetShipmentsQuery(
            DeliveryType: (DeliveryType)999);

        var result = _validator.TestValidate(query);

        result.ShouldHaveValidationErrorFor(x => x.DeliveryType);
    }

    [Fact]
    public void Validate_WithInvalidSortBy_ShouldHaveError()
    {
        var query = new GetShipmentsQuery(
            SortBy: (ShipmentSortBy)999);

        var result = _validator.TestValidate(query);

        result.ShouldHaveValidationErrorFor(x => x.SortBy);
    }

    [Fact]
    public void Validate_WithInvalidSortDirection_ShouldHaveError()
    {
        var query = new GetShipmentsQuery(
            SortDirection: (SortDirection)999);

        var result = _validator.TestValidate(query);

        result.ShouldHaveValidationErrorFor(x => x.SortDirection);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("DH123456789012")]
    [InlineData("DH000000000000")]
    public void Validate_WithValidTrackingNumber_ShouldNotHaveError(
        string? trackingNumber)
    {
        var query = new GetShipmentsQuery(
            TrackingNumber: trackingNumber);

        var result = _validator.TestValidate(query);

        result.ShouldNotHaveValidationErrorFor(x => x.TrackingNumber);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("ABC")]
    [InlineData("DH123")]
    [InlineData("XX123456789012")]
    [InlineData("DH12345678901A")]
    [InlineData("DH1234567890123")]
    public void Validate_WithInvalidTrackingNumber_ShouldHaveError(
        string trackingNumber)
    {
        var query = new GetShipmentsQuery(
            TrackingNumber: trackingNumber);

        var result = _validator.TestValidate(query);

        result.ShouldHaveValidationErrorFor(x => x.TrackingNumber);
    }

    [Fact]
    public void Validate_WithPaginationOffsetOverflow_ShouldHaveError()
    {
        var query = new GetShipmentsQuery(
            PageNumber: int.MaxValue,
            PageSize: 100);

        var result = _validator.TestValidate(query);

        result.ShouldHaveValidationErrorFor(x => x);
    }
}