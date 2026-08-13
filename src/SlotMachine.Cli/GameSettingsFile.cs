namespace SlotMachine.Cli;

// Рабочий файл настроек рядом с приложением
// Создаётся один раз из вшитого в сборку образца и дальше принадлежит игроку:
// пересборка проекта его не трогает
internal static class GameSettingsFile
{
    private const string FileName = "gamesettings.json";
    private const string TemplateResource = $"SlotMachine.Cli.{FileName}";

    // Путь строится от папки с приложением, а не от текущей рабочей директории,
    // поэтому запуск из любого места ведёт себя одинаково
    public static string FullPath => Path.Combine(AppContext.BaseDirectory, FileName);

    // Возвращает true, если файл только что создан
    public static bool CreateIfMissing()
    {
        if (File.Exists(FullPath))
        {
            return false;
        }

        File.WriteAllText(FullPath, ReadTemplate());

        return true;
    }

    public static string Read() => File.ReadAllText(FullPath);

    private static string ReadTemplate()
    {
        using var template = typeof(GameSettingsFile).Assembly.GetManifestResourceStream(TemplateResource)
            ?? throw new InvalidOperationException($"В сборке нет образца настроек «{TemplateResource}».");

        using var reader = new StreamReader(template);

        return reader.ReadToEnd();
    }
}
