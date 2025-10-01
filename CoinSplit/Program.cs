using CoinSplit;

var amount = 0;

try
{
    var result = CoinSplittingService.MinSplit(amount);

    Console.WriteLine($"Minimum number of coins for amount {amount} is {result}.");
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"{ex.Message}");
}