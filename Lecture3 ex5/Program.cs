Console.WriteLine("=== Exercise 5 ===");

int mysteryNumber = 77;
int number;

do
{
    Console.Write("Guess the mystery number: ");
    number = int.Parse(Console.ReadLine());

    if(number < mysteryNumber)
    {
        Console.WriteLine("Too Low!");
    }
    else if(number > mysteryNumber)
    {
        Console.WriteLine("Too High!");
    }
    else
    {
        Console.WriteLine("Correct!");
    }
} while (number != mysteryNumber);
