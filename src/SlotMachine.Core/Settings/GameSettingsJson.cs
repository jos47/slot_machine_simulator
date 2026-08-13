using System.Text.Json;
using SlotMachine.Core.Model;

namespace SlotMachine.Core.Settings;

// Разбор настроек из JSON. Принимает текст, а не путь: чтение файла остаётся
// за вызывающим кодом, а разбор целиком проверяется тестами без диска
public static class GameSettingsJson
{
    private const string WeightsSection = "weights";
    private const string PayoutsSection = "payouts";

    private static readonly JsonSerializerOptions Options = new() { PropertyNameCaseInsensitive = true };

    public static GameSettings Parse(string json)
    {
        var file = Deserialize(json);

        if (file.StartingBalance <= 0)
        {
            throw new InvalidGameSettingsException(
                $"Стартовый баланс должен быть больше нуля, а задан {file.StartingBalance}.");
        }

        // Веса и выплаты проверяют себя сами — переводим их жалобы
        // в одну ошибку настроек, чтобы вызывающему хватило одного catch
        try
        {
            return new GameSettings(
                SymbolWeights.Create(ReadSymbolMap(file.Weights, WeightsSection)),
                Paytable.Create(ReadSymbolMap(file.Payouts, PayoutsSection)),
                file.StartingBalance);
        }
        catch (ArgumentException error)
        {
            throw new InvalidGameSettingsException(error.Message, error);
        }
    }

    private static SettingsFile Deserialize(string json)
    {
        try
        {
            return JsonSerializer.Deserialize<SettingsFile>(json, Options)
                   ?? throw new InvalidGameSettingsException("Файл настроек пуст.");
        }
        catch (JsonException error)
        {
            throw new InvalidGameSettingsException($"Не удалось разобрать настройки: {error.Message}", error);
        }
    }

    private static Dictionary<Symbol, int> ReadSymbolMap(
        Dictionary<string, int>? section, string sectionName)
    {
        if (section is null)
        {
            throw new InvalidGameSettingsException($"В настройках нет раздела «{sectionName}».");
        }

        var values = new Dictionary<Symbol, int>();

        foreach (var (name, value) in section)
        {
            if (!Enum.TryParse<Symbol>(name, ignoreCase: true, out var symbol))
            {
                throw new InvalidGameSettingsException(
                    $"Неизвестный символ «{name}» в разделе «{sectionName}». " +
                    $"Допустимые: {string.Join(", ", Enum.GetValues<Symbol>())}.");
            }

            values[symbol] = value;
        }

        return values;
    }

    // Повторяет структуру файла настроек один в один
    private sealed record SettingsFile(
        long StartingBalance,
        Dictionary<string, int>? Weights,
        Dictionary<string, int>? Payouts);
}
