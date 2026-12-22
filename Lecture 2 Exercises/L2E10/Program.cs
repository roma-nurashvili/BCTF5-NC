Console.WriteLine("=== ONLINCE TICKET PURCHASE SYSTEM ===");

double tktPrice = 20;
bool isStudent = false;
int discount = 0;

Console.Write("Enter you age: ");
int age = int.Parse(Console.ReadLine());


if(age >= 18 && age < 25)
{
    Console.Write("Student status (y/n): ");
    string status = Console.ReadLine();
    if(status == "y")
    {
        isStudent = true;
    }
}

switch(age)
{
    case > 0 and < 6:
        {
            discount = 100;
            tktPrice = 0;
            Console.WriteLine($"Under 6 discount applied!");
            Console.WriteLine($"Ticket Price: {tktPrice}$");
            break;
        }
    case >= 7 and <= 17:
        {
            discount = 50;
            tktPrice = tktPrice - (tktPrice * 0.5);
            Console.WriteLine("Under 18 discount applied!");
            Console.WriteLine($"Ticket Price: {tktPrice}$");
            break;
        }
    default:
        {
            if(isStudent)
            {
                discount = 20;
                tktPrice = tktPrice - (tktPrice * 0.2);
                Console.WriteLine("Student discount applied!");
                Console.WriteLine($"Ticket Price: {tktPrice}$");
            } else
            {
                Console.WriteLine($"Ticket Price: {tktPrice}$");
            }
            break;
        }
}