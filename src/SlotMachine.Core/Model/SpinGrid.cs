namespace SlotMachine.Core.Model;

// Матрица символов, выпавшая за один спин
// Каждый ряд — одна линия выплат
public sealed class SpinGrid
{
    public const int RowCount = 3;
    public const int ColumnCount = 3;

    private readonly Symbol[][] _rows;

    private SpinGrid(Symbol[][] rows) => _rows = rows;

    public IReadOnlyList<IReadOnlyList<Symbol>> Rows => _rows;

    // Единственный способ создать сетку. Размеры проверяются здесь, чтобы
    // остальной код мог им доверять и не проверять повторно.
    public static SpinGrid Create(IEnumerable<IEnumerable<Symbol>> rows)
    {
        var grid = rows.Select(row => row.ToArray()).ToArray();

        if (grid.Length != RowCount)
        {
            throw new ArgumentException(
                $"В сетке должно быть {RowCount} рядов, получено {grid.Length}.", nameof(rows));
        }

        var wrongRow = Array.FindIndex(grid, row => row.Length != ColumnCount);
        if (wrongRow >= 0)
        {
            throw new ArgumentException(
                $"В ряду {wrongRow} должно быть {ColumnCount} символов, получено {grid[wrongRow].Length}.",
                nameof(rows));
        }

        return new SpinGrid(grid);
    }
}
