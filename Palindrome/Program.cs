using Palindrome;

var text = "Anne, I stay a day at Sienna.";

try
{
    var result = PalindromeService.IsPalindrome(text);

    Console.WriteLine(result ? $"'{text}' is a palindrome!" : $"'{text}' is not a palindrome!");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Something went wrong: {ex.Message}");
}