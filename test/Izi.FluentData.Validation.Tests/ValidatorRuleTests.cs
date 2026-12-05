namespace Izi.FluentData.Validation.Tests;

public class ValidatorRuleTests
{
    [Fact]
    public async Task Passing_predicate_returns_success()
    {
        var rule = new ValidatorRule<int>("POSITIVE", (v, _) => new ValueTask<bool>(v > 0), "Must be positive.");

        Assert.Same(ValidationResult.Success(), await rule.ValidateAsync(1));
    }

    [Fact]
    public async Task Failing_predicate_returns_the_error()
    {
        var rule = new ValidatorRule<int>("POSITIVE", (v, _) => new ValueTask<bool>(v > 0), "Must be positive.");

        var result = await rule.ValidateAsync(-1);

        var error = Assert.Single(result.Errors);
        Assert.Null(error.PropertyName);
        Assert.Equal("POSITIVE", error.RuleName);
        Assert.Equal("Must be positive.", error.Message);
    }

    [Fact]
    public async Task Message_can_use_the_value()
    {
        var rule = new ValidatorRule<int>("POSITIVE", (v, _) => new ValueTask<bool>(v > 0), v => $"{v} is not positive.");

        var result = await rule.ValidateAsync(-3);

        Assert.Equal("-3 is not positive.", result.Errors[0].Message);
    }

    [Fact]
    public async Task Async_predicate_is_awaited()
    {
        var rule = new ValidatorRule<int>("SLOW", async (v, _) =>
        {
            await Task.Yield();
            return v > 0;
        }, "No.");

        Assert.True((await rule.ValidateAsync(1)).IsValid);
        Assert.False((await rule.ValidateAsync(0)).IsValid);
    }

    [Fact]
    public void Constructor_rejects_nulls()
    {
        Assert.Throws<ArgumentNullException>(() => new ValidatorRule<int>("R", null!, "m"));
        Assert.Throws<ArgumentNullException>(() => new ValidatorRule<int>("R", (_, _) => default, (string)null!));
        Assert.Throws<ArgumentNullException>(() => new ValidatorRule<int>("R", (_, _) => default, (Func<int, string>)null!));
    }

    [Fact]
    public async Task Cancelled_token_throws()
    {
        var rule = new ValidatorRule<int>("R", (_, _) => new ValueTask<bool>(true), "m");

        await Assert.ThrowsAsync<OperationCanceledException>(async () => await rule.ValidateAsync(1, new CancellationToken(true)));
    }
}
