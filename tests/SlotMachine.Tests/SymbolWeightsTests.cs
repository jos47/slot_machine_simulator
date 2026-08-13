using SlotMachine.Core.Model;
using SlotMachine.Core.Settings;
using static SlotMachine.Core.Model.Symbol;

namespace SlotMachine.Tests;

public class SymbolWeightsTests
{
    [Fact]
    public void Total_weight_is_the_sum_of_all_weights()
    {
        Assert.Equal(100, Weights(50, 30, 15, 5).TotalWeight);
    }

    // Порядок розыгрыша не должен зависеть от того, как записан конфиг,
    // иначе одни и те же случайные числа давали бы разный результат
    [Fact]
    public void Entries_follow_symbol_declaration_order_not_config_order()
    {
        var weights = SymbolWeights.Create(new Dictionary<Symbol, int>
        {
            [Wild] = 5,
            [Seven] = 15,
            [Cherry] = 50,
            [Lemon] = 30
        });

        Assert.Equal([Cherry, Lemon, Seven, Wild], weights.Entries.Select(entry => entry.Symbol));
    }

    [Fact]
    public void Symbol_without_a_weight_is_rejected_and_named()
    {
        var error = Assert.Throws<ArgumentException>(() => SymbolWeights.Create(new Dictionary<Symbol, int>
        {
            [Cherry] = 50,
            [Lemon] = 30,
            [Wild] = 5
        }));

        Assert.Contains(nameof(Seven), error.Message);
    }

    [Fact]
    public void Negative_weight_is_rejected()
    {
        Assert.Throws<ArgumentException>(() => Weights(50, 30, -1, 5));
    }

    // Иначе разыгрывать было бы нечего: диапазон выбора оказался бы пустым
    [Fact]
    public void All_weights_at_zero_are_rejected()
    {
        Assert.Throws<ArgumentException>(() => Weights(0, 0, 0, 0));
    }

    [Fact]
    public void Single_zero_weight_is_allowed()
    {
        Assert.Equal(0, Weights(50, 30, 15, 0).Entries.Single(entry => entry.Symbol is Wild).Weight);
    }

    private static SymbolWeights Weights(int cherry, int lemon, int seven, int wild) =>
        SymbolWeights.Create(new Dictionary<Symbol, int>
        {
            [Cherry] = cherry,
            [Lemon] = lemon,
            [Seven] = seven,
            [Wild] = wild
        });
}
