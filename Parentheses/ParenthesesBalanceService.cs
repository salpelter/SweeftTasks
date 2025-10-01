using System.Linq.Expressions;

namespace Parentheses;

public static class ParenthesesBalanceService
{
    public static bool IsProperlyBalanced(string sequence)
    {
        var balance = 0;

        foreach (var character in sequence)
        {
            if (character == '(')
                balance++;
            else if (character == ')')
                balance--;
            else
                throw new ArgumentException("Input should only contain parentheses.", nameof(sequence));

            if (balance < 0) // closing without matching opening, not mathematically balanced
                return false;
        }

        return balance == 0 ? true : false;
    }
}