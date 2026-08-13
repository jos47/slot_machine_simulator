using System.Text;
using Microsoft.Extensions.DependencyInjection;
using SlotMachine.Cli;
using SlotMachine.Core.Game;
using SlotMachine.Core.Randomness;
using SlotMachine.Core.Rules;
using SlotMachine.Core.Settings;

// Рамка и русский текст ломаются в кодировке консоли Windows по умолчанию
Console.OutputEncoding = Encoding.UTF8;

// Без этого введённая кириллица читается как «???»
// Присваивание требует настоящей консоли, поэтому при перенаправленном вводе
// его нужно пропустить — там кодировка потока и так своя
if (!Console.IsInputRedirected)
{
    Console.InputEncoding = Encoding.UTF8;
}

try
{
    // Путь печатается каждый запуск, а не только при создании: иначе править
    // настройки идут в исходники, а игра читает свою копию рядом с собой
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
// UnauthorizedAccessException не наследуется от IOException, поэтому папка
// без прав на запись иначе обрушила бы приложение со стектрейсом
catch (Exception error) when (error is IOException or UnauthorizedAccessException)
{
    Console.Error.WriteLine(
        $"Не удалось создать или прочитать файл настроек ({GameSettingsFile.FullPath}): {error.Message}");

    return 1;
}

// Единственное место, где собираются зависимости
static ServiceProvider BuildServices(GameSettings settings) =>
    new ServiceCollection()
        .AddSingleton(settings)
        .AddSingleton(settings.Weights)
        .AddSingleton(settings.Paytable)
        .AddSingleton<IRandomSource, SystemRandomSource>()
        .AddSingleton<SpinGenerator>()
        .AddSingleton<LineEvaluator>()
        // Стартовый баланс — обычное число, а не сервис, поэтому сессия
        // создаётся фабрикой, а не подбором конструктора контейнером
        .AddSingleton(provider => new GameSession(
            provider.GetRequiredService<SpinGenerator>(),
            provider.GetRequiredService<LineEvaluator>(),
            settings.StartingBalance))
        .AddSingleton<ConsoleGame>()
        .BuildServiceProvider();
