using SlotMachine.Core.Model;

namespace SlotMachine.Core.Settings;

// Сколько платит линия, целиком составленная из одного символа
// Значение — множитель ставки
public sealed class Paytable
{
    private readonly IReadOnlyDictionary<Symbol, int> _multipliers;

    private Paytable(IReadOnlyDictionary<Symbol, int> multipliers) => _multipliers = multipliers;

    // Запись нужна для каждого символа: иначе «забыли настроить» и
    // «специально не платит» выглядят в конфиге одинаково
    public static Paytable Create(IReadOnlyDictionary<Symbol, int> multipliers)
    {
        var missing = Enum.GetValues<Symbol>()
            .Where(symbol => !multipliers.ContainsKey(symbol))
            .ToArray();

        if (missing.Length > 0)
        {
            throw new ArgumentException(
                $"В таблице выплат нет множителя для: {string.Join(", ", missing)}.", nameof(multipliers));
        }

        var negative = multipliers
            .Where(entry => entry.Value < 0)
            .Select(entry => entry.Key)
            .ToArray();

        if (negative.Length > 0)
        {
            throw new ArgumentException(
                $"Множитель выплаты не может быть отрицательным: {string.Join(", ", negative)}.",
                nameof(multipliers));
        }

        return new Paytable(multipliers.ToDictionary(entry => entry.Key, entry => entry.Value));
    }

    public int GetMultiplier(Symbol symbol) => _multipliers[symbol];
}
