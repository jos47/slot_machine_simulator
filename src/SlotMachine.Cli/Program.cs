using System.Text;
using Microsoft.Extensions.DependencyInjection;
using SlotMachine.Cli;
using SlotMachine.Core.Game;
using SlotMachine.Core.Randomness;
using SlotMachine.Core.Rules;
using SlotMachine.Core.Settings;

// Без UTF-8 рамка и русский текст могут ломаться
Console.OutputEncoding = Encoding.UTF8;

// Ввод тоже в UTF-8: для консоли через InputEncoding, для потока — обёрткой
if (Console.IsInputRedirected)
{
    Console.SetIn(new StreamReader(Console.OpenStandardInput(), Encoding.UTF8));
}
else
{
    Console.InputEncoding = Encoding.UTF8;
}

try
{
    Console.WriteLine(GameSettingsFile.CreateIfMissing()
        ? $"Создан файл настроек: {GameSettingsFile.FullPath}"
        : $"Настройки: {GameSettingsFile.FullPath}");

    var settings = GameSettingsJson.Parse(GameSettingsFile.Read());

    using var services = BuildServices(settings);

    services.GetRequiredService<ConsoleGame>().Run();

    return 0;
}
catch (InvalidGameSettingsException error)
{
    Console.Error.WriteLine($"Ошибка в настройках ({GameSettingsFile.FullPath}): {error.Message}");

    return 1;
}
// UnauthorizedAccessException не наследуется от IOException
catch (Exception error) when (error is IOException or UnauthorizedAccessException)
{
    Console.Error.WriteLine(
        $"Не удалось создать или прочитать файл настроек ({GameSettingsFile.FullPath}): {error.Message}");

    return 1;
}

static ServiceProvider BuildServices(GameSettings settings) =>
    new ServiceCollection()
        .AddSingleton(settings)
        .AddSingleton(settings.Weights)
        .AddSingleton(settings.Paytable)
        .AddSingleton<IRandomSource, SystemRandomSource>()
        .AddSingleton<SpinGenerator>()
        .AddSingleton<LineEvaluator>()
        // Стартовый баланс — число, а не сервис, поэтому сессию собираем сами
        .AddSingleton(provider => new GameSession(
            provider.GetRequiredService<SpinGenerator>(),
            provider.GetRequiredService<LineEvaluator>(),
            settings.StartingBalance))
        .AddSingleton<ConsoleGame>()
        .BuildServiceProvider();
