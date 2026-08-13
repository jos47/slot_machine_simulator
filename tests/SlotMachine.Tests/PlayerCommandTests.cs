using SlotMachine.Cli;

namespace SlotMachine.Tests;

public class PlayerCommandTests
{
    [Theory]
    [InlineData("10")]
    [InlineData("  10  ")]
    [InlineData("\uFEFF10")] // BOM в первой строке перенаправленного ввода
    public void Number_becomes_a_bet(string input)
    {
        Assert.Equal(new PlayerCommand.Bet(10), PlayerCommand.Parse(input));
    }

    // Форму ввода и правила ставки разбирают разные слои: сюда доходит любое
    // целое число, а отказ формулирует уже GameSession
    [Theory]
    [InlineData("0", 0)]
    [InlineData("-5", -5)]
    public void Bet_is_passed_on_even_when_the_game_will_reject_it(string input, long amount)
    {
        Assert.Equal(new PlayerCommand.Bet(amount), PlayerCommand.Parse(input));
    }

    [Theory]
    [InlineData("выход")]
    [InlineData("ВЫХОД")]
    [InlineData("exit")]
    [InlineData("quit")]
    [InlineData("q")]
    [InlineData(" выход ")]
    public void Quit_words_end_the_game(string input)
    {
        Assert.IsType<PlayerCommand.Quit>(PlayerCommand.Parse(input));
    }

    [Fact]
    public void End_of_input_ends_the_game()
    {
        Assert.IsType<PlayerCommand.Quit>(PlayerCommand.Parse(null));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("abc")]
    [InlineData("10.5")]
    [InlineData("10 20")]
    [InlineData("99999999999999999999")]
    public void Anything_else_is_not_understood(string input)
    {
        Assert.IsType<PlayerCommand.Unknown>(PlayerCommand.Parse(input));
    }
}
