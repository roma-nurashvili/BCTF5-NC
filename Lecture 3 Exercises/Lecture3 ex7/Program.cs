Console.WriteLine("=== Exercise 7 ===");

int[] numbers = { 10, 25, 30, 45, 50, 65, 70 };

int total = 0;
int greaterNumber = numbers[0];
int lesserNumber = numbers[0];
int count = 0;

foreach (var num in numbers)
{
    total += num;

    if (num > greaterNumber)
    {
        greaterNumber = num;
    }

    if (num < lesserNumber)
    {
        lesserNumber = num;
    }

    if (num % 2 == 0)
    {
        count++;
    }

}

Console.WriteLine($"Sum of all numbers in numbers[]: {total}.");
Console.WriteLine($"Greater number in numbers[] is: {greaterNumber}.");
Console.WriteLine($"Lesser number in numbers[] is: {lesserNumber}.");
Console.WriteLine($"Total number of EVEN numbers in numbers[]: {count}");