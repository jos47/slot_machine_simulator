namespace SlotMachine.Core.Settings;

// Полный набор настроек игры
// Веса и выплаты уже проверены своими типами, стартовый баланс — при разборе
public sealed record GameSettings(SymbolWeights Weights, Paytable Paytable, long StartingBalance);
