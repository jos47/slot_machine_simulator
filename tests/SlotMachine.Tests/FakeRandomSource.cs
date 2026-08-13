using SlotMachine.Core.Randomness;

namespace SlotMachine.Tests;

// Отдаёт заранее заданные числа по очереди. Если запросов окажется больше,
// чем задано чисел, тест упадёт на пустой очереди
internal sealed class FakeRandomSource : IRandomSource
{
    private readonly Queue<int> _values;

    public FakeRandomSource(params int[] values) => _values = new Queue<int>(values);

    public int CallCount { get; private set; }

    public int LastMaxExclusive { get; private set; }

    public int Next(int maxExclusive)
    {
        CallCount++;
        LastMaxExclusive = maxExclusive;

        return _values.Dequeue();
    }
}
