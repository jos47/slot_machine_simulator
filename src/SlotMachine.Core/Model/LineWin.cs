namespace SlotMachine.Core.Model;

// Выигрыш одной линии. В Symbol лежит символ, за который заплатила линия:
// если её достроили джокеры, это замещённый символ, а не Wild.
public sealed record LineWin(int LineIndex, Symbol Symbol, long Payout);
