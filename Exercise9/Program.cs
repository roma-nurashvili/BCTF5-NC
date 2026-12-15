Console.WriteLine("=== BANKING SYSTEM ===");

int balance = 1000;

Console.WriteLine("To check your balance, select '1'");
Console.WriteLine("To deposit money into your account, select '2'");
Console.WriteLine("To withdraw money from your account, select '3'");
Console.Write("Select your option: ");
byte option = byte.Parse(Console.ReadLine());

if(option == 1 || option == 2 || option == 3)
{
    switch(option)
    {
        case 1:
            {
                Console.WriteLine($"Your balance: {balance}$");
                break;
            }
        case 2:
            {
                Console.Write("Enter the deposit amount: ");
                int deposit = int.Parse(Console.ReadLine());
                balance += deposit;
                Console.WriteLine("Operation successful!");
                Console.WriteLine($"Your Balance: {balance}$");
                break;
            }
        case 3:
            {
                Console.Write("Enter the withdrawal amount: ");
                int withdraw = int.Parse(Console.ReadLine());
                if(balance < withdraw)
                {
                    Console.WriteLine("Insufficient funds!");
                } else
                {
                    balance = balance - withdraw;
                    Console.WriteLine("Operation successful!");
                    Console.WriteLine($"Your Balance: {balance}$");
                }
                break;
            }
    }
} else
{
    Console.WriteLine("Invalid Operation!");
}
