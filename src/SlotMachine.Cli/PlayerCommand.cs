using System.Globalization;

namespace SlotMachine.Cli;

// Что игрок ввёл в строке приглашения
// Разбор отвечает только за форму ввода: «это число?». Допустима ли такая
// ставка, решает GameSession — правила игры остаются в одном месте
internal abstract record PlayerCommand
{
    private PlayerCommand() { }

    private static readonly string[] QuitWords = ["выход", "exit", "quit", "q"];

    public sealed record Bet(long Amount) : PlayerCommand;

    public sealed record Quit : PlayerCommand;

    public sealed record Unknown(string Input) : PlayerCommand;

    // null приходит, когда поток ввода закончился (Ctrl+Z или перенаправленный
    // ввод). Это тоже выход, иначе цикл крутился бы вхолостую
    public static PlayerCommand Parse(string? input)
    {
        if (input is null)
        {
            return new Quit();
        }

        // BOM приезжает в первой строке, когда ввод перенаправлен из UTF-8 файла
        var text = input.TrimStart('\uFEFF').Trim();

        if (QuitWords.Contains(text, StringComparer.OrdinalIgnoreCase))
        {
            return new Quit();
        }

        return long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var amount)
            ? new Bet(amount)
            : new Unknown(text);
    }
}
