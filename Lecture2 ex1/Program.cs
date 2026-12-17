Console.WriteLine("Calculator");

Console.Write("Enter first number:");
int num1 = int.Parse(Console.ReadLine());

Console.Write("Enter second number:");
int num2 = int.Parse(Console.ReadLine());

int addition = num1 + num2;
int substraction = num1 - num2;
int multiplication = num1 * num2;
int division = num1 / num2;
int modulus = num1 % num2;

Console.WriteLine($"{num1} + {num2} = {addition}");
Console.WriteLine($"{num1} - {num2} = {substraction}");
Console.WriteLine($"{num1} * {num2} = {multiplication}");
Console.WriteLine($"{num1} / {num2} = {division}");
Console.WriteLine($"{num1} % {num2} = {modulus}");
