using Izi.FluentData.Validation.Rules.Extensions;

namespace Izi.FluentData.Validation.Tests;

public class RuleExtensionTests
{
    public enum Status
    {
        Open,
        Closed,
    }

    public sealed class Order
    {
        public string? Code { get; set; }
        public int? Discount { get; set; }
        public decimal? Tax { get; set; }
        public Status? Status { get; set; }
        public List<int>? Lines { get; set; }
        public string? Note { get; set; }
    }

    private static async Task<string[]> Validate(Validator<Order> validator, Order order) =>
        (await validator.ValidateAsync(order)).Errors.Select(e => $"{e.PropertyName}:{e.RuleName}").ToArray();

    [Fact]
    public async Task String_rules_win_over_collection_rules_for_strings()
    {
        var validator = new Validator<Order>();
        validator.RuleFor(x => x.Code).NotEmpty().Length(2, 4);

        Assert.Equal(["Code:NOT_EMPTY"], await Validate(validator, new Order { Code = "  " }));
        Assert.Equal("Value must have a length between 2 and 4.", (await validator.ValidateAsync(new Order { Code = "abcdef" })).Errors[0].Message);
    }

    [Fact]
    public async Task Nullable_struct_rules_skip_null()
    {
        var validator = new Validator<Order>();
        validator.RuleFor(x => x.Discount).Range(0, 100);
        validator.RuleFor(x => x.Tax).PrecisionScale(5, 2);
        validator.RuleFor(x => x.Status).IsInEnum();

        Assert.Empty(await Validate(validator, new Order()));
        Assert.Equal(
            ["Discount:RANGE", "Tax:PRECISION_SCALE", "Status:IN_ENUM"],
            await Validate(validator, new Order { Discount = 101, Tax = 1.234m, Status = (Status)5 }));
    }

    [Fact]
    public async Task Collection_rules_on_nullable_collections()
    {
        var validator = new Validator<Order>();
        validator.RuleFor(x => x.Lines).NotNull().NotEmpty().MaxLength(2);

        Assert.Equal(["Lines:NOT_NULL"], await Validate(validator, new Order()));
        Assert.Equal(["Lines:NOT_EMPTY"], await Validate(validator, new Order { Lines = [] }));
        Assert.Equal(["Lines:MAX_LENGTH"], await Validate(validator, new Order { Lines = [1, 2, 3] }));
    }

    [Fact]
    public async Task Message_overloads()
    {
        var validator = new Validator<Order>();
        validator.RuleFor(x => x.Note).MaxLength(3, "Too long.");
        validator.RuleFor(x => x.Code).MaxLength(3, v => $"'{v}' is too long.");

        var result = await validator.ValidateAsync(new Order { Note = "abcd", Code = "abcd" });

        Assert.Equal(["Too long.", "'abcd' is too long."], result.Errors.Select(e => e.Message));
    }

    [Fact]
    public async Task Nullable_message_overload_receives_the_value()
    {
        var validator = new Validator<Order>();
        validator.RuleFor(x => x.Discount).GreaterThan(0, v => $"{v} must be positive.");

        var result = await validator.ValidateAsync(new Order { Discount = -2 });

        Assert.Equal("-2 must be positive.", result.Errors[0].Message);
    }
}
