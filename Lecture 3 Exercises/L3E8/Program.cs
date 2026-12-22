Console.WriteLine("=== Exercise 8 ===");

Console.Write("Enter the number of rows: ");
int rows = int.Parse(Console.ReadLine());

for (int i = 1; i <= rows; i++)
{
    string star = "";

    for (int j = 1; j <= i; j++)
    {
        star += "*";
    }

    Console.WriteLine(star);
}
