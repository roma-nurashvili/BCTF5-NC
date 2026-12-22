Console.WriteLine("Age Review Center");

Console.Write("Enter your age:");
int age = int.Parse(Console.ReadLine());

if(age >= 18)
{
    Console.WriteLine("You are adult!");
}
else
{
    Console.WriteLine("You are minor!");
}