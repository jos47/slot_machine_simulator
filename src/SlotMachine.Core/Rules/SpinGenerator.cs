using SlotMachine.Core.Model;
using SlotMachine.Core.Randomness;
using SlotMachine.Core.Settings;

namespace SlotMachine.Core.Rules;

// Заполняет сетку случайными символами - единственное место с рандомом
public sealed class SpinGenerator
{
    private readonly SymbolWeights _weights;
    private readonly IRandomSource _random;

    public SpinGenerator(SymbolWeights weights, IRandomSource random)
    {
        _weights = weights;
        _random = random;
    }

    public SpinGrid Spin() =>
        SpinGrid.Create(
            Enumerable.Range(0, SpinGrid.RowCount)
                .Select(_ => PickRow())
                .ToArray());

    private Symbol[] PickRow() =>
        Enumerable.Range(0, SpinGrid.ColumnCount)
            .Select(_ => PickSymbol())
            .ToArray();

    // Разыгрываем число в пределах суммы весов и идём по символам, вычитая
    // их веса, пока не попадём в долю диапазона, принадлежащую символу
    private Symbol PickSymbol()
    {
        var roll = _random.Next(_weights.TotalWeight);

        foreach (var (symbol, weight) in _weights.Entries)
        {
            if (roll < weight)
            {
                return symbol;
            }

            roll -= weight;
        }

        // Недостижимо: roll меньше TotalWeight, а веса в сумме дают ровно TotalWeight
        throw new InvalidOperationException("Сумма весов символов не совпадает с TotalWeight.");
    }
}
