using SlotMachine.Core.Model;
using SlotMachine.Core.Settings;
using static SlotMachine.Core.Model.Symbol;

namespace SlotMachine.Tests;

public class PaytableTests
{
    [Fact]
    public void Symbol_without_a_multiplier_is_rejected_and_named()
    {
        var error = Assert.Throws<ArgumentException>(() => Paytable.Create(new Dictionary<Symbol, int>
        {
            [Cherry] = 10,
            [Lemon] = 5,
            [Wild] = 100
        }));

        Assert.Contains(nameof(Seven), error.Message);
    }

    [Fact]
    public void Negative_multiplier_is_rejected()
    {
        Assert.Throws<ArgumentException>(() => Payouts(10, 5, -50, 100));
    }

    // Ноль — это «символ не платит», записанное явно. Так «забыли настроить»
    // и «не платит намеренно» перестают выглядеть одинаково
    [Fact]
    public void Zero_multiplier_means_the_symbol_does_not_pay()
    {
        Assert.Equal(0, Payouts(10, 0, 50, 100).GetMultiplier(Lemon));
    }

    private static Paytable Payouts(int cherry, int lemon, int seven, int wild) =>
        Paytable.Create(new Dictionary<Symbol, int>
        {
            [Cherry] = cherry,
            [Lemon] = lemon,
            [Seven] = seven,
            [Wild] = wild
        });
}
