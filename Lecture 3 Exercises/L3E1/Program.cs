Console.WriteLine("=== Exercise 1 ===");

Console.WriteLine("Numbers from 1 to 100:");

for(int i = 1; i <= 100; i++)
{
    Console.WriteLine(i);
}

Console.WriteLine("Even Numbers from 1 to 100:");

for(int i = 1; i <= 100; i++)
{
    if(i % 2 == 0)
    {
        Console.WriteLine(i);
    }
}

Console.WriteLine("Odd Numbers from 1 to 100:");

for(int i = 1; i <= 100; i++)
{
    if(i % 2 != 0)
    {
        Console.WriteLine(i);
    }
}

Console.WriteLine("Numbers from 100 to 1:");

for(int i = 100; i >= 1; i--)
{
    Console.WriteLine(i);
}
