using Parentheses;

var text = "(()()(())()())";

try
{
    var result = ParenthesesBalanceService.IsProperlyBalanced(text);

    Console.WriteLine(result ? $"'{text}' is properly balanced!" : $"'{text}' is not properly balanced!");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"{ex.Message}");
}