namespace SlotMachine.Core.Model;

// Что выпало за один спин и сколько это принесло
// Пустой Wins означает, что спин ничего не выиграл
public sealed record SpinResult(SpinGrid Grid, IReadOnlyList<LineWin> Wins)
{
    public long TotalWin => Wins.Sum(win => win.Payout);
}
