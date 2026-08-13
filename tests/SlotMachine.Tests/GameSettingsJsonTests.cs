using SlotMachine.Core.Settings;
using static SlotMachine.Core.Model.Symbol;

namespace SlotMachine.Tests;

public class GameSettingsJsonTests
{
    private const string ValidJson =
        """
        {
          "startingBalance": 1000,
          "weights": { "Cherry": 50, "Lemon": 30, "Seven": 15, "Wild": 5 },
          "payouts": { "Cherry": 10, "Lemon": 5, "Seven": 50, "Wild": 100 }
        }
        """;

    [Fact]
    public void Valid_settings_are_read_in_full()
    {
        var settings = GameSettingsJson.Parse(ValidJson);

        Assert.Equal(1000, settings.StartingBalance);
        Assert.Equal(100, settings.Weights.TotalWeight);
        Assert.Equal(50, settings.Paytable.GetMultiplier(Seven));
    }

    [Fact]
    public void Unknown_symbol_names_the_offending_key()
    {
        var json = ValidJson.Replace("\"Lemon\": 30", "\"Banana\": 30");

        var error = Assert.Throws<InvalidGameSettingsException>(() => GameSettingsJson.Parse(json));

        Assert.Contains("Banana", error.Message);
    }

    [Fact]
    public void Missing_section_is_reported()
    {
        var json = """{ "startingBalance": 1000 }""";

        var error = Assert.Throws<InvalidGameSettingsException>(() => GameSettingsJson.Parse(json));

        Assert.Contains("weights", error.Message);
    }

    [Fact]
    public void Symbol_missing_from_a_section_is_reported()
    {
        var json = ValidJson.Replace("\"Seven\": 15, ", string.Empty);

        var error = Assert.Throws<InvalidGameSettingsException>(() => GameSettingsJson.Parse(json));

        Assert.Contains("Seven", error.Message);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-100")]
    public void Starting_balance_must_be_positive(string balance)
    {
        var json = ValidJson.Replace("1000", balance);

        Assert.Throws<InvalidGameSettingsException>(() => GameSettingsJson.Parse(json));
    }

    [Theory]
    [InlineData("")]
    [InlineData("не json")]
    [InlineData("""{ "startingBalance": """)]
    public void Broken_json_does_not_leak_a_serializer_exception(string json)
    {
        Assert.Throws<InvalidGameSettingsException>(() => GameSettingsJson.Parse(json));
    }
}
