using SlotMachine.Core.Model;
using SlotMachine.Core.Settings;

namespace SlotMachine.Core.Rules;

// Рассчет выигрыша
public sealed class LineEvaluator
{
    private readonly Paytable _paytable;

    public LineEvaluator(Paytable paytable) => _paytable = paytable;

    // отфильтровываем проигрышные линии
    public IReadOnlyList<LineWin> Evaluate(SpinGrid grid, long bet) =>
        grid.Rows
            .Select((row, lineIndex) => EvaluateLine(lineIndex, row, bet))
            .OfType<LineWin>()
            .ToArray();

    private LineWin? EvaluateLine(int lineIndex, IReadOnlyList<Symbol> row, long bet)
    {
        if (MatchedSymbol(row) is not { } symbol)
        {
            return null;
        }

        var payout = _paytable.GetMultiplier(symbol) * bet;

        return payout > 0 ? new LineWin(lineIndex, symbol, payout) : null;
    }

    // Линия выигрышная, если все символы одинаковые. Джокеры = любой символ
    // смотрим только на не-джокеры: их должно остаться не больше одного вида
    private static Symbol? MatchedSymbol(IReadOnlyList<Symbol> row) =>
        row.Where(symbol => symbol is not Symbol.Wild).Distinct().ToArray() switch
        {
            [] => Symbol.Wild,          // кейс когда вся линия из джокеров
            [var matched] => matched,   // остальное достроили джокеры
            _ => null                   // разные символы — выигрыша нет
        };
}
