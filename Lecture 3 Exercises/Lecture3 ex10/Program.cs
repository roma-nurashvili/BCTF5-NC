Console.WriteLine("=== Exercise 10 ===");
Console.WriteLine("\n");

Console.WriteLine("=== UNIVERSITY INFORMATION SYSTEM ===");
Console.WriteLine("");

List<string> students = new List<string>();
List<int> scores = new List<int>();

bool activeSystem = true;

do
{
    Console.WriteLine("\n");

    Console.WriteLine("1. Student registration.");
    Console.WriteLine("2. List of the students.");
    Console.WriteLine("3. Student scores.");
    Console.WriteLine("4. Average student score.");
    Console.WriteLine("5. Exit.");

    Console.WriteLine("");

    Console.Write("Select the option from menu: ");
    int option = int.Parse(Console.ReadLine());
    Console.WriteLine("\n");

    switch (option)
    {
        case 1:
            {
                bool registrationActive = true;
                do
                {
                    Console.Write("Enter the student name: ");
                    string name = Console.ReadLine();

                    Console.Write("Enter the student score: ");
                    int score = int.Parse(Console.ReadLine());

                    if (score < 0 || score > 100)
                    {
                        Console.WriteLine("Invalid score! Enter the valid score!");
                    }
                    else
                    {
                        students.Add(name);
                        scores.Add(score);

                        bool newReg = true;

                        while (newReg)
                        {
                            Console.Write("NEW REGISTRATION? (y/n): ");
                            string answer = Console.ReadLine();

                            switch (answer)
                            {
                                case "y":
                                    {
                                        newReg = false;
                                        break;
                                    }
                                case "n":
                                    {
                                        newReg = false;
                                        registrationActive = false;
                                        break;
                                    }
                                default:
                                    {
                                        newReg = true;
                                        break;
                                    }
                            }
                        }
                    }

                } while (registrationActive);

                break;
            }

        case 2:
            {
                Console.WriteLine("=== STUDENT LIST ===");
                Console.WriteLine("");


                foreach (var student in students)
                {
                    Console.WriteLine($"{student}");
                }

                break;
            }

        case 3:
            {
                Console.WriteLine("=== STUDENT SCORES ===");
                Console.WriteLine("");


                foreach (var score in scores)
                {
                    Console.WriteLine(score);
                }

                break;
            }

        case 4:
            {
                int totalScore = 0;

                foreach (var score in scores)
                {
                    totalScore += score;
                }

                int averageScore = totalScore / scores.Count;

                Console.WriteLine($"Average Score: {averageScore}");

                break;
            }
        case 5:
            {
                Console.WriteLine("Exiting Program...");
                activeSystem = false;

                break;
            }
    }
} while (activeSystem);