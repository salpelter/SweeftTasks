using NotContains;

int[] wholeNumbers = { 2, 3, 1 };

var result = NotContainsService.NotContains(wholeNumbers);

Console.WriteLine($"Lowest whole number not present in the array is {result}.");