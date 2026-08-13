using SlotMachine.Core.Game;
using SlotMachine.Core.Model;
using SlotMachine.Core.Rules;
using SlotMachine.Core.Settings;
using static SlotMachine.Core.Model.Symbol;

namespace SlotMachine.Tests;

public class GameSessionTests
{
    private const long StartingBalance = 100;
    private const long Bet = 10;

    private static readonly SymbolWeights Weights = SymbolWeights.Create(new Dictionary<Symbol, int>
    {
        [Cherry] = 50,
        [Lemon] = 30,
        [Seven] = 15,
        [Wild] = 5
    });

    private static readonly Paytable Paytable = Paytable.Create(new Dictionary<Symbol, int>
    {
        [Cherry] = 10,
        [Lemon] = 5,
        [Seven] = 50,
        [Wild] = 100
    });

    // Числа, при которых выпадает нужный символ — по диапазонам весов выше
    private const int RollsCherry = 0;
    private const int RollsLemon = 50;
    private const int RollsSeven = 80;

    // Девять раз Cherry: выигрывают все три линии, по 10 ставок каждая
    private static readonly int[] WinningSpin = Enumerable.Repeat(RollsCherry, 9).ToArray();
    private const long WinningSpinPayout = 3 * 10 * Bet;

    // В каждом ряду три разных символа: ни одна линия не платит
    private static readonly int[] LosingSpin =
    [
        RollsCherry, RollsLemon, RollsSeven,
        RollsCherry, RollsLemon, RollsSeven,
        RollsCherry, RollsLemon, RollsSeven
    ];

    [Fact]
    public void Winning_spin_costs_the_bet_and_credits_the_payout()
    {
        var session = SessionRolling(WinningSpin);

        var played = Assert.IsType<SpinAttempt.Played>(session.Play(Bet));

        Assert.Equal(WinningSpinPayout, played.Result.TotalWin);
        Assert.Equal(StartingBalance - Bet + WinningSpinPayout, session.Balance);
    }

    [Fact]
    public void Losing_spin_costs_only_the_bet()
    {
        var session = SessionRolling(LosingSpin);

        var played = Assert.IsType<SpinAttempt.Played>(session.Play(Bet));

        Assert.Equal(0, played.Result.TotalWin);
        Assert.Equal(StartingBalance - Bet, session.Balance);
    }

    [Fact]
    public void Bet_above_balance_is_rejected()
    {
        var session = SessionRolling();

        var attempt = session.Play(StartingBalance + 1);

        Assert.Equal(new SpinAttempt.BetExceedsBalance(StartingBalance), attempt);
        Assert.Equal(StartingBalance, session.Balance);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Bet_must_be_positive(long bet)
    {
        var session = SessionRolling();

        Assert.IsType<SpinAttempt.BetNotPositive>(session.Play(bet));
        Assert.Equal(StartingBalance, session.Balance);
    }

    [Fact]
    public void Session_ends_when_the_balance_runs_out()
    {
        var session = SessionRolling(LosingSpin);

        session.Play(StartingBalance);

        Assert.Equal(0, session.Balance);
        Assert.False(session.CanPlay);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Starting_balance_must_be_positive(long startingBalance)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new GameSession(
            new SpinGenerator(Weights, new FakeRandomSource()),
            new LineEvaluator(Paytable),
            startingBalance));
    }

    // Отклонённая ставка не должна доходить до барабанов: если сессия всё же
    // крутит спин, пустой FakeRandomSource обрушит тест
    private static GameSession SessionRolling(params int[] rolls) =>
        new(new SpinGenerator(Weights, new FakeRandomSource(rolls)),
            new LineEvaluator(Paytable),
            StartingBalance);
}
