namespace NotContains;

public static class NotContainsService
{
    public static int NotContains(int[] arr)
    {
        int i = 1;

        while (true)
        {
            var found = false;

            for (int j = 0; j < arr.Length; j++)
            {
                if (i == arr[j])
                {
                    found = true;
                    break;
                }
            }

            if (!found)
                return i; // first missing whole number

            i++;
        }
    }
}