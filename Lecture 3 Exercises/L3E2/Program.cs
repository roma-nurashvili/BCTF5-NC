Console.WriteLine("=== Exercise 2 ===");

Console.Write("Enter the number: ");
int num = int.Parse(Console.ReadLine());

int total = 0;

for(int i = 1; i <= num; i++)
{
    total += i;
}

Console.WriteLine($"The sum of numbers from 1 to your number: {total}");