namespace Izi.FluentData.Validation.Tests;

public class ValidationResultTests
{
    [Fact]
    public void Success_is_shared_and_valid()
    {
        Assert.Same(ValidationResult.Success(), ValidationResult.Success());
        Assert.True(ValidationResult.Success().IsValid);
        Assert.Empty(ValidationResult.Success().Errors);
    }

    [Fact]
    public void Failure_with_errors_is_invalid()
    {
        var result = ValidationResult.Failure(new ValidationError("Name", "NOT_EMPTY", "Value cannot be empty."));

        Assert.False(result.IsValid);
        Assert.Single(result.Errors);
    }

    [Fact]
    public void Failure_with_no_errors_is_success()
    {
        Assert.Same(ValidationResult.Success(), ValidationResult.Failure([]));
    }

    [Fact]
    public void Failure_rejects_null()
    {
        Assert.Throws<ArgumentNullException>(() => ValidationResult.Failure((IReadOnlyList<ValidationError>)null!));
        Assert.Throws<ArgumentNullException>(() => ValidationResult.Failure((ValidationError)null!));
    }

    [Theory]
    [InlineData("Name", "NOT_EMPTY", "[Name][NOT_EMPTY]: msg")]
    [InlineData(null, "NOT_EMPTY", "[NOT_EMPTY]: msg")]
    [InlineData("Name", null, "[Name]: msg")]
    [InlineData(null, null, "msg")]
    public void Error_formats_its_message(string? property, string? rule, string expected)
    {
        Assert.Equal(expected, new ValidationError(property, rule, "msg").ToString());
    }
}
