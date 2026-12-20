using System;

public sealed class SevenBagRandomizer
{
    internal const int PieceCount = 7;

    private readonly Random random;
    private readonly int[] bag = new int[PieceCount];
    private int nextIndex = PieceCount;

    public SevenBagRandomizer(Random random)
    {
        this.random = random ?? throw new ArgumentNullException(nameof(random));
    }

    public int DrawIndex()
    {
        if (nextIndex == PieceCount)
        {
            Refill();
        }

        return bag[nextIndex++];
    }

    private void Refill()
    {
        for (int i = 0; i < bag.Length; i++)
        {
            bag[i] = i;
        }

        // Each swap chooses uniformly from the remaining unshuffled indices.
        for (int i = bag.Length - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
            (bag[i], bag[j]) = (bag[j], bag[i]);
        }

        nextIndex = 0;
    }
}
