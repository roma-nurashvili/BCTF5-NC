Console.WriteLine("Authorization System.");

string username = "admin";
string password = "12345";

Console.Write("Enter username:");
string userUsername = Console.ReadLine();
Console.Write("Enter password:");
string userPass = Console.ReadLine();

if(username == userUsername && password == userPass)
{
    Console.WriteLine("Login Successful!");
}
else if(username != userUsername || password != userPass)
{
    Console.WriteLine("Invalid username or password.");
}