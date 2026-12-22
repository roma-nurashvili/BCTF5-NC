Console.WriteLine("=== Exercise 9 ===");

Console.WriteLine("=== Multiplication Table ===");

Console.Write("Enter the maximum number: ");
int num = int.Parse(Console.ReadLine());

for (int i = 1; i <= num; i++)
{
    Console.WriteLine("");
    for (int j = 1; j <= 10; j++)
    {
        Console.Write($"{i} * {j} = {i * j} \t");
    }
}
