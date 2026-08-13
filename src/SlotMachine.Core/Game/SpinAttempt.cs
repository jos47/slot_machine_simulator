using SlotMachine.Core.Model;

namespace SlotMachine.Core.Game;

// Чем закончилась попытка сыграть. Отклонённая ставка — обычный ход событий,
// а не исключительная ситуация, поэтому возвращается значением
//
// Приватный конструктор закрывает список вариантов: снаружи новые наследники
// не добавить, значит разбор через switch не пропустит неизвестный случай
public abstract record SpinAttempt
{
    private SpinAttempt() { }

    public sealed record Played(SpinResult Result) : SpinAttempt;

    public sealed record BetNotPositive : SpinAttempt;

    public sealed record BetExceedsBalance(long Balance) : SpinAttempt;
}
