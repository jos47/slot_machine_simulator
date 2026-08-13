using SlotMachine.Core.Model;
using SlotMachine.Core.Rules;
using SlotMachine.Core.Settings;
using static SlotMachine.Core.Model.Symbol;

namespace SlotMachine.Tests;

public class LineEvaluatorTests
{
    private const long Bet = 10;

    // Множители различаются, чтобы по сумме выигрыша было видно,
    // за какой именно символ заплатили
    private static readonly Paytable Paytable = Paytable.Create(new Dictionary<Symbol, int>
    {
        [Cherry] = 10,
        [Lemon] = 5,
        [Seven] = 50,
        [Wild] = 100
    });

    // Три разных символа без джокера — линия заведомо не выигрывает
    private static readonly Symbol[] LosingRow = [Cherry, Lemon, Seven];

    private readonly LineEvaluator _evaluator = new(Paytable);

    [Theory]
    [InlineData(Seven, Seven, Seven, 500)]    // чистая линия
    [InlineData(Cherry, Wild, Cherry, 100)]   // джокер достраивает линию
    [InlineData(Wild, Wild, Lemon, 50)]       // два джокера достраивают линию
    [InlineData(Wild, Wild, Wild, 1000)]      // линия целиком из джокеров
    [InlineData(Cherry, Lemon, Cherry, 0)]    // разные символы
    [InlineData(Cherry, Wild, Seven, 0)]      // джокеру некого замещать: символов два
    public void Line_pays_bet_times_paytable_multiplier(
        Symbol left, Symbol middle, Symbol right, long expectedPayout)
    {
        var wins = _evaluator.Evaluate(GridWithFirstLine(left, middle, right), Bet);

        Assert.Equal(expectedPayout, wins.Sum(win => win.Payout));
    }

    [Fact]
    public void Losing_line_is_not_reported_as_a_win()
    {
        var wins = _evaluator.Evaluate(GridWithFirstLine(Cherry, Lemon, Seven), Bet);

        Assert.Empty(wins);
    }

    [Fact]
    public void Win_reports_the_symbol_the_wild_substituted()
    {
        var wins = _evaluator.Evaluate(GridWithFirstLine(Cherry, Wild, Cherry), Bet);

        Assert.Equal(Cherry, Assert.Single(wins).Symbol);
    }

    [Fact]
    public void Every_line_is_evaluated_independently()
    {
        var grid = SpinGrid.Create([
            [Seven, Seven, Seven],
            LosingRow,
            [Lemon, Wild, Lemon]
        ]);

        var wins = _evaluator.Evaluate(grid, Bet);

        Assert.Equal(
            [new LineWin(0, Seven, 500), new LineWin(2, Lemon, 50)],
            wins);
    }

    // Проверяемая линия — первая, остальные заведомо проигрышные,
    // чтобы не мешать результату
    private static SpinGrid GridWithFirstLine(Symbol left, Symbol middle, Symbol right) =>
        SpinGrid.Create([[left, middle, right], LosingRow, LosingRow]);
}
