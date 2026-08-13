using SlotMachine.Core.Game;
using SlotMachine.Core.Model;
using SlotMachine.Core.Settings;

namespace SlotMachine.Cli;

// Игровой цикл и весь вывод в консоль
// Правил игры здесь нет: их знает Core, а форму ввода разбирает PlayerCommand
internal sealed class ConsoleGame
{
    private const string Indent = "  ";

    private readonly GameSession _session;
    private readonly GameSettings _settings;

    public ConsoleGame(GameSession session, GameSettings settings)
    {
        _session = session;
        _settings = settings;
    }

    public void Run()
    {
        ShowRules();

        while (_session.CanPlay)
        {
            switch (PlayerCommand.Parse(AskForBet()))
            {
                case PlayerCommand.Quit:
                    ShowLine($"Спасибо за игру. Ваш баланс: {_session.Balance}.", ConsoleColor.Cyan);
                    return;

                case PlayerCommand.Bet(var amount):
                    Play(amount);
                    break;

                case PlayerCommand.Unknown(var input):
                    ShowLine($"Не понял «{input}». Введите ставку числом или «выход».", ConsoleColor.Red);
                    break;
            }
        }

        ShowLine("Баланс закончился. Игра окончена.", ConsoleColor.Cyan);
    }

    private void Play(long bet)
    {
        switch (_session.Play(bet))
        {
            case SpinAttempt.Played(var result):
                ShowSpin(result);
                break;

            case SpinAttempt.BetNotPositive:
                ShowLine("Ставка должна быть больше нуля.", ConsoleColor.Red);
                break;

            case SpinAttempt.BetExceedsBalance(var balance):
                ShowLine($"Ставка больше баланса — доступно {balance}.", ConsoleColor.Red);
                break;
        }
    }

    private string? AskForBet()
    {
        Console.WriteLine();
        Console.Write($"{Indent}Баланс {_session.Balance}. Ваша ставка: ");

        return Console.ReadLine();
    }

    private void ShowSpin(SpinResult result)
    {
        var winByLine = result.Wins.ToDictionary(win => win.LineIndex);
        var lastLine = result.Grid.Rows.Count - 1;

        Console.WriteLine();
        Console.WriteLine($"{Indent}┌───┬───┬───┐");

        for (var line = 0; line <= lastLine; line++)
        {
            WriteRow(result.Grid.Rows[line]);

            if (winByLine.TryGetValue(line, out var win))
            {
                Write($"  ← {win.Symbol} ×3, +{win.Payout}", ConsoleColor.Green);
            }

            Console.WriteLine();

            if (line < lastLine)
            {
                Console.WriteLine($"{Indent}├───┼───┼───┤");
            }
        }

        Console.WriteLine($"{Indent}└───┴───┴───┘");

        if (result.TotalWin > 0)
        {
            ShowLine($"Выигрыш: {result.TotalWin}. Баланс: {_session.Balance}.", ConsoleColor.Green);
        }
        else
        {
            ShowLine($"Без выигрыша. Баланс: {_session.Balance}.", ConsoleColor.DarkGray);
        }
    }

    private static void WriteRow(IReadOnlyList<Symbol> row)
    {
        Console.Write($"{Indent}│");

        foreach (var symbol in row)
        {
            var (glyph, color) = Face(symbol);

            Console.Write(' ');
            Write(glyph, color);
            Console.Write(" │");
        }
    }

    private void ShowRules()
    {
        Console.WriteLine();
        ShowLine("СЛОТ 3×3", ConsoleColor.Cyan);
        Console.WriteLine($"{Indent}Три одинаковых символа в ряду платят. Считаются все три ряда.");
        Console.WriteLine($"{Indent}W заменяет любой символ. Выплата = ставка × множитель.");
        Console.WriteLine();

        foreach (var symbol in Enum.GetValues<Symbol>())
        {
            var (glyph, color) = Face(symbol);

            Console.Write($"{Indent}{Indent}");
            Write(glyph, color);
            Console.WriteLine($"  {symbol,-8} ×{_settings.Paytable.GetMultiplier(symbol)}");
        }

        Console.WriteLine();
        Console.WriteLine($"{Indent}Введите ставку числом или «выход», чтобы закончить.");
    }

    // Буквы, а не эмодзи: ширина эмодзи в разных терминалах разная и рамка «плывёт»
    private static (string Glyph, ConsoleColor Color) Face(Symbol symbol) => symbol switch
    {
        Symbol.Cherry => ("C", ConsoleColor.Red),
        Symbol.Lemon => ("L", ConsoleColor.Yellow),
        Symbol.Seven => ("7", ConsoleColor.Cyan),
        Symbol.Wild => ("W", ConsoleColor.Magenta),
        _ => ("?", ConsoleColor.Gray)
    };

    private static void ShowLine(string text, ConsoleColor color)
    {
        Write($"{Indent}{text}", color);
        Console.WriteLine();
    }

    private static void Write(string text, ConsoleColor color)
    {
        var previous = Console.ForegroundColor;

        Console.ForegroundColor = color;
        Console.Write(text);
        Console.ForegroundColor = previous;
    }
}
