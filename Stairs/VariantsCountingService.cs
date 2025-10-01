namespace Stairs;

public static class VariantsCountingService
{
    public static int CountVariants(int stairCount)
    {
        if (stairCount < 0)
            throw new ArgumentOutOfRangeException(nameof(stairCount), "Stair count can't be negative.");

        if (stairCount == 0 || stairCount == 1)
            return 1;

        return CountVariants(stairCount - 1) + CountVariants(stairCount - 2);
    }
}