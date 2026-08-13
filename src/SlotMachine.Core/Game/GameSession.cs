using SlotMachine.Core.Model;
using SlotMachine.Core.Rules;

namespace SlotMachine.Core.Game;

// Ход игры: хранит баланс и связывает розыгрыш с расчётом выигрыша
// Единственное место, где баланс меняется
public sealed class GameSession
{
    private readonly SpinGenerator _generator;
    private readonly LineEvaluator _evaluator;

    public GameSession(SpinGenerator generator, LineEvaluator evaluator, long startingBalance)
    {
        if (startingBalance <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(startingBalance), startingBalance, "Стартовый баланс должен быть положительным.");
        }

        _generator = generator;
        _evaluator = evaluator;
        Balance = startingBalance;
    }

    public long Balance { get; private set; }

    // Игра продолжается, пока есть что поставить
    public bool CanPlay => Balance > 0;

    public SpinAttempt Play(long bet)
    {
        if (bet <= 0)
        {
            return new SpinAttempt.BetNotPositive();
        }

        if (bet > Balance)
        {
            return new SpinAttempt.BetExceedsBalance(Balance);
        }

        Balance -= bet;

        var grid = _generator.Spin();
        var result = new SpinResult(grid, _evaluator.Evaluate(grid, bet));

        Balance += result.TotalWin;

        return new SpinAttempt.Played(result);
    }
}
