Console.WriteLine("Weel Days...");

Console.Write("Enter the day number: ");
int day = int.Parse(Console.ReadLine());

switch (day)
{
    case 1:
        {
            Console.WriteLine("Weekday N1: Monday");
            break;
        }    
    case 2:
        {
            Console.WriteLine("Weekday N2: Tuesday");
            break;
        }    
    case 3:
        {
            Console.WriteLine("Weekday N3: Wednesday");
            break;
        }    
    case 4:
        {
            Console.WriteLine("Weekday N4: Thusrday");
            break;
        }    
    case 5:
        {
            Console.WriteLine("Weekday N5: Friday");
            break;
        }    
    case 6:
        {
            Console.WriteLine("Weekday N6: Saturday");
            break;
        }    
    case 7:
        {
            Console.WriteLine("Weekday N7: Sunday");
            break;
        }
    default:
        {
            Console.WriteLine("Invalid day. Enter the valid day number.");
            break;
        }
}
