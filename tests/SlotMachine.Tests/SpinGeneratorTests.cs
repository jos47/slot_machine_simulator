using SlotMachine.Core.Model;
using SlotMachine.Core.Rules;
using SlotMachine.Core.Settings;
using static SlotMachine.Core.Model.Symbol;

namespace SlotMachine.Tests;

public class SpinGeneratorTests
{
    private const int CellCount = SpinGrid.RowCount * SpinGrid.ColumnCount;

    // Сумма весов — 100, поэтому вес символа читается как процент:
    // Cherry занимает 0..49, Lemon 50..79, Seven 80..94, Wild 95..99
    private static readonly SymbolWeights Weights = SymbolWeights.Create(new Dictionary<Symbol, int>
    {
        [Cherry] = 50,
        [Lemon] = 30,
        [Seven] = 15,
        [Wild] = 5
    });

    [Theory]
    [InlineData(0, Cherry)]   // начало диапазона первого символа
    [InlineData(49, Cherry)]  // его последнее число
    [InlineData(50, Lemon)]   // граница: следующий символ
    [InlineData(79, Lemon)]
    [InlineData(80, Seven)]
    [InlineData(94, Seven)]
    [InlineData(95, Wild)]
    [InlineData(99, Wild)]    // конец диапазона последнего символа
    public void Roll_selects_the_symbol_owning_that_part_of_the_range(int roll, Symbol expected)
    {
        var random = new FakeRandomSource(Enumerable.Repeat(roll, CellCount).ToArray());

        var grid = new SpinGenerator(Weights, random).Spin();

        Assert.All(grid.Rows, row => Assert.All(row, symbol => Assert.Equal(expected, symbol)));
    }

    [Fact]
    public void Spin_draws_one_symbol_per_cell()
    {
        var random = new FakeRandomSource(Enumerable.Repeat(0, CellCount).ToArray());

        new SpinGenerator(Weights, random).Spin();

        Assert.Equal(CellCount, random.CallCount);
    }

    [Fact]
    public void Roll_covers_the_whole_weight_range()
    {
        var random = new FakeRandomSource(Enumerable.Repeat(0, CellCount).ToArray());

        new SpinGenerator(Weights, random).Spin();

        Assert.Equal(Weights.TotalWeight, random.LastMaxExclusive);
    }
}
