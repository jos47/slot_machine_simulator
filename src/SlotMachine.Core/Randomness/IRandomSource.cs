namespace SlotMachine.Core.Randomness;

// Единственный источник рандома в игре
public interface IRandomSource
{
    // Число из диапазона [0, maxExclusive)
    int Next(int maxExclusive);
}
