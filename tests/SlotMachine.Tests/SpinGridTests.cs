using SlotMachine.Core.Model;
using static SlotMachine.Core.Model.Symbol;

namespace SlotMachine.Tests;

public class SpinGridTests
{
    [Fact]
    public void Rows_keep_the_order_they_were_given()
    {
        var grid = SpinGrid.Create([
            [Cherry, Cherry, Cherry],
            [Lemon, Lemon, Lemon],
            [Seven, Seven, Seven]
        ]);

        Assert.Equal([Cherry, Lemon, Seven], grid.Rows.Select(row => row[0]));
    }

    [Theory]
    [InlineData(2)]
    [InlineData(4)]
    public void Wrong_number_of_rows_is_rejected(int rowCount)
    {
        var rows = Enumerable.Repeat<IEnumerable<Symbol>>([Cherry, Cherry, Cherry], rowCount);

        Assert.Throws<ArgumentException>(() => SpinGrid.Create(rows));
    }

    [Fact]
    public void Short_row_is_rejected_and_named()
    {
        var error = Assert.Throws<ArgumentException>(() => SpinGrid.Create([
            [Cherry, Cherry, Cherry],
            [Lemon, Lemon],
            [Seven, Seven, Seven]
        ]));

        Assert.Contains("1", error.Message);
    }
}
