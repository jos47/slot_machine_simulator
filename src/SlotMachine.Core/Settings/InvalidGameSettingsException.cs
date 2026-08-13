namespace SlotMachine.Core.Settings;

// Настройки не удалось прочитать или они не проходят проверку
// Игра не запускается: чинить нужно конфиг, а не код
public sealed class InvalidGameSettingsException : Exception
{
    public InvalidGameSettingsException(string message)
        : base(message)
    {
    }

    public InvalidGameSettingsException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
