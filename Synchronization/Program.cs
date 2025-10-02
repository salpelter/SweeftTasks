// I don't have much practical experience with advanced synchronization concepts,
// so I looked up some examples and adapted them to complete this task

var semaphore = new SemaphoreSlim(1, 1); // initial count, max count

// 1, 0
var outputTask = Task.Run(async () =>
{
    while (true)
    {
        await semaphore.WaitAsync(); // decreases count
        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write("1");
        Console.Write("0");
        Console.ResetColor();
        semaphore.Release(); // increases count to allow other task to enter
        await Task.Delay(50); // short delay to make sure the other task is visible
    }
});

// Neo, you are the chosen one
var messageTask = Task.Run(async () =>
{
    while (true)
    {
        await Task.Delay(5000);
        await semaphore.WaitAsync();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\nNeo, you are the chosen one");
        Console.ResetColor();
        await Task.Delay(5000);
        semaphore.Release();
    }
});

await Task.WhenAll(outputTask, messageTask); // make sure both tasks complete