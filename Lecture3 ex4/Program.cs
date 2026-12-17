Console.WriteLine("=== Exercise 4 ===");

string CorrectPassword = "admin123";
string password = "";

while(password != CorrectPassword)
{
    Console.Write("Enter password: ");
    password = Console.ReadLine();

    if(password == CorrectPassword)
    {
        Console.WriteLine("Access granted: Welcome to the system!");
    }
    else
    {
        Console.WriteLine("Access denied: Incorrect password!");
    }
}
