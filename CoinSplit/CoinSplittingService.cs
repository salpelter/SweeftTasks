namespace CoinSplit;

public static class CoinSplittingService
{
    private static List<int> Coins = new List<int> { 50, 20, 10, 5, 1 };

    public static int MinSplit(int amount)
    {
        if (amount <= 0 || amount >= 1000)
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be between 0 and 1,000.");

        var count = 0;

        for (int i = 0; i < Coins.Count; i++)
        {
            while (amount >= Coins[i])
            {
                amount -= Coins[i];
                count++;
            }
        }

        return count;
    }
}