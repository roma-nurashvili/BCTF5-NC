Console.WriteLine("Is Your Number ODD or EVEN?");

Console.Write("Enter number:");
int num = int.Parse(Console.ReadLine());

if(num % 2 == 0)
{
    Console.WriteLine("Your number is EVEN!");
}
else
{
    Console.WriteLine("Your number is ODD!");
}
