Console.WriteLine("Student Score.");

Console.Write("Enter Score:");
int score = int.Parse(Console.ReadLine());

if(score > 90 && score <= 100)
{
    Console.WriteLine("Student Score: A");
}
else if(score > 80 && score < 90)
{
    Console.WriteLine("Student Score: B");
}
else if(score > 70 && score < 80)
{
    Console.WriteLine("Student Score: C");
}
else if(score > 50 && score < 70)
{
    Console.WriteLine("Student Score: D");
}
else if(score > 0 && score < 49)
{
    Console.WriteLine("Student Score: F");
}
else
{
    Console.WriteLine("Invalid score. Enter the valid score!");
}