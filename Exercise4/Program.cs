Console.WriteLine("Find larger number.");

Console.Write("Enter first number:");
int num1 = int.Parse(Console.ReadLine());

Console.Write("Enter second number:");
int num2 = int.Parse(Console.ReadLine());

Console.Write("Enter third number:");
int num3 = int.Parse(Console.ReadLine());

Console.WriteLine($"First number: {num1}");
Console.WriteLine($"Second number: {num2}");
Console.WriteLine($"Third number: {num3}");

if(num1 > num2 && num1 > num3)
{
    Console.WriteLine($"Greater number is: {num1}");
}
else if(num2 > num3 && num2 > num1)
{
    Console.WriteLine($"Greater number is: {num2}");
}
else if(num3 > num1 && num3 > num2)
{
    Console.WriteLine($"Greater number is: {num3}");
}