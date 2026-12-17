Console.WriteLine("Online Store Discount System.");

Console.Write("Enter the product price:");
int price = int.Parse(Console.ReadLine());

Console.Write("VIP STATUS: 'YES' / 'NO':");
string vipResponse = Console.ReadLine();

bool vipStatus = false;
byte discount = 0;
double total = 0;

if(vipResponse == "YES")
{
    vipStatus = true;
}

if(vipStatus)
{
    discount = 20;
    total = price - (price * 0.2);
    Console.WriteLine($"VIP Status Discount: {discount}%.");
    Console.WriteLine($"Total fee: {total}$");
}
else if(!vipStatus && price > 100)
{
    discount = 10;
    total = price - (price * 0.1);
    Console.WriteLine($"Congratulations! You Get Discount: {discount}%.");
    Console.WriteLine($"Total fee: {total}$");
}
else
{
    total = price;
    Console.WriteLine($"Total fee: {total}$");
}

Console.WriteLine("Thanks for shopping with us!");