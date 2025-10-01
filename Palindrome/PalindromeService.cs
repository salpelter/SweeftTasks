namespace Palindrome;

public static class PalindromeService
{
    public static bool IsPalindrome(string text)
    {
        if (string.IsNullOrEmpty(text))
            throw new ArgumentException("Text can't be null or empty.", nameof(text));

        var formattedText = new string(text.Where(char.IsLetterOrDigit).ToArray());
        var reversedText = new string(formattedText.Reverse().ToArray());

        return formattedText.ToLower() == reversedText.ToLower();
    }
}