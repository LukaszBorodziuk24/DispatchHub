using FluentValidation.TestHelper;
using Shipments.Application.Shipments.Queries.GetShipmentById;

namespace Shipments.UnitTests.Shipments.Queries.GetShipmentById;

public sealed class GetShipmentByIdQueryValidatorTests
{
    private readonly GetShipmentByIdQueryValidator _validator = new();

    [Fact]
    public void Validate_WithValidId_ShouldNotHaveErrors()
    {
        var query = new GetShipmentByIdQuery(Guid.NewGuid());

        var result = _validator.TestValidate(query);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_WithEmptyId_ShouldHaveError()
    {
        var query = new GetShipmentByIdQuery(Guid.Empty);

        var result = _validator.TestValidate(query);

        result.ShouldHaveValidationErrorFor(x => x.Id);
    }
}