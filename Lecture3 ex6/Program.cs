Console.WriteLine("=== Exercise 6 ===");


bool isActive = true;
string response = "";

while (isActive)
{
    try
    {
        Console.Write("Enter first number: ");
        double num1 = double.Parse(Console.ReadLine());

        Console.Write("Enter second number: ");
        double num2 = double.Parse(Console.ReadLine());

        Console.Write("Enter operator (+-*/): ");
        string Operator = Console.ReadLine();

        switch (Operator)
        {
            case "+":
                {
                    Console.WriteLine($"Result: {num1} + {num2} = {num1 + num2}");
                    break;
                }
            case "-":
                {
                    Console.WriteLine($"Result: {num1} - {num2} = {num1 - num2}");
                    break;
                }
            case "*":
                {
                    Console.WriteLine($"Result: {num1} * {num2} = {num1 * num2}");
                    break;
                }
            case "/":
                {
                    if (num2 != 0)
                    {
                        Console.WriteLine($"Result: {num1} / {num2} = {num1 / num2}");
                    }
                    else
                    {
                        throw new DivideByZeroException();
                    }
                    break;
                }
            default:
                {
                    throw new Exception("Invalid Operator!");
                }
        }

        Console.Write("New operation? (y/n): ");
        response = Console.ReadLine();

        bool askAgain = true;

        if (response == "y" || response == "n")
        {
            askAgain = false;
        }

        while (askAgain)
        {
            Console.Write("New operation? (y/n): ");
            response = Console.ReadLine();

            if (response == "y" || response == "n")
            {
                askAgain = false;
            }
        }

        if (response == "y")
        {
            isActive = true;
        }

        if (response == "n")
        {
            isActive = false;
            Console.WriteLine("Program Finish!");
        }

    }
    catch (FormatException formatEx)
    {
        Console.WriteLine($"[ERROR]: {formatEx.Message}");
    }
    catch (DivideByZeroException dvdbyzeroEx)
    {
        Console.WriteLine($"[ERROR]: {dvdbyzeroEx.Message}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[ERROR]: {ex.Message}");
    }
}