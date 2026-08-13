using SlotMachine.Core.Model;

namespace SlotMachine.Core.Settings;

// Насколько часто выпадает каждый символ
// Шанс символа равен его весу, поделенному на сумму всех весов
public sealed class SymbolWeights
{
    private SymbolWeights(IReadOnlyList<(Symbol Symbol, int Weight)> entries, int totalWeight)
    {
        Entries = entries;
        TotalWeight = totalWeight;
    }

    // Порядок фиксирован (как объявлены символы), чтобы результат розыгрыша
    // не зависел от порядка ключей в конфиге
    public IReadOnlyList<(Symbol Symbol, int Weight)> Entries { get; }

    public int TotalWeight { get; }

    public static SymbolWeights Create(IReadOnlyDictionary<Symbol, int> weights)
    {
        var missing = Enum.GetValues<Symbol>()
            .Where(symbol => !weights.ContainsKey(symbol))
            .ToArray();

        if (missing.Length > 0)
        {
            throw new ArgumentException(
                $"Не задан вес для символов: {string.Join(", ", missing)}.", nameof(weights));
        }

        var negative = weights
            .Where(entry => entry.Value < 0)
            .Select(entry => entry.Key)
            .ToArray();

        if (negative.Length > 0)
        {
            throw new ArgumentException(
                $"Вес символа не может быть отрицательным: {string.Join(", ", negative)}.", nameof(weights));
        }

        var entries = Enum.GetValues<Symbol>()
            .Select(symbol => (Symbol: symbol, Weight: weights[symbol]))
            .ToArray();

        var totalWeight = entries.Sum(entry => entry.Weight);

        if (totalWeight == 0)
        {
            throw new ArgumentException(
                "Хотя бы у одного символа вес должен быть больше нуля.", nameof(weights));
        }

        return new SymbolWeights(entries, totalWeight);
    }
}
