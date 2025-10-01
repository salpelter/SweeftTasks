using Stairs;

var stairsCount = 4;

try
{
    var variantsCount = VariantsCountingService.CountVariants(stairsCount);

    Console.WriteLine($"Variants count for {stairsCount} stairs is {variantsCount}.");
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"{ex.Message}");
}